using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OfflineRetailV2.Data
{
    /// <summary>
    /// Shared country list + E.164 builder for Loyalty till phone lookup
    /// (optional national trunk 0, same rules as customer form storage).
    /// </summary>
    public static class LoyaltyPhoneLookupHelper
    {
        private const string ConfigRelativePath = @"Config\LoyaltyCountryFormats.json";
        private static readonly object Sync = new object();
        private static List<LoyaltyPhoneCountry> _countries;

        public sealed class LoyaltyPhoneCountry
        {
            public string DisplayName { get; set; }
            public string DialCodeDigits { get; set; }
            public string DialCodeLabel { get; set; }
            public string MaskPattern { get; set; }
            public int LocalDigits { get; set; }
            public string ComboDisplayText => DialCodeLabel + " (" + DisplayName + ")";
            public string ComboKey => DialCodeDigits + "|" + DisplayName;
        }

        private sealed class LoyaltyPhoneCountryConfig
        {
            public string DisplayName { get; set; }
            public string DialCodeDigits { get; set; }
            public int LocalDigits { get; set; }
            public string MaskPattern { get; set; }
        }

        public static IReadOnlyList<LoyaltyPhoneCountry> GetCountries()
        {
            EnsureLoaded();
            return _countries;
        }

        public static LoyaltyPhoneCountry GetDefaultUkCountry()
        {
            EnsureLoaded();
            return _countries.FirstOrDefault(c => c.DialCodeDigits == "44" && c.DisplayName == "United Kingdom")
                ?? _countries.FirstOrDefault();
        }

        public static LoyaltyPhoneCountry FindByComboKey(string comboKey)
        {
            EnsureLoaded();
            if (string.IsNullOrWhiteSpace(comboKey)) return GetDefaultUkCountry();
            return _countries.FirstOrDefault(c =>
                       string.Equals(c.ComboKey, comboKey.Trim(), StringComparison.OrdinalIgnoreCase))
                   ?? GetDefaultUkCountry();
        }

        /// <summary>Allows optional leading trunk 0 on top of configured LocalDigits.</summary>
        public static int GetMaxLocalDigits(LoyaltyPhoneCountry country)
        {
            int local = country != null && country.LocalDigits > 0 ? country.LocalDigits : 11;
            return local + 1;
        }

        public static string DigitsOnly(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            var sb = new System.Text.StringBuilder(raw.Length);
            foreach (char c in raw)
            {
                if (c >= '0' && c <= '9') sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>Strip one national trunk 0 if present.</summary>
        public static string StripTrunkZero(string localDigits)
        {
            if (string.IsNullOrEmpty(localDigits)) return "";
            if (localDigits.StartsWith("0", StringComparison.Ordinal) && localDigits.Length > 1)
                return localDigits.Substring(1);
            return localDigits;
        }

        /// <summary>
        /// Build E.164-style digits (no +): dial code + NSN with trunk 0 stripped.
        /// </summary>
        public static string BuildE164Digits(LoyaltyPhoneCountry country, string localRaw)
        {
            string localDigits = DigitsOnly(localRaw);
            if (string.IsNullOrEmpty(localDigits)) return "";

            int maxLocal = GetMaxLocalDigits(country);
            if (localDigits.Length > maxLocal)
                localDigits = localDigits.Substring(0, maxLocal);

            string nsn = StripTrunkZero(localDigits);
            if (string.IsNullOrEmpty(nsn)) return "";

            string dial = country != null ? (country.DialCodeDigits ?? "").Trim() : "";
            if (string.IsNullOrEmpty(dial)) return nsn;
            return dial + nsn;
        }

        public static bool IsCompleteEnoughForLookup(LoyaltyPhoneCountry country, string localRaw)
        {
            string e164 = BuildE164Digits(country, localRaw);
            if (string.IsNullOrEmpty(e164)) return false;
            string dial = country != null ? (country.DialCodeDigits ?? "") : "";
            // Need at least dial + a few NSN digits
            return e164.Length > dial.Length + 3;
        }

        private static void EnsureLoaded()
        {
            if (_countries != null) return;
            lock (Sync)
            {
                if (_countries != null) return;
                _countries = LoadCountries();
            }
        }

        private static List<LoyaltyPhoneCountry> LoadCountries()
        {
            var list = new List<LoyaltyPhoneCountry>();
            try
            {
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigRelativePath);
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    var configured = JsonConvert.DeserializeObject<List<LoyaltyPhoneCountryConfig>>(json);
                    if (configured != null)
                    {
                        foreach (var c in configured)
                        {
                            if (c == null) continue;
                            string name = (c.DisplayName ?? "").Trim();
                            string dial = (c.DialCodeDigits ?? "").Trim();
                            if (name == "" || dial == "") continue;
                            int localDigits = c.LocalDigits > 0 ? c.LocalDigits : 15;
                            list.Add(new LoyaltyPhoneCountry
                            {
                                DisplayName = name,
                                DialCodeDigits = dial,
                                DialCodeLabel = "+" + dial,
                                LocalDigits = localDigits,
                                MaskPattern = string.IsNullOrWhiteSpace(c.MaskPattern)
                                    ? new string('0', localDigits)
                                    : c.MaskPattern
                            });
                        }
                    }
                }
            }
            catch { }

            if (list.Count == 0)
            {
                list.Add(new LoyaltyPhoneCountry
                {
                    DisplayName = "United Kingdom",
                    DialCodeDigits = "44",
                    DialCodeLabel = "+44",
                    LocalDigits = 11,
                    MaskPattern = "00000 000000"
                });
                list.Add(new LoyaltyPhoneCountry
                {
                    DisplayName = "Pakistan",
                    DialCodeDigits = "92",
                    DialCodeLabel = "+92",
                    LocalDigits = 11,
                    MaskPattern = "0000 0000000"
                });
                list.Add(new LoyaltyPhoneCountry
                {
                    DisplayName = "United States",
                    DialCodeDigits = "1",
                    DialCodeLabel = "+1",
                    LocalDigits = 10,
                    MaskPattern = "(000) 000-0000"
                });
            }

            return list
                .OrderBy(c => c.DisplayName)
                .ThenBy(c => c.DialCodeDigits)
                .ToList();
        }
    }
}
