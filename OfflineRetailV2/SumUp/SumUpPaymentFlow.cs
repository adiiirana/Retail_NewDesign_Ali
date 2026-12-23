using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace OfflineRetailV2.SumUp
{
    public enum SumUpOutcome
    {
        Paid,
        NotPaid,    // certain: no money was taken
        Unknown     // money may have been taken: never charge again before this is settled
    }

    public class SumUpResult
    {
        public SumUpOutcome Outcome { get; set; }
        public string TransactionId { get; set; } = "";
        public string TransactionCode { get; set; } = "";
        public string Message { get; set; } = "";
        public int LogId { get; set; }                  // SumUpPayment.ID

        public static SumUpResult NotPaid(string message)
        {
            return new SumUpResult { Outcome = SumUpOutcome.NotPaid, Message = message };
        }

        public static SumUpResult Unknown(string message)
        {
            return new SumUpResult { Outcome = SumUpOutcome.Unknown, Message = message };
        }
    }

    /// <summary>One card payment sent (or about to be sent) to a SumUp reader.</summary>
    public class SumUpAttempt
    {
        public string Reference { get; set; } = "";
        public string ReaderId { get; set; } = "";
        public string ClientTransactionId { get; set; } = "";
        public string CheckoutId { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.Now;

        public static SumUpAttempt FromLog(System.Data.DataRow dr, string readerId)
        {
            return new SumUpAttempt
            {
                Reference = dr["CheckoutReference"].ToString(),
                ReaderId = readerId,
                ClientTransactionId = dr["ClientTransactionId"].ToString(),
                CheckoutId = dr["CheckoutId"].ToString(),
                Amount = Convert.ToDecimal(dr["Amount"]),
                StartedAt = SumUpPaymentFlow.StartedAtFromReference(dr["CheckoutReference"].ToString(), Convert.ToDateTime(dr["CreatedOn"]))
            };
        }
    }

    /// <summary>
    /// Card payment rules, without any screen. A payment counts as Paid only when SumUp reports the transaction as SUCCESSFUL.
    /// A lost connection is never treated as a failed payment.
    /// </summary>
    public class SumUpPaymentFlow
    {
        // SumUp gives a reader 60 seconds to start an accepted payment. After that an idle reader has nothing left to start.
        public TimeSpan StartWindow { get; set; } = TimeSpan.FromSeconds(75);
        public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(2);
        public TimeSpan CardTimeout { get; set; } = TimeSpan.FromSeconds(180);
        public TimeSpan CancelGrace { get; set; } = TimeSpan.FromSeconds(60);

        private readonly SumUpClient client;

        public SumUpPaymentFlow(SumUpClient client)
        {
            this.client = client;
        }

        // The till name is part of the reference, so a till only ever picks up its own unfinished payments.
        public static string ReferencePrefix(string hostName)
        {
            string host = (hostName ?? "").Trim().ToUpperInvariant().Replace('-', '_');
            if (host.Length > 30) host = host.Substring(0, 30);
            return "XE-" + host + "-";
        }

        public static string NewReference(string hostName, DateTime now)
        {
            return ReferencePrefix(hostName) + now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        }

        public static DateTime StartedAtFromReference(string reference, DateTime fallback)
        {
            string r = reference ?? "";
            DateTime dt;
            if (r.Length >= 17 && DateTime.TryParseExact(r.Substring(r.Length - 17), "yyyyMMddHHmmssfff",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return dt;
            return fallback;
        }

        /// <summary>Sends the amount to the reader and waits for the final result.</summary>
        public async Task<SumUpResult> PayOnReaderAsync(SumUpAttempt a, string currency, string description, string appId, string affiliateKey,
            Action<SumUpAttempt> onAccepted, Action<string> progress, Func<bool> cancelRequested)
        {
            bool replyLost = false;
            try
            {
                SumUpReaderCheckout co = await client.StartReaderCheckoutAsync(a.ReaderId, a.Amount, currency, description,
                    appId, affiliateKey, a.Reference);
                a.ClientTransactionId = co.ClientTransactionId;
                a.CheckoutId = co.CheckoutId;
                onAccepted(a);
            }
            catch (SumUpApiException ex)
            {
                if (ex.StatusCode < 500 && ex.StatusCode != 408) return SumUpResult.NotPaid(StartError(ex));
                replyLost = true;
            }
            catch (Exception ex)
            {
                if (NeverReachedSumUp(ex))
                    return SumUpResult.NotPaid("SumUp could not be reached. Check the internet connection. Nothing was charged.");
                replyLost = true;
            }

            if (progress != null) progress(replyLost ? "Connection problem. Checking with SumUp..." : "Present the card on the SumUp reader.");

            DateTime cardDeadline = DateTime.Now + CardTimeout;
            DateTime? cancelledAt = null;
            bool cancelAccepted = false;
            bool byCashier = false;

            while (true)
            {
                bool cancel = cancelRequested();
                if (cancelledAt == null && (cancel || DateTime.Now >= cardDeadline))
                {
                    cancelledAt = DateTime.Now;
                    byCashier = cancel;
                    if (progress != null) progress(cancel ? "Cancelling..." : "No card was presented. Cancelling...");
                }
                if (cancelledAt != null && !cancelAccepted)
                {
                    try { await client.TerminateReaderCheckoutAsync(a.ReaderId); cancelAccepted = true; }
                    catch (Exception) { }   // tried again on the next pass
                }

                // SumUp does not confirm a cancel, so the final answer always comes from the payment itself.
                SumUpResult r = await CheckReaderAsync(a, replyLost || cancelledAt != null,
                    cancelledAt == null ? progress : null);
                if (r.Outcome == SumUpOutcome.Paid) return r;
                if (r.Outcome == SumUpOutcome.NotPaid)
                {
                    if (cancelledAt != null)
                        r.Message = byCashier ? "The card payment was cancelled." : "No card was presented in time, so the payment was cancelled.";
                    return r;
                }

                if (cancelledAt != null && DateTime.Now >= cancelledAt.Value + CancelGrace) return r;
                await Task.Delay(PollInterval);
            }
        }

        /// <summary>
        /// Asks SumUp once what happened to a reader payment. allowIdleRule: an online, idle reader with no transaction,
        /// after the start window, means the payment never started.
        /// </summary>
        public async Task<SumUpResult> CheckReaderAsync(SumUpAttempt a, bool allowIdleRule, Action<string> progress = null)
        {
            try
            {
                SumUpResult r = FromTransaction(await client.GetTransactionAsync(a.ClientTransactionId, a.Reference), a.Amount);
                if (r != null) return r;

                bool ended = false;
                if (a.CheckoutId != "")
                {
                    string status = await client.GetReaderCheckoutStatusAsync(a.ReaderId, a.CheckoutId);
                    ended = status == "FAILED" || status == "CANCELLED";
                }

                if (!ended)
                {
                    SumUpReaderState state = null;
                    try { state = await client.GetReaderStateAsync(a.ReaderId); }
                    catch (SumUpApiException) { }
                    if (progress != null) progress(DescribeState(state));

                    ended = allowIdleRule && state != null && state.Status == "ONLINE" && state.State == "IDLE"
                        && DateTime.Now - a.StartedAt >= StartWindow
                        && (state.LastActivityUtc == null || state.LastActivityUtc.Value >= a.StartedAt.ToUniversalTime());
                }

                if (ended)
                {
                    // Look once more: the payment may have finished between the two questions.
                    r = FromTransaction(await client.GetTransactionAsync(a.ClientTransactionId, a.Reference), a.Amount);
                    return r ?? SumUpResult.NotPaid("The card payment was not completed.");
                }
                return SumUpResult.Unknown("SumUp has not confirmed the result yet.");
            }
            catch (Exception ex)
            {
                if (progress != null) progress("Connection problem. Still checking with SumUp...");
                return SumUpResult.Unknown("SumUp could not be asked for the result. " + ex.Message);
            }
        }

        /// <summary>
        /// Settles a payment page checkout: paid, or closed so that it can no longer be paid.
        /// </summary>
        public async Task<SumUpResult> SettleCheckoutAsync(string checkoutId)
        {
            try
            {
                SumUpCheckout co = await client.GetCheckoutAsync(checkoutId).ConfigureAwait(false);
                if (co.Status == "PAID") return FromCheckout(co);
                if (co.Status == "FAILED" || co.Status == "EXPIRED") return SumUpResult.NotPaid("The card payment was not completed.");

                try
                {
                    await client.DeactivateCheckoutAsync(checkoutId).ConfigureAwait(false);
                    return SumUpResult.NotPaid("The card payment was not completed.");
                }
                catch (SumUpApiException) { }   // already processed: read the result again

                co = await client.GetCheckoutAsync(checkoutId).ConfigureAwait(false);
                if (co.Status == "PAID") return FromCheckout(co);
                if (co.Status == "FAILED" || co.Status == "EXPIRED") return SumUpResult.NotPaid("The card payment was not completed.");
                return SumUpResult.Unknown("SumUp has not confirmed the result yet.");
            }
            catch (Exception ex)
            {
                return SumUpResult.Unknown("SumUp could not be asked for the result. " + ex.Message);
            }
        }

        private static SumUpResult FromCheckout(SumUpCheckout co)
        {
            return new SumUpResult
            {
                Outcome = SumUpOutcome.Paid,
                TransactionId = co.TransactionId ?? "",
                TransactionCode = co.TransactionCode ?? ""
            };
        }

        // null: SumUp has no transaction yet.
        private static SumUpResult FromTransaction(SumUpTransaction t, decimal amount)
        {
            if (t == null) return null;
            switch (t.Status)
            {
                case "SUCCESSFUL":
                    if (t.Amount != null && decimal.Round(t.Amount.Value, 2) != decimal.Round(amount, 2))
                        return SumUpResult.Unknown("SumUp reports a different amount (" + t.Amount.Value.ToString("f2") + ", code " + t.TransactionCode + ").");
                    return new SumUpResult
                    {
                        Outcome = SumUpOutcome.Paid,
                        TransactionId = t.Id ?? "",
                        TransactionCode = t.TransactionCode ?? ""
                    };
                case "FAILED": return SumUpResult.NotPaid("The card was declined or the payment was not completed.");
                case "CANCELLED": return SumUpResult.NotPaid("The card payment was cancelled.");
                case "REFUNDED": return SumUpResult.NotPaid("This card payment was already refunded.");
                default: return SumUpResult.Unknown("SumUp is still processing the payment.");
            }
        }

        private static string DescribeState(SumUpReaderState state)
        {
            if (state != null && state.Status == "OFFLINE") return "The card reader is offline. Still checking with SumUp...";
            switch (state == null ? "" : state.State)
            {
                case "WAITING_FOR_PIN": return "Waiting for the customer's PIN...";
                case "WAITING_FOR_SIGNATURE": return "Waiting for the customer's signature...";
                case "UPDATING_FIRMWARE": return "The card reader is updating. Please wait...";
                case "WAITING_FOR_CARD": return "Present the card on the SumUp reader.";
                default: return "Waiting for the card reader...";
            }
        }

        private static string StartError(SumUpApiException ex)
        {
            if (ex.Body.IndexOf("READER_OFFLINE", StringComparison.OrdinalIgnoreCase) >= 0)
                return "The card reader is offline. Turn it on and check its internet connection.";
            if (ex.Body.IndexOf("READER_BUSY", StringComparison.OrdinalIgnoreCase) >= 0)
                return "The card reader is busy with another payment. Wait a minute and try again.";
            if (ex.StatusCode == 401 || ex.StatusCode == 403)
                return "SumUp refused the API key. Check General Settings > SumUp.";
            if (ex.StatusCode == 404)
                return "SumUp does not know this card reader. Pair it again in General Settings > SumUp.";
            return "The payment could not be started. " + ex.Message;
        }

        // Only failures where the request cannot have left this computer.
        private static bool NeverReachedSumUp(Exception ex)
        {
            if (!(ex is HttpRequestException)) return false;
            WebException web = ex.InnerException as WebException;
            return web != null && (web.Status == WebExceptionStatus.NameResolutionFailure
                || web.Status == WebExceptionStatus.ConnectFailure
                || web.Status == WebExceptionStatus.ProxyNameResolutionFailure
                || web.Status == WebExceptionStatus.TrustFailure
                || web.Status == WebExceptionStatus.SecureChannelFailure);
        }
    }
}
