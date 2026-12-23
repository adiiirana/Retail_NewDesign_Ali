using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Xml;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_POSTenderLoyaltyRedeemDlg : Window
    {
        private string GetAppSettingValue(string key)
        {
            try
            {
                string configPath = "";
                try { configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile; } catch { }
                if (string.IsNullOrWhiteSpace(configPath)) return "";
                if (!File.Exists(configPath)) return "";

                XmlDocument doc = new XmlDocument();
                doc.Load(configPath);
                XmlNode node = doc.SelectSingleNode("/configuration/appSettings/add[@key='" + key + "']");
                if (node != null && node.Attributes != null && node.Attributes["value"] != null)
                    return (node.Attributes["value"].Value ?? "").Trim();
            }
            catch { }
            return "";
        }

        private int GetBusinessIdFromCloudApiInfo()
        {
            var tenant = LoyaltyTillApiClient.ResolveTenant();
            if (tenant.IsValid) return tenant.BusinessId;
            return BusinessId > 0 ? BusinessId : 0;
        }

        /// <summary>Retail till must identify platform as retail (body + X-Platform header).</summary>
        private string GetLoyaltyPlatform()
        {
            return LoyaltyTillApiClient.GetPlatform();
        }

        public string LoyaltyApiBaseUrl { get; set; }
        public int BusinessId { get; set; } = 1;
        public int StoreId { get; set; } = 1;
        public double BillAmount { get; set; } = 0;
        public int RewardId { get; set; } = 1;
        public double MaxRedeemAmount { get; set; } = 0;

        public IList<object> Items { get; set; } = new List<object>();
        public IList<object> NonPointsTenders { get; set; } = new List<object>();

        public Action<int, double> ApplyRedeemCallback { get; set; }
        public Action RollbackTenderCallback { get; set; }
        public Action<int> SwitchCustomerCallback { get; set; }

        public int CurrentOrderCustomerId { get; set; } = 0;
        public string CurrentOrderCustomerLoyaltyPhone { get; set; } = "";
        public string CurrentOrderCustomerName { get; set; } = "";

        // Selected redeem data returned to frmPOSTenderDlg.
        public int SelectedMemberId { get; private set; }
        public int SelectedPointsToRedeem { get; private set; }
        public double SelectedRedeemValue { get; private set; }
        public int SelectedRewardId { get; private set; }
        public int SelectedBusinessId { get; private set; }
        public int SelectedStoreId { get; private set; }
        public string SelectedLoyaltyNumber { get; private set; } = "";
        public string SelectedRedeemReferenceId { get; private set; } = "";
        public bool RedeemApiCompleted { get; private set; }

        private bool _redeemApplied = false;
        private int _memberId = 0;
        private int _memberPointsBalance = 0;
        private double _memberValue = 0;
        private string _currencySymbol = "";
        private string _firstName = "";
        private string _lastName = "";
        private string _tier = "";
        private string _phone = "";
        private string _email = "";
        private string _loyaltyNumber = "";
        private int _lookupBusinessId = 0;

        private int _pointsToRedeem = 0;
        private double _redeemValue = 0;
        private bool _isPhoneMatchedWithOrderCustomer = true;

        private bool _updatingLookupMode;
        private bool _loadingPhoneCountry;

        private bool IsPhoneLookupMode => rbPhoneNumber != null && rbPhoneNumber.IsChecked == true;

        private LoyaltyPhoneLookupHelper.LoyaltyPhoneCountry GetSelectedPhoneCountry()
        {
            if (cmbPhoneCountryCode?.SelectedItem is LoyaltyPhoneLookupHelper.LoyaltyPhoneCountry selected)
                return selected;
            string key = (cmbPhoneCountryCode?.SelectedValue ?? "").ToString();
            return LoyaltyPhoneLookupHelper.FindByComboKey(key);
        }

        private string NormalizeLoyaltyNumber(string raw)
        {
            return LoyaltyPhoneLookupHelper.DigitsOnly(raw);
        }

        private string GetLookupInputForMode()
        {
            string raw = (txtLoyaltyNumber?.Text ?? "").Trim().Replace(" ", "");
            if (IsPhoneLookupMode)
            {
                if (string.IsNullOrWhiteSpace(raw))
                    return "";
                return LoyaltyPhoneLookupHelper.BuildE164Digits(GetSelectedPhoneCountry(), raw);
            }
            return NormalizeLoyaltyNumber(raw);
        }

        private void LookupModeRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_updatingLookupMode) return;
            if (IsPhoneLookupMode)
                ApplyPhoneLookupMode();
            else
                ApplyLoyaltyIdLookupMode(clearInput: true);
        }

        private void ResetToLoyaltyIdMode(bool clearInput)
        {
            _updatingLookupMode = true;
            try
            {
                if (rbLoyaltyId != null) rbLoyaltyId.IsChecked = true;
                if (rbPhoneNumber != null) rbPhoneNumber.IsChecked = false;
            }
            finally
            {
                _updatingLookupMode = false;
            }
            ApplyLoyaltyIdLookupMode(clearInput);
        }

        private void ApplyLoyaltyIdLookupMode(bool clearInput)
        {
            SetPhoneCountryUiVisible(false);
            if (txtLookupFieldLabel != null) txtLookupFieldLabel.Text = "Loyalty ID";
            if (txtLoyaltyNumber != null)
            {
                txtLoyaltyNumber.InfoText = "Enter loyalty ID";
                if (clearInput) txtLoyaltyNumber.Text = "";
            }
        }

        private void ApplyPhoneLookupMode()
        {
            SetPhoneCountryUiVisible(true);
            _loadingPhoneCountry = true;
            try
            {
                var uk = LoyaltyPhoneLookupHelper.GetDefaultUkCountry();
                if (cmbPhoneCountryCode != null && uk != null)
                    cmbPhoneCountryCode.SelectedValue = uk.ComboKey;
            }
            finally
            {
                _loadingPhoneCountry = false;
            }
            if (txtLookupFieldLabel != null) txtLookupFieldLabel.Text = "Phone Number";
            if (txtLoyaltyNumber != null)
            {
                txtLoyaltyNumber.InfoText = "Enter local number (leading 0 optional)";
                txtLoyaltyNumber.Text = "";
            }
        }

        private void InitializePhoneCountryCombo()
        {
            if (cmbPhoneCountryCode == null) return;
            _loadingPhoneCountry = true;
            try
            {
                cmbPhoneCountryCode.ItemsSource = LoyaltyPhoneLookupHelper.GetCountries();
                var uk = LoyaltyPhoneLookupHelper.GetDefaultUkCountry();
                cmbPhoneCountryCode.SelectedValue = uk != null ? uk.ComboKey : null;
            }
            finally
            {
                _loadingPhoneCountry = false;
            }
        }

        private void SetPhoneCountryUiVisible(bool visible)
        {
            if (colPhoneCountry != null)
                colPhoneCountry.Width = visible ? new GridLength(150) : new GridLength(0);
            if (colPhoneCountryGap != null)
                colPhoneCountryGap.Width = visible ? new GridLength(8) : new GridLength(0);
            if (cmbPhoneCountryCode != null)
                cmbPhoneCountryCode.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }

        private void CmbPhoneCountryCode_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (_loadingPhoneCountry) return;
            TrimLocalPhoneToMaxLength();
        }

        private void TrimLocalPhoneToMaxLength()
        {
            if (txtLoyaltyNumber == null || !IsPhoneLookupMode) return;
            string digits = LoyaltyPhoneLookupHelper.DigitsOnly(txtLoyaltyNumber.Text);
            int max = LoyaltyPhoneLookupHelper.GetMaxLocalDigits(GetSelectedPhoneCountry());
            if (digits.Length > max)
                digits = digits.Substring(0, max);
            if (txtLoyaltyNumber.Text != digits)
                txtLoyaltyNumber.Text = digits;
        }

        public frm_POSTenderLoyaltyRedeemDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCommand);
        }

        private void OnCloseCommand(object obj)
        {
            CloseKeyboards();
            DialogResult = false;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            btnRedeem.IsEnabled = false;
            if (btnRedeemFooter != null) btnRedeemFooter.IsEnabled = false;
            pnlLookup.Visibility = Visibility.Visible;
            pnlResult.Visibility = Visibility.Collapsed;
            SetLookupStatus(null);
            txtMemberName.Text = "-";
            txtTier.Text = "-";
            txtPhone.Text = "-";
            txtEmail.Text = "-";
            txtRewardDollars.Text = "-";
            txtPointsBalance.Text = "-";
            txtRedeemSummary.Text = "";
            SetResultStatus(null);
            SetLoadingUI(false);
            InitializePhoneCountryCombo();
            ResetToLoyaltyIdMode(clearInput: true);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
            DialogResult = false;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
            DialogResult = false;
            Close();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtLoyaltyNumber.Text = "";
            txtLookupStatus.Text = "";
        }

        private void KeyPadButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as System.Windows.Controls.Button;
            if (btn == null) return;

            string tag = (btn.Tag ?? "").ToString();
            string current = txtLoyaltyNumber?.Text ?? "";
            bool phoneMode = IsPhoneLookupMode;

            if (tag == "C")
            {
                txtLoyaltyNumber.Text = "";
                return;
            }
            if (tag == "Back")
            {
                if (!string.IsNullOrEmpty(current))
                    txtLoyaltyNumber.Text = current.Substring(0, current.Length - 1);
                return;
            }

            if (phoneMode)
            {
                string digits = LoyaltyPhoneLookupHelper.DigitsOnly(current);
                int max = LoyaltyPhoneLookupHelper.GetMaxLocalDigits(GetSelectedPhoneCountry());
                if (digits.Length >= max) return;
                txtLoyaltyNumber.Text = digits + tag;
            }
            else
            {
                if (current.Length >= 20) return;
                txtLoyaltyNumber.Text = current + tag;
            }
        }

        private async void BtnLookup_Click(object sender, RoutedEventArgs e)
        {
            await LookupMemberAsync();
        }

        private async Task LookupMemberAsync()
        {
            string baseUrl = (LoyaltyApiBaseUrl ?? "").Trim();
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = (Environment.GetEnvironmentVariable("LoyaltyApiBaseUrl") ?? "").Trim();
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = GetAppSettingValue("LoyaltyApiBaseUrl");
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = (Settings.EvoApi ?? "").Trim();

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                SetLookupStatus("Loyalty API base URL is not configured.", isError: true);
                return;
            }
            baseUrl = baseUrl.TrimEnd('/');

            _redeemApplied = false;
            btnRedeem.IsEnabled = false;
            if (btnRedeemFooter != null) btnRedeemFooter.IsEnabled = false;
            if (btnSwitchCustomer != null) btnSwitchCustomer.Visibility = Visibility.Collapsed;
            SetResultStatus(null);
            pnlResult.Visibility = Visibility.Collapsed;
            pnlLookup.Visibility = Visibility.Visible;

            _pointsToRedeem = 0;
            _redeemValue = 0;

            bool phoneMode = IsPhoneLookupMode;
            string lookupValue = GetLookupInputForMode();
            if (string.IsNullOrWhiteSpace(lookupValue))
            {
                DocMessage.MsgEnter(phoneMode ? "Phone Number" : "Loyalty ID");
                txtLoyaltyNumber.Focus();
                return;
            }

            _loyaltyNumber = lookupValue;
            if (!phoneMode && txtLoyaltyNumber != null)
                txtLoyaltyNumber.Text = lookupValue;

            try
            {
                SetLookupStatus("Looking up...", isError: false);
                btnLookup.IsEnabled = false;
                SetLoadingUI(true, "Fetching member...");

                int effectiveBusinessId = GetBusinessIdFromCloudApiInfo();
                _lookupBusinessId = effectiveBusinessId;
                string platform = GetLoyaltyPlatform();
                if (effectiveBusinessId <= 0)
                {
                    SetLookupStatus(LoyaltyTillApiClient.MissingTenantMessage(), isError: true);
                    return;
                }

                var apiResponse = phoneMode
                    ? await LoyaltyTillApiClient.LookupMemberAsync(phone: lookupValue)
                    : await LoyaltyTillApiClient.LookupMemberAsync(loyaltyNumber: lookupValue);
                string raw = apiResponse.Raw ?? "";

                    if (!apiResponse.Success)
                    {
                        string apiMessage = apiResponse.Message;
                        if (string.IsNullOrWhiteSpace(apiMessage) && !string.IsNullOrWhiteSpace(raw))
                            apiMessage = raw.Trim();
                        if (string.IsNullOrWhiteSpace(apiMessage))
                            apiMessage = "Loyalty lookup failed.";

                        if (btnSwitchCustomer != null) btnSwitchCustomer.Visibility = Visibility.Collapsed;

                        string msg;
                        int statusCode = apiResponse.StatusCode;
                        if (statusCode == 401)
                        {
                            msg = apiMessage.StartsWith("Lookup failed", StringComparison.OrdinalIgnoreCase)
                                ? "Loyalty API key is missing or invalid (401)."
                                : apiMessage + " (HTTP 401 — check LoyaltyApiKey / EPOS_API_KEY.)";
                        }
                        else
                        {
                            msg = apiMessage;
                            if (!msg.Contains("HTTP " + statusCode))
                                msg = msg.TrimEnd('.') + " (HTTP " + statusCode +
                                     ", external_user_id=" + effectiveBusinessId +
                                     ", platform=" + platform + ").";
                        }

                        SetLookupStatus(msg, isError: true);
                        return;
                    }

                    var token = apiResponse.Body ?? JToken.Parse(raw);
                    if (token is JObject obj)
                    {
                        if (obj["multiple_matches"]?.ToObject<bool>() == true)
                        {
                            if (btnSwitchCustomer != null) btnSwitchCustomer.Visibility = Visibility.Collapsed;
                            SetLookupStatus("Multiple members matched. Please enter a more specific " + (phoneMode ? "phone number." : "loyalty ID."), isError: true);
                            return;
                        }

                        _memberId = obj["member_id"]?.ToObject<int>() ?? 0;
                        _memberPointsBalance = obj["points_balance"]?.ToObject<int>() ?? 0;
                        _memberValue = obj["currency_value"]?.ToObject<double>() ?? 0;
                        _currencySymbol = obj["currency_symbol"]?.ToString() ?? "";
                        _firstName = obj["first_name"]?.ToString() ?? "";
                        _lastName = obj["last_name"]?.ToString() ?? "";
                        _tier = obj["tier"]?.ToString() ?? "";
                        _phone = obj["phone"]?.ToString() ?? "";
                        _email = obj["email"]?.ToString() ?? "";
                        _loyaltyNumber = obj["loyalty_number"]?.ToString() ?? _loyaltyNumber;
                    }

                    string memberName = string.Join(" ", (_firstName ?? "").Trim(), (_lastName ?? "").Trim()).Trim();
                    txtMemberName.Text = string.IsNullOrWhiteSpace(memberName) ? "-" : memberName;
                    txtTier.Text = string.IsNullOrWhiteSpace(_tier) ? "-" : _tier;
                    txtPhone.Text = string.IsNullOrWhiteSpace(_phone) ? "-" : ("Phone: " + _phone);
                    txtEmail.Text = string.IsNullOrWhiteSpace(_email) ? "-" : ("Email: " + _email);

                    txtRewardDollars.Text = $"{_currencySymbol} {GeneralFunctions.FormatDouble1(_memberValue)}";
                    txtPointsBalance.Text = $"{_memberPointsBalance} points";

                    _isPhoneMatchedWithOrderCustomer = IsOrderCustomerPhoneMatched(_phone);

                    pnlLookup.Visibility = Visibility.Collapsed;
                    pnlResult.Visibility = Visibility.Visible;
                    bool canRedeem = _memberId > 0 && (_memberPointsBalance > 0) && (_memberValue > 0) && _isPhoneMatchedWithOrderCustomer;
                    btnRedeem.IsEnabled = canRedeem;
                    if (btnRedeemFooter != null) btnRedeemFooter.IsEnabled = btnRedeem.IsEnabled;
                    if (btnSwitchCustomer != null)
                        btnSwitchCustomer.Visibility = _isPhoneMatchedWithOrderCustomer ? Visibility.Collapsed : Visibility.Visible;
                    _redeemApplied = false;
                    if (_isPhoneMatchedWithOrderCustomer)
                    {
                        SetResultStatus(null);
                        SetLookupStatus(null);
                    }
                    else
                    {
                        SetResultStatus("This loyalty number does not belong to the selected customer. Please tap Switch Customer or enter a different loyalty number.");
                        SetLookupStatus("This loyalty number does not belong to the selected customer. Please tap Switch Customer or enter a different loyalty number.", isError: true);
                    }
            }
            catch (Exception ex)
            {
                SetLookupStatus(ex.Message, isError: true);
            }
            finally
            {
                btnLookup.IsEnabled = true;
                SetLoadingUI(false);
            }
        }

        private void BtnRedeem_Click(object sender, RoutedEventArgs e)
        {
            if (_memberId <= 0 || _memberPointsBalance <= 0)
                return;

            double maxAmount = MaxRedeemAmount;
            if (maxAmount <= 0) maxAmount = 0;

            // Clamp redeem value to remaining tender balance.
            double requestedRedeemValue = _memberValue;
            if (requestedRedeemValue <= 0) return;

            _redeemValue = Math.Min(requestedRedeemValue, maxAmount);
            if (_redeemValue <= 0) return;

            // If value is proportional to points, scale points accordingly.
            _pointsToRedeem = (int)Math.Round((_memberPointsBalance * (_redeemValue / requestedRedeemValue)));
            if (_pointsToRedeem < 0) _pointsToRedeem = 0;
            if (_pointsToRedeem > _memberPointsBalance) _pointsToRedeem = _memberPointsBalance;
            if (_pointsToRedeem <= 0)
                return;

            ApplyRedeemCallback?.Invoke(_pointsToRedeem, _redeemValue);
            _redeemApplied = true;
            btnRedeem.IsEnabled = false;
            if (btnRedeemFooter != null) btnRedeemFooter.IsEnabled = false;

            // Return selected data to the tender dialog; API deduction is executed on Tender DONE.
            SelectedMemberId = _memberId;
            SelectedPointsToRedeem = _pointsToRedeem;
            SelectedRedeemValue = _redeemValue;
            SelectedRewardId = RewardId;
            var tenant = LoyaltyTillApiClient.ResolveTenant();
            SelectedBusinessId = tenant.BusinessId > 0 ? tenant.BusinessId : (BusinessId > 0 ? BusinessId : 1);
            SelectedStoreId = tenant.HasStoreId ? tenant.StoreId : (StoreId > 0 ? StoreId : 1);
            SelectedLoyaltyNumber = _loyaltyNumber ?? "";

            txtRedeemSummary.Text = $"Redeem applied: {_pointsToRedeem} points -> {_currencySymbol} {GeneralFunctions.FormatDouble1(_redeemValue)}. Complete order to deduct points.";
            CloseKeyboards();
            DialogResult = true;
            Close();
        }

        private bool IsOrderCustomerPhoneMatched(string apiPhone)
        {
            string orderPhone = NormalizePhone(CurrentOrderCustomerLoyaltyPhone);
            string memberPhone = NormalizePhone(apiPhone);

            // If either side is missing, do not block existing flow.
            if (string.IsNullOrWhiteSpace(orderPhone) || string.IsNullOrWhiteSpace(memberPhone))
                return true;

            return string.Equals(orderPhone, memberPhone, StringComparison.Ordinal);
        }

        private string NormalizePhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            var sb = new StringBuilder();
            foreach (char c in value)
            {
                if (c >= '0' && c <= '9')
                    sb.Append(c);
            }

            string digits = sb.ToString();
            if (digits.Length == 11 && digits.StartsWith("1"))
                digits = digits.Substring(1);
            return digits;
        }

        private void BtnSwitchCustomer_Click(object sender, RoutedEventArgs e)
        {
            var picker = new frm_LoyaltyCustomerPickDlg();
            picker.Owner = this;
            if (picker.ShowDialog() != true)
                return;

            int custId = picker.SelectedCustomerID;
            if (custId <= 0)
                return;

            string loyaltyPhone;
            string customerName;
            if (!TryGetCustomerLoyaltyPhone(custId, out loyaltyPhone, out customerName))
            {
                DocMessage.MsgInformation("Could not load selected customer details.");
                return;
            }

            CurrentOrderCustomerId = custId;
            CurrentOrderCustomerLoyaltyPhone = loyaltyPhone;
            CurrentOrderCustomerName = customerName;
            SwitchCustomerCallback?.Invoke(custId);

            _isPhoneMatchedWithOrderCustomer = IsOrderCustomerPhoneMatched(_phone);
            bool canRedeem = _memberId > 0 && (_memberPointsBalance > 0) && (_memberValue > 0) && _isPhoneMatchedWithOrderCustomer;
            btnRedeem.IsEnabled = canRedeem;
            if (btnRedeemFooter != null) btnRedeemFooter.IsEnabled = canRedeem;

            if (_isPhoneMatchedWithOrderCustomer)
            {
                if (btnSwitchCustomer != null) btnSwitchCustomer.Visibility = Visibility.Collapsed;
                SetResultStatus(null);
                SetLookupStatus(null);
            }
            else
            {
                if (btnSwitchCustomer != null) btnSwitchCustomer.Visibility = Visibility.Visible;
                SetResultStatus("Still not matched. Please switch to the correct customer or search with another loyalty number.");
                SetLookupStatus("Still not matched. Please switch to the correct customer or search with another loyalty number.", isError: true);
            }
        }

        private bool TryGetCustomerLoyaltyPhone(int customerId, out string loyaltyPhone, out string customerName)
        {
            loyaltyPhone = "";
            customerName = "";
            try
            {
                var objPOS = new PosDataObject.POS();
                objPOS.Connection = new SqlConnection(SystemVariables.ConnectionString);
                DataTable dt = objPOS.FetchCustomerRecord(customerId);
                if (dt == null || dt.Rows.Count == 0)
                    return false;

                DataRow row = dt.Rows[0];
                if (row.Table.Columns.Contains("LoyaltyPhoneNumber") && row["LoyaltyPhoneNumber"] != null)
                    loyaltyPhone = row["LoyaltyPhoneNumber"].ToString().Trim();
                if (string.IsNullOrWhiteSpace(loyaltyPhone) && row.Table.Columns.Contains("ParamValue1") && row["ParamValue1"] != null)
                    loyaltyPhone = row["ParamValue1"].ToString().Trim();

                string firstName = row["FirstName"] != null ? row["FirstName"].ToString().Trim() : "";
                string lastName = row["LastName"] != null ? row["LastName"].ToString().Trim() : "";
                customerName = (firstName + " " + lastName).Trim();
                if (string.IsNullOrWhiteSpace(customerName))
                    customerName = row["CustomerID"] != null ? row["CustomerID"].ToString().Trim() : "";

                dt.Dispose();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void CloseKeyboards()
        {
            // Intentionally left empty for this dialog.
            // Loyalty input is handled by the embedded on-screen keypad.
        }

        private void SetLookupStatus(string message, bool isError = false)
        {
            // Keep UI clean on touch POS: show status panel only for actual errors.
            if (!isError)
            {
                if (pnlLookupStatus != null)
                    pnlLookupStatus.Visibility = Visibility.Collapsed;
                if (txtLookupStatus != null)
                    txtLookupStatus.Text = "";
                return;
            }

            if (pnlLookupStatus != null)
                pnlLookupStatus.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;

            if (txtLookupStatus != null)
                txtLookupStatus.Text = message ?? "";

            // Keep a consistent EPOS look: Orange header for errors, Green for progress/info.
            if (brdLookupStatusHeader != null)
                brdLookupStatusHeader.Style = (Style)FindResource(isError ? "OrangeBorder" : "GreenBorder");
            if (txtLookupStatusHeader != null)
                txtLookupStatusHeader.Style = (Style)FindResource(isError ? "OrangeBorderInfo" : "GreenBorderInfo");
            if (txtLookupStatusHeader != null)
                txtLookupStatusHeader.Text = isError ? "Attention" : "Status";
        }

        private void SetLoadingUI(bool isLoading, string message = null)
        {
            if (gridLoadingOverlay != null)
                gridLoadingOverlay.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
            if (txtLoadingMessage != null && !string.IsNullOrWhiteSpace(message))
                txtLoadingMessage.Text = message;
        }

        private void SetResultStatus(string message)
        {
            if (brdResultStatus != null)
                brdResultStatus.Visibility = string.IsNullOrWhiteSpace(message) ? Visibility.Collapsed : Visibility.Visible;
            if (txtRedeemSummary != null)
                txtRedeemSummary.Text = message ?? "";
        }
    }
}

