using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace OfflineRetailV2.Data
{
    /// <summary>
    /// Till Loyalty API helper aligned with Loyalty_TILL_API_INTEGRATION.md (Retail platform).
    /// </summary>
    public static class LoyaltyTillApiClient
    {
        public sealed class TenantInfo
        {
            public int BusinessId { get; set; }
            /// <summary>Set from App.config LoyaltyStoreId (Loyalty Stores UI id).</summary>
            public int StoreId { get; set; }
            public string StoreCode { get; set; } = "1";
            public string Platform { get; set; } = "retail";
            public string Source { get; set; } = "";
            public string StoreSource { get; set; } = "";
            public bool IsValid => BusinessId > 0;
            public bool HasStoreId => StoreId > 0;
        }

        public sealed class ApiResult
        {
            public bool Success { get; set; }
            public int StatusCode { get; set; }
            public string Raw { get; set; } = "";
            public string Message { get; set; } = "";
            public JObject Body { get; set; }
        }

        public static string GetAppSettingValue(string key)
        {
            try
            {
                string configPath = "";
                try { configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile; } catch { }
                if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath)) return "";
                XmlDocument doc = new XmlDocument();
                doc.Load(configPath);
                XmlNode node = doc.SelectSingleNode("/configuration/appSettings/add[@key='" + key + "']");
                if (node != null && node.Attributes != null && node.Attributes["value"] != null)
                    return (node.Attributes["value"].Value ?? "").Trim();
            }
            catch { }
            return "";
        }

        public static string GetPlatform()
        {
            string platform = (Environment.GetEnvironmentVariable("LoyaltyPlatform") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(platform))
                platform = GetAppSettingValue("LoyaltyPlatform");
            if (string.IsNullOrWhiteSpace(platform))
                platform = "retail";
            return platform.Trim().ToLowerInvariant();
        }

        public static string GetBaseUrl()
        {
            string baseUrl = (Environment.GetEnvironmentVariable("LoyaltyApiBaseUrl") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = GetAppSettingValue("LoyaltyApiBaseUrl");
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = (Settings.EvoApi ?? "").Trim();
            return (baseUrl ?? "").TrimEnd('/');
        }

        public static string GetApiKey()
        {
            string apiKey = (Environment.GetEnvironmentVariable("epos_api_key")
                ?? Environment.GetEnvironmentVariable("EPOS_API_KEY") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(apiKey))
                apiKey = GetAppSettingValue("LoyaltyApiKey");
            return apiKey;
        }

        public static string GetApiKeyHeaderName()
        {
            string headerName = (Environment.GetEnvironmentVariable("LoyaltyApiKeyHeaderName") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(headerName))
                headerName = GetAppSettingValue("LoyaltyApiKeyHeaderName");
            if (string.IsNullOrWhiteSpace(headerName))
                headerName = "X-API-KEY";
            return headerName;
        }

        /// <summary>
        /// Retail tenant without requiring CloudApiInfo:
        /// business_id = BusinessInfo.CloudId (then LoyaltyBusinessId; CloudApiInfo.UserId only if present).
        /// store_id = StoreInfo.CloudId (Loyalty matches on store_id).
        /// </summary>
        public static TenantInfo ResolveTenant()
        {
            var info = new TenantInfo
            {
                Platform = GetPlatform(),
                StoreCode = "1"
            };

            // 1) BusinessInfo.CloudId first (Retail primary — no CloudApiInfo required)
            try
            {
                var objSetup = new PosDataObject.Setup();
                objSetup.Connection = SystemVariables.Conn;
                DataTable dtBiz = objSetup.FetchBusinessRegistration();
                if (dtBiz != null && dtBiz.Rows.Count > 0 && dtBiz.Columns.Contains("CloudId"))
                {
                    int cloudId = GeneralFunctions.fnInt32(dtBiz.Rows[0]["CloudId"].ToString());
                    if (cloudId > 0)
                    {
                        info.BusinessId = cloudId;
                        info.Source = "BusinessInfo.CloudId";
                    }
                }
            }
            catch { }

            // 2) Optional config override
            if (info.BusinessId <= 0)
            {
                int cfgId = 0;
                int.TryParse((Environment.GetEnvironmentVariable("LoyaltyBusinessId")
                    ?? GetAppSettingValue("LoyaltyBusinessId") ?? "").Trim(), out cfgId);
                if (cfgId > 0)
                {
                    info.BusinessId = cfgId;
                    info.Source = "LoyaltyBusinessId";
                }
            }

            // 3) Optional CloudApiInfo.UserId only if table/row exists
            if (info.BusinessId <= 0)
            {
                try
                {
                    var objSetup = new PosDataObject.Setup();
                    objSetup.Connection = SystemVariables.Conn;
                    DataTable dt = objSetup.FetchCloudApiInfo();
                    if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("UserId"))
                    {
                        string raw = dt.Rows[0]["UserId"] != DBNull.Value ? dt.Rows[0]["UserId"].ToString() : "";
                        int parsed;
                        if (!string.IsNullOrWhiteSpace(raw) && int.TryParse(raw.Trim(), out parsed) && parsed > 0)
                        {
                            info.BusinessId = parsed;
                            info.Source = "CloudApiInfo.UserId";
                        }
                    }
                }
                catch { }
            }

            // Store: StoreInfo.CloudId as store_id (cloud matches on store_id).
            try
            {
                var objSetup = new PosDataObject.Setup();
                objSetup.Connection = SystemVariables.Conn;
                DataTable dtStore = objSetup.FetchStoreInfo();
                if (dtStore != null && dtStore.Rows.Count > 0 && dtStore.Columns.Contains("CloudId"))
                {
                    int storeCloudId = GeneralFunctions.fnInt32(
                        dtStore.Rows[0]["CloudId"] != DBNull.Value ? dtStore.Rows[0]["CloudId"].ToString() : "0");
                    if (storeCloudId > 0)
                    {
                        info.StoreId = storeCloudId;
                        info.StoreCode = storeCloudId.ToString();
                        info.StoreSource = "StoreInfo.CloudId";
                    }
                }
            }
            catch { }

            if (!info.HasStoreId)
            {
                int cfgStoreId = 0;
                int.TryParse((Environment.GetEnvironmentVariable("LoyaltyStoreId")
                    ?? GetAppSettingValue("LoyaltyStoreId") ?? "").Trim(), out cfgStoreId);
                if (cfgStoreId > 0)
                {
                    info.StoreId = cfgStoreId;
                    info.StoreCode = cfgStoreId.ToString();
                    info.StoreSource = "LoyaltyStoreId";
                }
            }

            return info;
        }

        /// <summary>Send store_id from StoreInfo.CloudId (remove store_code).</summary>
        public static void ApplyStoreToBody(IDictionary<string, object> body, TenantInfo tenant)
        {
            if (body == null || tenant == null) return;
            if (body.ContainsKey("store_code"))
                body.Remove("store_code");
            if (tenant.HasStoreId)
                body["store_id"] = tenant.StoreId;
            else
            {
                if (body.ContainsKey("store_id"))
                    body.Remove("store_id");
            }
        }

        public static string FormatStoreForError(TenantInfo tenant)
        {
            if (tenant == null) return "store=?";
            if (tenant.HasStoreId)
                return "store_id=" + tenant.StoreId + " (" + (tenant.StoreSource ?? "StoreInfo.CloudId") + ")";
            return "store_id=? (" + (tenant.StoreSource ?? "?") + ")";
        }

        public static string MissingTenantMessage()
        {
            return "Loyalty Retail tenant ID is not configured. Set BusinessInfo.CloudId to the Retail merchant id "
                + "(or App.config LoyaltyBusinessId). Optional: CloudApiInfo.UserId if that table exists.";
        }

        public static string MissingStoreMessage()
        {
            return "Loyalty store is not configured. Set StoreInfo.CloudId (or App.config LoyaltyStoreId).";
        }

        public static async Task<ApiResult> LookupMemberAsync(string loyaltyNumber = null, string phone = null)
        {
            var tenant = ResolveTenant();
            if (!tenant.IsValid)
                return Fail(0, MissingTenantMessage());

            string baseUrl = GetBaseUrl();
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Fail(0, "Loyalty API base URL is not configured.");

            object body;
            if (!string.IsNullOrWhiteSpace(phone))
            {
                body = new
                {
                    platform = tenant.Platform,
                    external_user_id = tenant.BusinessId,
                    phone = phone
                };
            }
            else
            {
                body = new
                {
                    platform = tenant.Platform,
                    external_user_id = tenant.BusinessId,
                    loyalty_number = loyaltyNumber ?? ""
                };
            }

            return await PostJsonAsync(baseUrl + "/loyalty/members/lookup", body, tenant.Platform);
        }

        public static async Task<ApiResult> RedeemAsync(object body, string platform = null)
        {
            string baseUrl = GetBaseUrl();
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Fail(0, "Loyalty API base URL is not configured.");
            return await PostJsonAsync(baseUrl + "/epos/transactions/redeem", body, platform ?? GetPlatform());
        }

        public static async Task<ApiResult> EarnAsync(object body, string platform = null)
        {
            string baseUrl = GetBaseUrl();
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Fail(0, "Loyalty API base URL is not configured.");
            return await PostJsonAsync(baseUrl + "/epos/transactions/earn", body, platform ?? GetPlatform());
        }

        public static async Task<ApiResult> RefundAsync(object body, string platform = null)
        {
            string baseUrl = GetBaseUrl();
            if (string.IsNullOrWhiteSpace(baseUrl))
                return Fail(0, "Loyalty API base URL is not configured.");
            return await PostJsonAsync(baseUrl + "/epos/transactions/refund", body, platform ?? GetPlatform());
        }

        public static string MakeReferenceId(string kind, string key)
        {
            string store = "";
            try { store = (Settings.StoreCode ?? "").Trim(); } catch { }
            if (string.IsNullOrWhiteSpace(store)) store = "STORE";
            string terminal = "";
            try { terminal = (Settings.TerminalName ?? "").Trim(); } catch { }
            if (string.IsNullOrWhiteSpace(terminal)) terminal = "TILL";
            string safeKey = string.IsNullOrWhiteSpace(key) ? Guid.NewGuid().ToString("N") : key.Trim();
            return "EPOS-RETAIL-" + store + "-" + terminal + "-" + safeKey + "-" + (kind ?? "TXN").ToUpperInvariant();
        }

        /// <summary>Stable earn reference used by till earn + void/return refund of earn.</summary>
        public static string MakeEarnReferenceId(int invoiceNo)
        {
            return "EPOS-RETAIL-" + invoiceNo + "-EARN";
        }

        private static ApiResult Fail(int status, string message)
        {
            return new ApiResult { Success = false, StatusCode = status, Message = message ?? "", Raw = message ?? "" };
        }

        private static bool IsDebugLogEnabled()
        {
            string v = (Environment.GetEnvironmentVariable("LoyaltyApiDebugLog")
                ?? GetAppSettingValue("LoyaltyApiDebugLog") ?? "").Trim();
            return string.Equals(v, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(v, "1", StringComparison.OrdinalIgnoreCase)
                || string.Equals(v, "yes", StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatJsonForLog(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return "";
            try
            {
                return JToken.Parse(json).ToString(Newtonsoft.Json.Formatting.Indented);
            }
            catch
            {
                return json;
            }
        }

        private static string InferCallName(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "loyalty";
            string u = url.ToLowerInvariant();
            if (u.Contains("/redeem")) return "redeem";
            if (u.Contains("/earn")) return "earn";
            if (u.Contains("/refund")) return "refund";
            if (u.Contains("/lookup")) return "lookup";
            return "loyalty";
        }

        /// <summary>
        /// Writes request/response JSON next to the exe under LoyaltyApiLogs\ (no API key).
        /// </summary>
        private static void WriteDebugLog(string url, string platform, string requestJson, int statusCode, string responseRaw)
        {
            if (!IsDebugLogEnabled()) return;
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dir = Path.Combine(baseDir, "LoyaltyApiLogs");
                Directory.CreateDirectory(dir);
                string fileName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + InferCallName(url) + ".txt";
                string path = Path.Combine(dir, fileName);
                var sb = new StringBuilder();
                sb.AppendLine("URL: " + (url ?? ""));
                sb.AppendLine("X-Platform: " + (platform ?? ""));
                sb.AppendLine("HTTP: " + statusCode);
                sb.AppendLine();
                sb.AppendLine("REQUEST:");
                sb.AppendLine(FormatJsonForLog(requestJson));
                sb.AppendLine();
                sb.AppendLine("RESPONSE:");
                sb.AppendLine(FormatJsonForLog(responseRaw));
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        private static async Task<ApiResult> PostJsonAsync(string url, object body, string platform)
        {
            string apiKey = GetApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
                return Fail(0, "Loyalty API key is not configured.");

            string headerName = GetApiKeyHeaderName();
            string json = JsonConvert.SerializeObject(body);

            try
            {
                using (var http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(20);
                    if (!http.DefaultRequestHeaders.Contains(headerName))
                        http.DefaultRequestHeaders.Add(headerName, apiKey);
                    if (!string.IsNullOrWhiteSpace(platform) && !http.DefaultRequestHeaders.Contains("X-Platform"))
                        http.DefaultRequestHeaders.Add("X-Platform", platform);
                    if (!http.DefaultRequestHeaders.Accept.Contains(new MediaTypeWithQualityHeaderValue("application/json")))
                        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var req = new HttpRequestMessage(HttpMethod.Post, url);
                    req.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    var resp = await http.SendAsync(req);
                    string raw = await resp.Content.ReadAsStringAsync();
                    WriteDebugLog(url, platform, json, (int)resp.StatusCode, raw);

                    string message = raw;
                    JObject bodyObj = null;
                    try
                    {
                        var tok = JToken.Parse(raw);
                        bodyObj = tok as JObject;
                        if (bodyObj != null && !string.IsNullOrWhiteSpace(bodyObj["message"]?.ToString()))
                            message = bodyObj["message"].ToString();
                    }
                    catch { }

                    bool ok = (int)resp.StatusCode >= 200 && (int)resp.StatusCode < 300;
                    return new ApiResult
                    {
                        Success = ok,
                        StatusCode = (int)resp.StatusCode,
                        Raw = raw ?? "",
                        Message = string.IsNullOrWhiteSpace(message) ? (ok ? "OK" : "Loyalty API request failed.") : message,
                        Body = bodyObj
                    };
                }
            }
            catch (Exception ex)
            {
                WriteDebugLog(url, platform, json, 0, ex.Message);
                return Fail(0, ex.Message);
            }
        }

        /// <summary>Best-effort: load LoyaltyNumber from Tender rows for an invoice.</summary>
        public static string FetchInvoiceLoyaltyNumber(int invoiceNo)
        {
            if (invoiceNo <= 0) return "";
            try
            {
                using (var conn = new SqlConnection(SystemVariables.ConnectionString))
                using (var cmd = new SqlCommand(
                    "SELECT TOP 1 LoyaltyNumber FROM Tender WHERE InvoiceNo = @Inv AND LoyaltyNumber IS NOT NULL AND LTRIM(RTRIM(LoyaltyNumber)) <> ''",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Inv", invoiceNo);
                    conn.Open();
                    object o = cmd.ExecuteScalar();
                    return o == null || o == DBNull.Value ? "" : o.ToString().Trim();
                }
            }
            catch { return ""; }
        }
    }
}
