using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace SmartpayFuse.Mockup;

/// <summary>
/// Direct Smartpay Fuse REST calls (no CyberSource SDK).
/// Host is always *.smartpayfuse.barclaycard.
/// </summary>
public sealed class FusePaymentService
{
    private static readonly HttpClient Http = CreateClient();
    private readonly FuseSettings _settings;

    public FusePaymentService(FuseSettings settings)
    {
        _settings = settings;
    }

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        c.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/hal+json"));
        return c;
    }

    public async Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken ct = default)
    {
        if (_settings.UseMockMode)
            return MockCharge(request);

        if (string.IsNullOrWhiteSpace(_settings.MerchantId) ||
            string.IsNullOrWhiteSpace(_settings.KeyId) ||
            string.IsNullOrWhiteSpace(_settings.SharedSecret))
        {
            return new ChargeResult
            {
                Success = false,
                Status = "CONFIG_ERROR",
                Reason = "Enter Merchant ID, Key ID, and Shared Secret (from Fuse Key Management), or enable Mock mode."
            };
        }

        var host = FuseSettings.NormalizeFuseHost(_settings.RunEnvironment);
        if (!host.Contains("smartpayfuse", StringComparison.OrdinalIgnoreCase) ||
            !host.Contains("barclaycard", StringComparison.OrdinalIgnoreCase))
        {
            return new ChargeResult
            {
                Success = false,
                Status = "CONFIG_ERROR",
                Reason = $"Refusing non-Fuse host '{host}'."
            };
        }

        var pan = DigitsOnly(request.CardNumber);
        var amount = request.Amount.ToString("0.00", CultureInfo.InvariantCulture);
        var reference = string.IsNullOrWhiteSpace(request.Reference)
            ? $"POS-{DateTime.Now:yyyyMMddHHmmss}"
            : request.Reference.Trim();

        var payload = new JsonObject
        {
            ["clientReferenceInformation"] = new JsonObject
            {
                ["code"] = reference
            },
            ["processingInformation"] = new JsonObject
            {
                ["capture"] = request.Capture
            },
            ["paymentInformation"] = new JsonObject
            {
                ["card"] = new JsonObject
                {
                    ["number"] = pan,
                    ["expirationMonth"] = request.ExpMonth.PadLeft(2, '0'),
                    ["expirationYear"] = NormalizeYear(request.ExpYear),
                    ["securityCode"] = string.IsNullOrWhiteSpace(request.SecurityCode)
                        ? null
                        : request.SecurityCode.Trim()
                }
            },
            ["orderInformation"] = new JsonObject
            {
                ["amountDetails"] = new JsonObject
                {
                    ["totalAmount"] = amount,
                    ["currency"] = request.Currency.Trim().ToUpperInvariant()
                },
                ["billTo"] = new JsonObject
                {
                    ["firstName"] = request.FirstName,
                    ["lastName"] = request.LastName,
                    ["address1"] = request.Address1,
                    ["locality"] = request.City,
                    ["administrativeArea"] = "LN",
                    ["postalCode"] = request.PostalCode,
                    ["country"] = request.Country,
                    ["email"] = request.Email,
                    ["phoneNumber"] = request.Phone
                }
            }
        };

        // Remove null securityCode if empty
        var cardNode = payload["paymentInformation"]!["card"]!.AsObject();
        if (cardNode["securityCode"] is null)
            cardNode.Remove("securityCode");

        var bodyJson = payload.ToJsonString(new JsonSerializerOptions
        {
            WriteIndented = false
        });

        const string requestTarget = "post /pts/v2/payments";
        var date = DateTime.UtcNow.ToString("r", CultureInfo.InvariantCulture);
        var digest = "SHA-256=" + Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(bodyJson)));

        string signatureHeader;
        try
        {
            signatureHeader = BuildHttpSignature(
                host,
                date,
                requestTarget,
                digest,
                _settings.MerchantId.Trim(),
                _settings.KeyId.Trim(),
                _settings.SharedSecret.Trim());
        }
        catch (Exception ex)
        {
            return new ChargeResult
            {
                Success = false,
                Status = "AUTH_ERROR",
                Reason = "Failed to build Fuse HTTP Signature: " + ex.Message,
                MaskedPan = MaskPan(pan)
            };
        }

        var url = $"https://{host}/pts/v2/payments";
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
        httpRequest.Content = new StringContent(bodyJson, Encoding.UTF8, "application/json");
        httpRequest.Headers.TryAddWithoutValidation("v-c-merchant-id", _settings.MerchantId.Trim());
        httpRequest.Headers.TryAddWithoutValidation("Date", date);
        httpRequest.Headers.TryAddWithoutValidation("Host", host);
        httpRequest.Headers.TryAddWithoutValidation("Digest", digest);
        httpRequest.Headers.TryAddWithoutValidation("Signature", signatureHeader);

        try
        {
            using var response = await Http.SendAsync(httpRequest, ct).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            JsonNode? root = null;
            try { root = JsonNode.Parse(responseText); }
            catch { /* leave null */ }

            var status = root?["status"]?.GetValue<string>()
                         ?? root?["reason"]?.GetValue<string>()
                         ?? response.StatusCode.ToString();

            var approved = response.IsSuccessStatusCode &&
                           status is "AUTHORIZED" or "PENDING" or "AUTHORIZED_PENDING_REVIEW";

            var message = root?["message"]?.GetValue<string>()
                          ?? root?["errorInformation"]?["message"]?.GetValue<string>()
                          ?? root?["reason"]?.GetValue<string>()
                          ?? status;

            return new ChargeResult
            {
                Success = approved,
                Status = status ?? "UNKNOWN",
                Id = root?["id"]?.GetValue<string>(),
                ReconciliationId = root?["reconciliationId"]?.GetValue<string>(),
                AuthCode = root?["processorInformation"]?["approvalCode"]?.GetValue<string>(),
                MaskedPan = MaskPan(pan),
                Reason = $"HTTP {(int)response.StatusCode} → {message}",
                RawJson = responseText
            };
        }
        catch (Exception ex)
        {
            return new ChargeResult
            {
                Success = false,
                Status = "ERROR",
                Reason = FormatException(ex),
                RawJson = FormatException(ex),
                MaskedPan = MaskPan(pan)
            };
        }
    }

    /// <summary>
    /// Smartpay Fuse / CyberSource HTTP Signature (HMAC-SHA256).
    /// </summary>
    private static string BuildHttpSignature(
        string host,
        string date,
        string requestTarget,
        string digest,
        string merchantId,
        string keyId,
        string sharedSecretBase64)
    {
        var signingString =
            $"host: {host}\n" +
            $"date: {date}\n" +
            $"(request-target): {requestTarget}\n" +
            $"digest: {digest}\n" +
            $"v-c-merchant-id: {merchantId}";

        byte[] secretBytes;
        try
        {
            secretBytes = Convert.FromBase64String(sharedSecretBase64);
        }
        catch (FormatException)
        {
            // Some portals paste secrets with whitespace/newlines
            secretBytes = Convert.FromBase64String(sharedSecretBase64.Trim().Replace("\r", "").Replace("\n", ""));
        }

        using var hmac = new HMACSHA256(secretBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingString));
        var signature = Convert.ToBase64String(hash);

        return $"keyid=\"{keyId}\", algorithm=\"HmacSHA256\", " +
               "headers=\"host date (request-target) digest v-c-merchant-id\", " +
               $"signature=\"{signature}\"";
    }

    private static string FormatException(Exception ex)
    {
        var parts = new List<string> { ex.GetType().Name + ": " + ex.Message };
        var inner = ex.InnerException;
        var depth = 0;
        while (inner != null && depth < 5)
        {
            parts.Add("Inner: " + inner.GetType().Name + ": " + inner.Message);
            inner = inner.InnerException;
            depth++;
        }
        if (!string.IsNullOrEmpty(ex.StackTrace))
            parts.Add(ex.StackTrace);
        return string.Join(Environment.NewLine, parts);
    }

    private static ChargeResult MockCharge(ChargeRequest request)
    {
        var pan = DigitsOnly(request.CardNumber);
        var last2 = pan.Length >= 2 ? pan[^2..] : "00";

        var declined = request.Amount == 10.51m || last2 == "51";
        var error = request.Amount < 0;

        if (error)
        {
            return new ChargeResult
            {
                Success = false,
                Status = "INVALID_REQUEST",
                Reason = "Mock: amount must be greater than zero.",
                MaskedPan = MaskPan(pan),
                WasMock = true,
                RawJson = "{ \"mock\": true, \"status\": \"INVALID_REQUEST\" }"
            };
        }

        if (declined)
        {
            return new ChargeResult
            {
                Success = false,
                Status = "DECLINED",
                Reason = "Mock decline (amount 10.51 or card ending 51).",
                MaskedPan = MaskPan(pan),
                WasMock = true,
                Id = $"mock-dec-{Guid.NewGuid():N}"[..20],
                RawJson = "{ \"mock\": true, \"status\": \"DECLINED\" }"
            };
        }

        return new ChargeResult
        {
            Success = true,
            Status = "AUTHORIZED",
            Reason = "Mock approved — no call to Smartpay Fuse.",
            MaskedPan = MaskPan(pan),
            AuthCode = "MOCKOK",
            Id = $"mock-{Guid.NewGuid():N}"[..18],
            ReconciliationId = $"mock-rec-{DateTime.UtcNow:HHmmss}",
            WasMock = true,
            RawJson = "{ \"mock\": true, \"status\": \"AUTHORIZED\" }"
        };
    }

    private static string DigitsOnly(string value) =>
        new string((value ?? "").Where(char.IsDigit).ToArray());

    private static string NormalizeYear(string year)
    {
        year = year.Trim();
        if (year.Length == 2)
            return "20" + year;
        return year;
    }

    private static string MaskPan(string pan)
    {
        if (string.IsNullOrEmpty(pan) || pan.Length < 4)
            return "****";
        return new string('*', Math.Max(0, pan.Length - 4)) + pan[^4..];
    }
}
