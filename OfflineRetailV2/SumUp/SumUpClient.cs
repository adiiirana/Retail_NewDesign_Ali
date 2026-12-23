using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace OfflineRetailV2.SumUp
{
    public class SumUpReader
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }

    public class SumUpTransaction
    {
        public string Id { get; set; }
        public string TransactionCode { get; set; }
        public string Status { get; set; }
        public decimal? Amount { get; set; }
        public string Raw { get; set; }
    }

    /// <summary>Ids returned when a payment is sent to a reader. CheckoutId can be empty.</summary>
    public class SumUpReaderCheckout
    {
        public string ClientTransactionId { get; set; }
        public string CheckoutId { get; set; }
    }

    /// <summary>Last known state of a reader (GET .../readers/{id}/status).</summary>
    public class SumUpReaderState
    {
        public string Status { get; set; }              // ONLINE | OFFLINE
        public string State { get; set; }               // IDLE | WAITING_FOR_CARD | WAITING_FOR_PIN | ...
        public DateTime? LastActivityUtc { get; set; }
    }

    public class SumUpCheckout
    {
        public string Id { get; set; }
        public string Status { get; set; }              // PENDING | PAID | FAILED | EXPIRED
        public string HostedCheckoutUrl { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public bool MerchantSandbox { get; set; }
        public bool RequiresNextStep { get; set; }      // 3D Secure or other customer action
    }

    public class SumUpApiException : Exception
    {
        public int StatusCode { get; private set; }
        public string Body { get; private set; }

        public SumUpApiException(int statusCode, string body)
            : base(SumUpClient.ExtractMessage(statusCode, body))
        {
            StatusCode = statusCode;
            Body = body ?? "";
        }
    }

    /// <summary>
    /// Thin HTTP wrapper over the SumUp Cloud API (https://api.sumup.com).
    /// Used by General Settings to verify credentials and pair / list / remove Solo readers,
    /// and by the tender screen to take card payments.
    /// </summary>
    public class SumUpClient
    {
        private static readonly HttpClient http = CreateHttp();

        private readonly string apiKey;
        private readonly string merchantCode;
        private readonly string baseUrl;

        public SumUpClient(string apiKey, string merchantCode, string baseUrl = "https://api.sumup.com/")
        {
            this.apiKey = apiKey;
            this.merchantCode = merchantCode;
            this.baseUrl = baseUrl;
        }

        private static HttpClient CreateHttp()
        {
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
            HttpClient c = new HttpClient();
            c.Timeout = TimeSpan.FromSeconds(30);
            return c;
        }

        private string ReadersPath { get { return "v0.1/merchants/" + Uri.EscapeDataString(merchantCode) + "/readers"; } }

        private async Task<string> SendAsync(HttpMethod method, string path, object body)
        {
            using (HttpRequestMessage req = new HttpRequestMessage(method, baseUrl + path))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                if (body != null)
                    req.Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                try
                {
                    using (HttpResponseMessage res = await http.SendAsync(req).ConfigureAwait(false))
                    {
                        string text = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!res.IsSuccessStatusCode)
                            throw new SumUpApiException((int)res.StatusCode, text);
                        return text;
                    }
                }
                // Same exception types and inner error (the payment flow depends on them), with a message the cashier can use.
                catch (HttpRequestException ex)
                {
                    throw new HttpRequestException(ConnectionMessage(ex.InnerException as System.Net.WebException), ex.InnerException);
                }
                catch (TaskCanceledException ex)
                {
                    throw new TaskCanceledException("SumUp did not answer in time. Check the internet connection.", ex);
                }
            }
        }

        private static string ConnectionMessage(System.Net.WebException web)
        {
            if (web != null && (web.Status == System.Net.WebExceptionStatus.TrustFailure
                || web.Status == System.Net.WebExceptionStatus.SecureChannelFailure))
                return "A secure connection to SumUp could not be made. Check this computer's date and time, and its antivirus or firewall.";
            if (web != null && (web.Status == System.Net.WebExceptionStatus.ConnectFailure
                || web.Status == System.Net.WebExceptionStatus.NameResolutionFailure))
                return "SumUp could not be reached. Check the internet connection of this till.";
            return "The connection to SumUp was lost. Check the internet connection of this till.";
        }

        private static SumUpReader ParseReader(JToken t)
        {
            return new SumUpReader
            {
                Id = (string)t["id"],
                Name = (string)t["name"],
                Status = (string)t["status"]
            };
        }

        /// <summary>Lists readers; succeeds only when the API key and merchant code are valid.</summary>
        public async Task<List<SumUpReader>> ListReadersAsync()
        {
            JObject o = JObject.Parse(await SendAsync(HttpMethod.Get, ReadersPath, null).ConfigureAwait(false));
            List<SumUpReader> list = new List<SumUpReader>();
            JToken items = o["items"] ?? o["data"];
            if (items != null)
                foreach (JToken t in items) list.Add(ParseReader(t));
            return list;
        }

        public async Task<SumUpReader> PairReaderAsync(string pairingCode, string name)
        {
            string text = await SendAsync(HttpMethod.Post, ReadersPath,
                new { pairing_code = pairingCode, name = name }).ConfigureAwait(false);
            JObject o = JObject.Parse(text);
            return ParseReader(o["data"] ?? o);
        }

        public Task DeleteReaderAsync(string readerId)
        {
            return SendAsync(HttpMethod.Delete, ReadersPath + "/" + Uri.EscapeDataString(readerId), null);
        }

        /// <summary>Sends an amount to a paired Solo reader. Accepted does not mean paid.</summary>
        public async Task<SumUpReaderCheckout> StartReaderCheckoutAsync(string readerId, decimal amount, string currency,
            string description, string appId, string affiliateKey, string foreignTransactionId)
        {
            var body = new
            {
                total_amount = new
                {
                    currency = currency,
                    minor_unit = 2,
                    value = (long)decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero)
                },
                description = description,
                affiliate = new { app_id = appId, key = affiliateKey, foreign_transaction_id = foreignTransactionId }
            };
            string text = await SendAsync(HttpMethod.Post, ReadersPath + "/" + Uri.EscapeDataString(readerId) + "/checkout", body).ConfigureAwait(false);
            JObject o = JObject.Parse(text);
            JToken data = o["data"] ?? o;
            return new SumUpReaderCheckout
            {
                ClientTransactionId = (string)data["client_transaction_id"] ?? "",
                CheckoutId = (string)data["checkout_id"] ?? ""
            };
        }

        /// <summary>Status of a reader checkout: PENDING, SUCCESSFUL, FAILED or CANCELLED. "" when SumUp does not know it.</summary>
        public async Task<string> GetReaderCheckoutStatusAsync(string readerId, string checkoutId)
        {
            try
            {
                JObject o = JObject.Parse(await SendAsync(HttpMethod.Get, ReadersPath + "/" + Uri.EscapeDataString(readerId)
                    + "/checkout/" + Uri.EscapeDataString(checkoutId), null).ConfigureAwait(false));
                JToken data = o["data"] ?? o;
                return ((string)data["status"] ?? "").ToUpperInvariant();
            }
            catch (SumUpApiException ex)
            {
                if (ex.StatusCode == 404) return "";
                throw;
            }
        }

        public async Task<SumUpReaderState> GetReaderStateAsync(string readerId)
        {
            JObject o = JObject.Parse(await SendAsync(HttpMethod.Get, ReadersPath + "/" + Uri.EscapeDataString(readerId) + "/status", null).ConfigureAwait(false));
            JToken data = o["data"] ?? o;
            JToken last = data["last_activity"];
            return new SumUpReaderState
            {
                Status = ((string)data["status"] ?? "").ToUpperInvariant(),
                State = ((string)data["state"] ?? "").ToUpperInvariant(),
                LastActivityUtc = last == null || last.Type == JTokenType.Null ? (DateTime?)null : ((DateTime)last).ToUniversalTime()
            };
        }

        public Task TerminateReaderCheckoutAsync(string readerId)
        {
            return SendAsync(HttpMethod.Post, ReadersPath + "/" + Uri.EscapeDataString(readerId) + "/terminate", new { });
        }

        /// <summary>
        /// Looks the transaction up by client_transaction_id, or by our own reference when the reply that carried
        /// that id was lost. Returns null while SumUp has not created it yet.
        /// Status is SUCCESSFUL, FAILED, CANCELLED, PENDING or REFUNDED.
        /// </summary>
        public async Task<SumUpTransaction> GetTransactionAsync(string clientTransactionId, string foreignTransactionId = "")
        {
            string query = string.IsNullOrEmpty(clientTransactionId)
                ? "foreign_transaction_id=" + Uri.EscapeDataString(foreignTransactionId)
                : "client_transaction_id=" + Uri.EscapeDataString(clientTransactionId);
            string text;
            try
            {
                text = await SendAsync(HttpMethod.Get, "v2.1/merchants/" + Uri.EscapeDataString(merchantCode)
                    + "/transactions?" + query, null).ConfigureAwait(false);
            }
            catch (SumUpApiException ex)
            {
                if (ex.StatusCode == 404) return null;
                throw;
            }
            JToken t = JToken.Parse(text);
            if (t is JObject && t["items"] is JArray) t = ((JArray)t["items"]).Count > 0 ? t["items"][0] : null;
            if (t == null || t.Type != JTokenType.Object) return null;
            return new SumUpTransaction
            {
                Id = (string)t["id"],
                TransactionCode = (string)t["transaction_code"],
                Status = ((string)t["status"] ?? "").ToUpperInvariant(),
                Amount = (decimal?)t["amount"],
                Raw = text
            };
        }

        private static SumUpCheckout ParseCheckout(string text)
        {
            JObject o = JObject.Parse(text);
            string txnId = (string)o["transaction_id"];
            string txnCode = (string)o["transaction_code"];
            JToken txs = o["transactions"];
            if (string.IsNullOrEmpty(txnId) && txs is JArray && ((JArray)txs).Count > 0)
            {
                txnId = (string)txs[0]["id"];
                txnCode = (string)txs[0]["transaction_code"];
            }
            return new SumUpCheckout
            {
                Id = (string)o["id"],
                Status = ((string)o["status"] ?? "").ToUpperInvariant(),
                HostedCheckoutUrl = (string)o["hosted_checkout_url"],
                TransactionId = txnId,
                TransactionCode = txnCode,
                MerchantSandbox = (bool?)o["merchant_sandbox"] == true,
                RequiresNextStep = o["next_step"] != null
            };
        }

        /// <summary>Creates an online checkout with a SumUp-hosted payment page. amount is in major units (15.00).</summary>
        public async Task<SumUpCheckout> CreateHostedCheckoutAsync(string checkoutReference, decimal amount, string currency, string description)
        {
            string text = await SendAsync(HttpMethod.Post, "v0.1/checkouts", new
            {
                checkout_reference = checkoutReference,
                amount = decimal.Round(amount, 2),
                currency = currency,
                merchant_code = merchantCode,
                description = description,
                hosted_checkout = new { enabled = true }
            }).ConfigureAwait(false);
            return ParseCheckout(text);
        }

        /// <summary>POST /v0.1/checkouts with the sale data. amount is in major units (15.00).</summary>
        public async Task<SumUpCheckout> CreateCheckoutAsync(string checkoutReference, decimal amount, string currency, string description)
        {
            string text = await SendAsync(HttpMethod.Post, "v0.1/checkouts", new
            {
                checkout_reference = checkoutReference,
                amount = decimal.Round(amount, 2),
                currency = currency,
                merchant_code = merchantCode,
                description = description,
                purpose = "CHECKOUT",
                hosted_checkout = new { enabled = true }
            }).ConfigureAwait(false);
            return ParseCheckout(text);
        }

        public async Task<SumUpCheckout> GetCheckoutAsync(string checkoutId)
        {
            string text = await SendAsync(HttpMethod.Get, "v0.1/checkouts/" + Uri.EscapeDataString(checkoutId), null).ConfigureAwait(false);
            return ParseCheckout(text);
        }

        /// <summary>
        /// Pays a checkout with raw card details (PUT /v0.1/checkouts/{id}). Only for SANDBOX testing with SumUp's published
        /// test cards: raw card numbers must never be sent from a live till (PCI DSS).
        /// </summary>
        public async Task<SumUpCheckout> PayCheckoutWithCardAsync(string checkoutId, string cardholderName, string cardNumber,
            string expiryMonth, string expiryYear, string cvv)
        {
            string text = await SendAsync(HttpMethod.Put, "v0.1/checkouts/" + Uri.EscapeDataString(checkoutId), new
            {
                payment_type = "card",
                card = new
                {
                    name = cardholderName,
                    number = cardNumber,
                    expiry_month = expiryMonth,
                    expiry_year = expiryYear,
                    cvv = cvv
                }
            }).ConfigureAwait(false);
            return ParseCheckout(text);
        }

        public Task DeactivateCheckoutAsync(string checkoutId)
        {
            return SendAsync(HttpMethod.Delete, "v0.1/checkouts/" + Uri.EscapeDataString(checkoutId), null);
        }

        internal static string ExtractMessage(int statusCode, string body)
        {
            string raw = string.IsNullOrWhiteSpace(body) ? "" : body.Trim();
            if (raw.Length > 400) raw = raw.Substring(0, 400);
            try
            {
                JObject o = JObject.Parse(body);
                string m = (string)(o["message"] ?? o["detail"] ?? o["error_message"] ?? o["title"]);
                if (!string.IsNullOrEmpty(m)) return "SumUp error " + statusCode + ": " + m + "\r\n" + raw;
            }
            catch { }
            return "SumUp error " + statusCode + (raw == "" ? "." : ": " + raw);
        }
    }
}
