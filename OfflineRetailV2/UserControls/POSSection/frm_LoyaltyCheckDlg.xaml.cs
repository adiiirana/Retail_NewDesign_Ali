using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml;
using OfflineRetailV2.Data;
namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_LoyaltyCheckDlg : Window
    {
        private bool _updatingLookupMode;
        private bool _loadingPhoneCountry;
        private bool _usePhoneLookupForSelectedCustomer;
        private string _selectedCustomerAutoFilledValue = "";
        private JObject _cloudMember;
        private int _matchedLocalCustomerId;
        private string _matchedLocalCustomerDisplay = "";
        /// <summary>Set when the cashier chooses Select Customer for the cart.</summary>
        public int SelectedCustomerID { get; private set; }
        /// <summary>True when DialogResult is true because a customer should be applied to the cart.</summary>
        public bool SelectCustomerRequested { get; private set; }

        private bool IsPhoneLookupMode => rbPhoneNumber != null && rbPhoneNumber.IsChecked == true;

        private LoyaltyPhoneLookupHelper.LoyaltyPhoneCountry GetSelectedPhoneCountry()
        {
            if (cmbPhoneCountryCode?.SelectedItem is LoyaltyPhoneLookupHelper.LoyaltyPhoneCountry selected)
                return selected;
            string key = (cmbPhoneCountryCode?.SelectedValue ?? "").ToString();
            return LoyaltyPhoneLookupHelper.FindByComboKey(key);
        }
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
            return tenant.IsValid ? tenant.BusinessId : 0;
        }
        /// <summary>Retail till must identify platform as retail (body + X-Platform header).</summary>
        private string GetLoyaltyPlatform()
        {
            return LoyaltyTillApiClient.GetPlatform();
        }
        public frm_LoyaltyCheckDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCOmmand);
        }
        private void OnCloseCOmmand(object obj)
        {
            CloseKeyboards();
            Close();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtHeaderTitle.Text = "Loyalty";
            _usePhoneLookupForSelectedCustomer = false;
            _selectedCustomerAutoFilledValue = "";
            SelectedCustomerID = 0;
            SelectCustomerRequested = false;
            InitializePhoneCountryCombo();
            ResetLocalMatchState();
            ClearMemberUI();
            if (txtSelectedCustomer != null) txtSelectedCustomer.Text = "";
            if (brdSelectedCustomer != null) brdSelectedCustomer.Visibility = Visibility.Collapsed;
            SetMemberFoundUI(false);
            SetResponseUI(false);
            SetLoadingUI(false);
            if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Collapsed;
            if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Collapsed;
            ResetToLoyaltyIdMode(clearInput: true);
            GeneralFunctions.SetFocus(txtLoyaltyNumber);
        }

        private void InitializePhoneCountryCombo()
        {
            if (cmbPhoneCountryCode == null) return;
            _loadingPhoneCountry = true;
            try
            {
                var countries = LoyaltyPhoneLookupHelper.GetCountries();
                cmbPhoneCountryCode.ItemsSource = countries;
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
            // Keep typed local digits; digit cap is enforced on next keypad press.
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
                txtLoyaltyNumber.InfoText = "Scan QR or enter loyalty ID";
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
        private void ResetLocalMatchState()
        {
            _cloudMember = null;
            _matchedLocalCustomerId = 0;
            _matchedLocalCustomerDisplay = "";
            ClearLocalActionUI();
        }
        private void ClearLocalActionUI()
        {
            if (brdLocalAction != null) brdLocalAction.Visibility = Visibility.Collapsed;
            if (txtLocalActionMessage != null) txtLocalActionMessage.Text = "";
            if (txtLocalCustomerSummary != null)
            {
                txtLocalCustomerSummary.Text = "";
                txtLocalCustomerSummary.Visibility = Visibility.Collapsed;
            }
            if (btnAddLoyaltyCustomer != null) btnAddLoyaltyCustomer.Visibility = Visibility.Collapsed;
            if (btnSelectForCart != null) btnSelectForCart.Visibility = Visibility.Collapsed;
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
            // Loyalty ID: digits only
            return LoyaltyPhoneLookupHelper.DigitsOnly(raw);
        }

        private async void BtnSelectCustomer_Click(object sender, RoutedEventArgs e)
        {
            string lookupValue = GetLookupInputForMode();
            if (string.IsNullOrWhiteSpace(lookupValue))
            {
                DocMessage.MsgEnter(IsPhoneLookupMode ? "Phone Number" : "Loyalty ID");
                GeneralFunctions.SetFocus(txtLoyaltyNumber);
                return;
            }

            // Fast path: typed Loyalty ID / phone already matches a local customer.
            DataRow match = FindLocalCustomerRow(lookupValue, lookupValue);
            if (match != null)
            {
                int custId = GeneralFunctions.fnInt32(match["ID"].ToString());
                if (custId > 0)
                    CloseWithSelectedCustomer(custId);
                return;
            }

            // Cloud lookup before "does not exist" — API phone/loyalty often matches local
            // even when the typed Loyalty ID alone does not.
            btnSelectCustomer.IsEnabled = false;
            try
            {
                bool memberFound = await LookupMemberAsync();
                if (memberFound && _cloudMember != null)
                {
                    // Let member details UI paint before add dialog (if needed).
                    await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Loaded);
                    await Task.Delay(150);

                    if (_matchedLocalCustomerId > 0)
                        return;

                    TryAddCustomerFromCloudMember();
                    return;
                }

                MessageBoxResult answer = DocMessage.MsgOkCancel(
                    "This customer does not exist in the system. Please add them.");
                if (answer != MessageBoxResult.OK)
                    return;
            }
            finally
            {
                btnSelectCustomer.IsEnabled = true;
            }
        }

        private void CloseWithSelectedCustomer(int customerId)
        {
            if (customerId <= 0) return;
            SelectedCustomerID = customerId;
            SelectCustomerRequested = true;
            CloseKeyboards();
            DialogResult = true;
            Close();
        }

        private int OpenAddCustomerDialog(string firstName, string lastName, string phone, string email, string loyaltyPhonePrefill)
        {
            if ((!SecurityPermission.AcssCustomerAdd) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return 0;
            }

            int newId = 0;
            frm_CustomerDlg dlg = new frm_CustomerDlg();
            try
            {
                dlg.ID = 0;
                dlg.Duplicate = false;
                dlg.bPOS = true;
                dlg.AddFromPOS = true;
                dlg.OtherStoreRecord = false;
                dlg.Owner = this;
                dlg.PrefillFirstName = firstName ?? "";
                dlg.PrefillLastName = lastName ?? "";
                dlg.PrefillEmail = email ?? "";
                dlg.PrefillMobilePhone = phone ?? "";
                dlg.PrefillLoyaltyPhoneNumber = loyaltyPhonePrefill ?? "";
                dlg.ShowDialog();
                newId = dlg.NewID > 0 ? dlg.NewID : dlg.ID;
            }
            finally
            {
                try { dlg.Close(); } catch { }
            }
            return newId;
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
            DialogResult = false;
            Close();
        }
        private async void BtnCheckPoints_Click(object sender, RoutedEventArgs e)
        {
            await LookupMemberAsync();
        }
        private void TxtLoyaltyNumber_KeyDown(object sender, KeyEventArgs e)
        {
            // Barcode scanners typically send Enter after the number. Keep the scanned
            // value on this screen so the cashier can choose Check Balance or Select Customer.
            if (e.Key == Key.Enter)
                e.Handled = true;
        }
        /// <summary>Runs Check Balance lookup by selected mode (Loyalty ID or Phone). Returns true when a cloud member was found and shown.</summary>
        private async Task<bool> LookupMemberAsync()
        {
            bool phoneMode = IsPhoneLookupMode;
            string lookupValue = GetLookupInputForMode();
            if (string.IsNullOrWhiteSpace(lookupValue))
            {
                DocMessage.MsgEnter(phoneMode ? "Phone Number" : "Loyalty ID");
                GeneralFunctions.SetFocus(txtLoyaltyNumber);
                return false;
            }
            // Loyalty ID: keep digits-only in the box. Phone mode keeps local digits as typed.
            if (!phoneMode && txtLoyaltyNumber != null)
                txtLoyaltyNumber.Text = lookupValue;

            btnCheckPoints.IsEnabled = false;
            ResetLocalMatchState();
            ClearMemberUI();
            SetMemberFoundUI(false);
            txtResponse.Text = "Checking...";
            SetResponseUI(false);
            if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Collapsed;
            if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Collapsed;
            SetLoadingUI(true);
            bool memberFound = false;
            try
            {
                int businessId = GetBusinessIdFromCloudApiInfo();
                string platform = GetLoyaltyPlatform();
                if (businessId <= 0)
                {
                    txtResponse.Text = LoyaltyTillApiClient.MissingTenantMessage();
                    SetResponseUI(true);
                    if (txtResponseHeader != null) txtResponseHeader.Text = "Configuration";
                    return false;
                }
                var apiResponse = phoneMode
                    ? await LoyaltyTillApiClient.LookupMemberAsync(phone: lookupValue)
                    : await LoyaltyTillApiClient.LookupMemberAsync(loyaltyNumber: lookupValue);
                string raw = apiResponse.Raw ?? "";
                if (!apiResponse.Success)
                {
                    SetMemberFoundUI(false);
                    SetResponseUI(true);
                    string apiMessage = apiResponse.Message;
                    if (string.IsNullOrWhiteSpace(apiMessage) && !string.IsNullOrWhiteSpace(raw))
                        apiMessage = raw.Trim();
                    if (string.IsNullOrWhiteSpace(apiMessage))
                        apiMessage = "Loyalty lookup failed.";
                    int statusCode = apiResponse.StatusCode;
                    string header;
                    string friendlyMessage;
                    if (statusCode == 401)
                    {
                        header = "Unauthorized";
                        friendlyMessage = apiMessage.IndexOf("401", StringComparison.Ordinal) >= 0
                            ? apiMessage
                            : apiMessage + " (HTTP 401 — check LoyaltyApiKey / EPOS_API_KEY.)";
                    }
                    else
                    {
                        header = "Lookup failed";
                        friendlyMessage = apiMessage.TrimEnd('.') +
                            " (HTTP " + statusCode +
                            ", external_user_id=" + businessId +
                            ", platform=" + platform + ").";
                    }
                    if (txtResponseHeader != null) txtResponseHeader.Text = header;
                    txtResponse.Text = friendlyMessage;
                    if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                    if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
                    return false;
                }
                try
                {
                    var token = apiResponse.Body ?? JToken.Parse(raw);
                    if (token is JObject obj)
                    {
                        if (obj["multiple_matches"]?.ToObject<bool>() == true)
                        {
                            SetMemberFoundUI(false);
                            SetResponseUI(true);
                            if (txtResponseHeader != null) txtResponseHeader.Text = "Multiple matches";
                            txtResponse.Text = "Multiple members matched. Please enter a more specific " + (phoneMode ? "phone number." : "loyalty ID.");
                            if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                            if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
                            return false;
                        }
                        bool hasMember =
                            !string.IsNullOrWhiteSpace(obj["loyalty_number"]?.ToString()) ||
                            (obj["member_id"] != null && obj["member_id"].Type != JTokenType.Null);
                        if (hasMember)
                        {
                            SetMemberFoundUI(true);
                            SetResponseUI(false);
                            PopulateMemberUI(obj);
                            EvaluateLocalCustomerMatch(obj);
                            txtResponse.Text = "";
                            if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Collapsed;
                            if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Collapsed;
                            memberFound = true;
                        }
                        else
                        {
                            SetMemberFoundUI(false);
                            string msg = obj["message"]?.ToString() ?? raw;
                            txtResponse.Text = msg;
                            if (txtResponseHeader != null) txtResponseHeader.Text = "Member not found";
                            SetResponseUI(true);
                            if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                            if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
                        }
                    }
                    else
                    {
                        SetMemberFoundUI(false);
                        SetResponseUI(true);
                        txtResponse.Text = raw;
                        if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                        if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
                    }
                }
                catch
                {
                    SetMemberFoundUI(false);
                    SetResponseUI(true);
                    txtResponse.Text = raw;
                    if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                    if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtResponse.Text = ex.Message;
                SetMemberFoundUI(false);
                SetResponseUI(true);
                if (txtResponseHeader != null) txtResponseHeader.Text = "Error";
                if (brdResponseHeader != null) brdResponseHeader.Visibility = Visibility.Visible;
                if (brdResponseBody != null) brdResponseBody.Visibility = Visibility.Visible;
            }
            finally
            {
                SetLoadingUI(false);
                btnCheckPoints.IsEnabled = true;
            }
            return memberFound;
        }
        private void EvaluateLocalCustomerMatch(JObject obj)
        {
            _cloudMember = obj;
            _matchedLocalCustomerId = 0;
            _matchedLocalCustomerDisplay = "";
            string phone = obj["phone"]?.ToString()?.Trim() ?? "";
            string loyaltyNo = obj["loyalty_number"]?.ToString()?.Trim() ?? "";
            DataRow match = FindLocalCustomerRow(phone, loyaltyNo);
            if (match != null)
            {
                _matchedLocalCustomerId = GeneralFunctions.fnInt32(match["ID"].ToString());
                string firstName = match["FirstName"] != null ? match["FirstName"].ToString() : "";
                string lastName = match["LastName"] != null ? match["LastName"].ToString() : "";
                string customerId = match["CustomerID"] != null ? match["CustomerID"].ToString() : "";
                string displayName = (firstName + " " + lastName).Trim();
                if (string.IsNullOrWhiteSpace(displayName)) displayName = customerId;
                _matchedLocalCustomerDisplay = displayName + (string.IsNullOrWhiteSpace(customerId) ? "" : " (" + customerId + ")");
                ShowExistingCustomerAction();
            }
            else
            {
                ShowAddCustomerAction();
            }
        }
        private DataRow FindLocalCustomerRow(string phone, string loyaltyNumber)
        {
            try
            {
                var objCustomer = new PosDataObject.Customer();
                objCustomer.Connection = SystemVariables.Conn;
                if (!string.IsNullOrWhiteSpace(phone))
                {
                    DataTable byPhone = objCustomer.FindCustomerByPhoneOrLoyaltyNumber(phone);
                    if (byPhone != null && byPhone.Rows.Count > 0)
                        return byPhone.Rows[0];
                }
                if (!string.IsNullOrWhiteSpace(loyaltyNumber))
                {
                    DataTable byLoyalty = objCustomer.FindCustomerByPhoneOrLoyaltyNumber(loyaltyNumber);
                    if (byLoyalty != null && byLoyalty.Rows.Count > 0)
                        return byLoyalty.Rows[0];
                }
            }
            catch { }
            return null;
        }
        private void ShowExistingCustomerAction()
        {
            if (brdLocalAction == null) return;
            brdLocalAction.Visibility = Visibility.Visible;
            if (txtLocalActionMessage != null)
                txtLocalActionMessage.Text = "This customer is already in the system. Do you want to select them for this sale?";
            if (txtLocalCustomerSummary != null)
            {
                txtLocalCustomerSummary.Text = "Matched local customer: " + _matchedLocalCustomerDisplay;
                txtLocalCustomerSummary.Visibility = Visibility.Visible;
            }
            if (btnAddLoyaltyCustomer != null) btnAddLoyaltyCustomer.Visibility = Visibility.Collapsed;
            SetSelectForCartButtonVisible(true);
        }
        private void ShowAddCustomerAction()
        {
            if (brdLocalAction == null) return;
            brdLocalAction.Visibility = Visibility.Visible;
            if (txtLocalActionMessage != null)
                txtLocalActionMessage.Text = "This member is not in your local system. Do you want to add them as a customer?";
            if (txtLocalCustomerSummary != null)
            {
                txtLocalCustomerSummary.Text = "";
                txtLocalCustomerSummary.Visibility = Visibility.Collapsed;
            }
            if (btnAddLoyaltyCustomer != null) btnAddLoyaltyCustomer.Visibility = Visibility.Visible;
            SetSelectForCartButtonVisible(false);
        }
        private void ShowSelectAfterAddAction()
        {
            if (brdLocalAction == null) return;
            brdLocalAction.Visibility = Visibility.Visible;
            if (txtLocalActionMessage != null)
                txtLocalActionMessage.Text = "Customer added successfully. Select them for this sale?";
            if (txtLocalCustomerSummary != null)
            {
                txtLocalCustomerSummary.Text = string.IsNullOrWhiteSpace(_matchedLocalCustomerDisplay)
                    ? ""
                    : "Added customer: " + _matchedLocalCustomerDisplay;
                txtLocalCustomerSummary.Visibility = string.IsNullOrWhiteSpace(_matchedLocalCustomerDisplay)
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
            if (btnAddLoyaltyCustomer != null) btnAddLoyaltyCustomer.Visibility = Visibility.Collapsed;
            SetSelectForCartButtonVisible(true);
        }
        private void SetSelectForCartButtonVisible(bool visible)
        {
            if (btnSelectForCart == null) return;
            btnSelectForCart.Content = "Select Customer";
            btnSelectForCart.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        }
        private void BtnSelectForCart_Click(object sender, RoutedEventArgs e)
        {
            if (_matchedLocalCustomerId <= 0)
            {
                DocMessage.MsgInformation("No local customer is available to select.");
                return;
            }
            CloseWithSelectedCustomer(_matchedLocalCustomerId);
        }
        private void BtnAddLoyaltyCustomer_Click(object sender, RoutedEventArgs e)
        {
            TryAddCustomerFromCloudMember();
        }

        private void TryAddCustomerFromCloudMember()
        {
            if (_cloudMember == null)
            {
                DocMessage.MsgInformation("No loyalty member details are available to add.");
                return;
            }
            string firstName = _cloudMember["first_name"]?.ToString()?.Trim() ?? "";
            string lastName = _cloudMember["last_name"]?.ToString()?.Trim() ?? "";
            string phone = _cloudMember["phone"]?.ToString()?.Trim() ?? "";
            string email = _cloudMember["email"]?.ToString()?.Trim() ?? "";
            // Use phone for Loyalty Number (Mobile). Do not use short loyalty card IDs (mis-parses dial codes).
            string loyaltyPhonePrefill = phone;

            int newId = OpenAddCustomerDialog(firstName, lastName, phone, email, loyaltyPhonePrefill);
            if (newId <= 0)
                return;

            _matchedLocalCustomerId = newId;
            string displayName = (firstName + " " + lastName).Trim();
            if (string.IsNullOrWhiteSpace(displayName)) displayName = "Customer #" + newId;
            _matchedLocalCustomerDisplay = displayName;
            ShowSelectAfterAddAction();
        }

        private void ClearMemberUI()
        {
            if (txtMemberName != null) txtMemberName.Text = "-";
            if (txtLoyaltyNoOut != null) txtLoyaltyNoOut.Text = "-";
            if (txtTier != null) txtTier.Text = "-";
            if (txtStatus != null) txtStatus.Text = "-";
            if (txtPhone != null) txtPhone.Text = "-";
            if (txtEmail != null) txtEmail.Text = "-";
            if (txtPoints != null) txtPoints.Text = "-";
            if (txtCurrencyValue != null) txtCurrencyValue.Text = "-";
            if (txtResponse != null) txtResponse.Text = "";
        }
        private void SetMemberFoundUI(bool found)
        {
            if (brdMemberDetails == null) return;
            brdMemberDetails.Visibility = found ? Visibility.Visible : Visibility.Collapsed;
            if (pnlLookupPanel != null)
                pnlLookupPanel.Visibility = found ? Visibility.Collapsed : Visibility.Visible;
            if (!found)
                ClearLocalActionUI();
        }
        private void BtnBackToLookup_Click(object sender, RoutedEventArgs e)
        {
            ResetLocalMatchState();
            SetMemberFoundUI(false);
            SetResponseUI(false);
        }
        private void SetResponseUI(bool show)
        {
            if (pnlResponse == null) return;
            pnlResponse.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (brdResponseHeader != null) brdResponseHeader.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
            if (brdResponseBody != null) brdResponseBody.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        }
        private void SetLoadingUI(bool isLoading)
        {
            if (gridLoadingOverlay == null) return;
            gridLoadingOverlay.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        }
        private void CloseKeyboards()
        {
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
                _usePhoneLookupForSelectedCustomer = false;
                return;
            }
            if (tag == "Back")
            {
                if (!string.IsNullOrEmpty(current))
                    txtLoyaltyNumber.Text = current.Substring(0, current.Length - 1);
                _usePhoneLookupForSelectedCustomer = false;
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
            _usePhoneLookupForSelectedCustomer = false;
        }
        private void PopulateMemberUI(JObject obj)
        {
            string firstName = obj["first_name"] != null ? obj["first_name"].ToString() : "";
            string lastName = obj["last_name"] != null ? obj["last_name"].ToString() : "";
            string fullName = (firstName + " " + lastName).Trim();
            string loyaltyNo = obj["loyalty_number"]?.ToString() ?? "";
            string tier = obj["tier"]?.ToString() ?? "";
            string status = obj["status"]?.ToString() ?? "";
            string phone = obj["phone"]?.ToString() ?? "";
            string email = obj["email"]?.ToString() ?? "";
            string points = obj["points_balance"]?.ToString() ?? "";
            string currencyValue = obj["currency_value"]?.ToString() ?? "";
            string currencySymbol = obj["currency_symbol"]?.ToString() ?? "";
            if (txtMemberName != null) txtMemberName.Text = string.IsNullOrWhiteSpace(fullName) ? "-" : fullName;
            if (txtLoyaltyNoOut != null) txtLoyaltyNoOut.Text = string.IsNullOrWhiteSpace(loyaltyNo) ? "-" : loyaltyNo;
            if (txtTier != null) txtTier.Text = string.IsNullOrWhiteSpace(tier) ? "-" : tier;
            if (txtStatus != null) txtStatus.Text = string.IsNullOrWhiteSpace(status) ? "-" : ("Status: " + status);
            if (txtPhone != null) txtPhone.Text = string.IsNullOrWhiteSpace(phone) ? "-" : ("Phone: " + phone);
            if (txtEmail != null) txtEmail.Text = string.IsNullOrWhiteSpace(email) ? "-" : ("Email: " + email);
            if (txtPoints != null) txtPoints.Text = string.IsNullOrWhiteSpace(points) ? "-" : points;
            if (txtCurrencyValue != null)
            {
                if (string.IsNullOrWhiteSpace(currencyValue))
                    txtCurrencyValue.Text = "-";
                else
                    txtCurrencyValue.Text = string.IsNullOrWhiteSpace(currencySymbol)
                        ? currencyValue
                        : (currencySymbol + " " + GeneralFunctions.FormatDouble1(GeneralFunctions.fnDouble(currencyValue)));
            }
        }

    }
}
