using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DevExpress.Xpf.Editors;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls
{
    /// <summary>Assign a retail space (shelf, cabinet, rack ...) to a consignor with rent terms. Can quick-create a space.</summary>
    public partial class frm_ConsignorRentalDlg : Window
    {
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;
        FullKeyboard fkybrd;
        bool IsAboutFullKybrdOpen = false;

        private int intConsignorID;
        private string strConsignorName = "";
        private int intRentalID;
        private int intNewRentalID;
        private bool boolNewSpace;
        private double dblPrefillRent;
        private DataTable dtSpaces;
        private DateTime? dtExistingNextDue;
        private string strExistingStatus = "A";
        private int intExistingSpaceID;

        public frm_ConsignorRentalDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCommand);
        }

        private void OnCloseCommand(object obj)
        {
            DialogResult = false;
            CloseKeyboards();
            Close();
        }

        public int ConsignorID
        {
            get { return intConsignorID; }
            set { intConsignorID = value; }
        }

        public string ConsignorName
        {
            get { return strConsignorName; }
            set { strConsignorName = value; }
        }

        public int NewRentalID
        {
            get { return intNewRentalID; }
        }

        /// <summary>When &gt; 0, dialog edits an existing rental instead of creating one.</summary>
        public int RentalID
        {
            get { return intRentalID; }
            set { intRentalID = value; }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            nkybrd = new NumKeyboard();
            fkybrd = new FullKeyboard();
            Title.Text = intRentalID > 0 ? "Edit Space Assignment" : "Assign Space";
            txtConsignorName.Text = strConsignorName;
            string cur = string.IsNullOrEmpty(SystemVariables.CurrencySymbol) ? Settings.CurrencySymbol : SystemVariables.CurrencySymbol;
            if (string.IsNullOrEmpty(cur)) cur = "$";
            TextBlock lbCur = FindName("lbRentCurrency") as TextBlock;
            if (lbCur != null) lbCur.Text = cur;
            numRent.Mask = "f" + Settings.DecimalPlace;
            numRent.Text = (0d).ToString("f" + Settings.DecimalPlace);

            DataTable dtPeriod = new DataTable();
            dtPeriod.Columns.Add("Code", typeof(string));
            dtPeriod.Columns.Add("Desc", typeof(string));
            dtPeriod.Rows.Add("M", "Monthly");
            dtPeriod.Rows.Add("W", "Weekly");
            dtPeriod.Rows.Add("D", "Daily");
            dtPeriod.Rows.Add("Q", "Quarterly");
            dtPeriod.Rows.Add("Y", "Yearly");
            cmbPeriod.ItemsSource = dtPeriod;
            cmbPeriod.DisplayMember = "Desc";
            cmbPeriod.ValueMember = "Code";
            cmbPeriod.EditValue = "M";

            cmbSpaceType.ItemsSource = new string[] { "Shelf", "Cabinet", "Rack", "Display", "Other" };
            cmbSpaceType.EditValue = "Cabinet";

            dtStart.EditValue = DateTime.Today.Date;

            if (intRentalID > 0)
            {
                LoadSpacesForEdit();
                if (!LoadRentalForEdit())
                {
                    DialogResult = false;
                    Close();
                    return;
                }
                SetNewSpaceMode(false);
                btnNewSpace.IsEnabled = false;
                btnNewSpace.Visibility = Visibility.Collapsed;
            }
            else
            {
                LoadSpaces();
                if (dtSpaces == null || dtSpaces.Rows.Count == 0)
                {
                    SetNewSpaceMode(true);
                    btnNewSpace.IsEnabled = false;
                }
                else
                {
                    SetNewSpaceMode(false);
                    cmbSpace.EditValue = dtSpaces.Rows[0]["ID"].ToString();
                }
            }
        }

        private void LoadSpacesForEdit()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            // Available spaces + current assigned space (excluded from availableOnly list)
            dtSpaces = obj.FetchRetailSpaces(true, true);
            cmbSpace.ItemsSource = dtSpaces;
            cmbSpace.DisplayMember = "SpaceDisplay";
            cmbSpace.ValueMember = "ID";
        }

        private bool LoadRentalForEdit()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            DataTable dt = obj.FetchRentalsForConsignor(intConsignorID);
            DataRow[] rows = dt.Select("ID = " + intRentalID.ToString());
            if (rows.Length == 0)
            {
                DocMessage.MsgInformation("The selected space assignment was not found.");
                return false;
            }
            DataRow row = rows[0];
            if (row["Status"].ToString() == "E")
            {
                DocMessage.MsgInformation("Ended rentals cannot be edited.");
                return false;
            }

            intExistingSpaceID = GeneralFunctions.fnInt32(row["RetailSpaceID"].ToString());
            strExistingStatus = row["Status"].ToString();
            if (row["NextDueDate"] != DBNull.Value && row["NextDueDate"] != null)
                dtExistingNextDue = GeneralFunctions.fnDate(row["NextDueDate"].ToString()).Date;
            else
                dtExistingNextDue = null;

            // Current space is excluded from availableOnly list — add it, then select with native ID type
            EnsureSpaceInList(intExistingSpaceID, row["SpaceDisplay"].ToString(),
                GeneralFunctions.fnDouble(row["RentAmount"].ToString()));
            SelectSpaceInCombo(intExistingSpaceID);

            numRent.Text = GeneralFunctions.fnDouble(row["RentAmount"].ToString()).ToString("f" + Settings.DecimalPlace);
            dblPrefillRent = GeneralFunctions.fnDouble(row["RentAmount"].ToString());
            cmbPeriod.EditValue = row["BillingPeriod"].ToString();
            dtStart.EditValue = GeneralFunctions.fnDate(row["StartDate"].ToString()).Date;
            txtNotes.Text = row["Notes"].ToString();
            return true;
        }

        private void EnsureSpaceInList(int spaceId, string spaceDisplay, double rentHint)
        {
            if (dtSpaces == null)
            {
                dtSpaces = new DataTable();
                dtSpaces.Columns.Add("ID", typeof(int));
                dtSpaces.Columns.Add("SpaceCode", typeof(string));
                dtSpaces.Columns.Add("SpaceName", typeof(string));
                dtSpaces.Columns.Add("SpaceType", typeof(string));
                dtSpaces.Columns.Add("LocationNotes", typeof(string));
                dtSpaces.Columns.Add("DefaultMonthlyRent", typeof(double));
                dtSpaces.Columns.Add("IsActive", typeof(string));
                dtSpaces.Columns.Add("SpaceDisplay", typeof(string));
            }
            foreach (DataRow r in dtSpaces.Rows)
            {
                if (GeneralFunctions.fnInt32(r["ID"].ToString()) == spaceId) return;
            }
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            DataTable all = obj.FetchRetailSpaces(true, false);
            DataRow[] match = all.Select("ID = " + spaceId.ToString());
            if (match.Length > 0)
            {
                dtSpaces.ImportRow(match[0]);
            }
            else
            {
                DataRow nr = dtSpaces.NewRow();
                nr["ID"] = spaceId;
                nr["SpaceDisplay"] = spaceDisplay;
                if (dtSpaces.Columns.Contains("DefaultMonthlyRent")) nr["DefaultMonthlyRent"] = rentHint;
                if (dtSpaces.Columns.Contains("SpaceCode")) nr["SpaceCode"] = "";
                if (dtSpaces.Columns.Contains("SpaceName")) nr["SpaceName"] = spaceDisplay;
                if (dtSpaces.Columns.Contains("SpaceType")) nr["SpaceType"] = "";
                if (dtSpaces.Columns.Contains("IsActive")) nr["IsActive"] = "Y";
                dtSpaces.Rows.InsertAt(nr, 0);
            }
        }

        /// <summary>Bind spaces combo and select by native ID type (string EditValue will not match int ID).</summary>
        private void SelectSpaceInCombo(int spaceId)
        {
            cmbSpace.ItemsSource = null;
            cmbSpace.ItemsSource = dtSpaces;
            cmbSpace.DisplayMember = "SpaceDisplay";
            cmbSpace.ValueMember = "ID";
            object idValue = null;
            if (dtSpaces != null)
            {
                foreach (DataRow r in dtSpaces.Rows)
                {
                    if (GeneralFunctions.fnInt32(r["ID"].ToString()) == spaceId)
                    {
                        idValue = r["ID"];
                        break;
                    }
                }
            }
            cmbSpace.EditValue = idValue;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            CloseKeyboards();
        }

        private void LoadSpaces()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            // only offer active spaces that are not already on an active rental
            dtSpaces = obj.FetchRetailSpaces(true, true);
            cmbSpace.ItemsSource = dtSpaces;
            cmbSpace.DisplayMember = "SpaceDisplay";
            cmbSpace.ValueMember = "ID";
        }

        private void SetNewSpaceMode(bool newSpace)
        {
            boolNewSpace = newSpace;
            pnlNewSpace.Visibility = newSpace ? Visibility.Visible : Visibility.Collapsed;
            cmbSpace.IsEnabled = !newSpace;
            lblSpace.Text = newSpace ? "Existing Space (disabled while creating)" : "Existing Space";
            btnNewSpace.Content = newSpace && dtSpaces != null && dtSpaces.Rows.Count > 0 ? "Pick Existing" : "New Space";
        }

        private void BtnNewSpace_Click(object sender, RoutedEventArgs e)
        {
            SetNewSpaceMode(!boolNewSpace);
            if (boolNewSpace) GeneralFunctions.SetFocus(txtSpaceCode);
        }

        private void SetPrefillRent(double value)
        {
            double current = GeneralFunctions.fnDouble(numRent.Text);
            if (Math.Abs(current) < 0.0000001 || Math.Abs(current - dblPrefillRent) < 0.0000001)
            {
                numRent.Text = value.ToString("f" + Settings.DecimalPlace);
                dblPrefillRent = value;
            }
        }

        private void CmbSpace_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            if (cmbSpace.EditValue == null || dtSpaces == null) return;
            DataRow[] rows = dtSpaces.Select("ID = " + cmbSpace.EditValue.ToString());
            if (rows.Length == 0) return;
            SetPrefillRent(GeneralFunctions.fnDouble(rows[0]["DefaultMonthlyRent"].ToString()));
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            CloseKeyboards();
            Close();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (intConsignorID <= 0) return;
            if (!ConsignmentHelper.IsActive)
            {
                DocMessage.MsgInformation("Consignment is not active.");
                return;
            }

            int spaceId = 0;
            if (boolNewSpace)
            {
                if (txtSpaceCode.Text.Trim() == "")
                {
                    DocMessage.MsgEnter("Space Code");
                    GeneralFunctions.SetFocus(txtSpaceCode);
                    return;
                }
                if (txtSpaceName.Text.Trim() == "")
                {
                    DocMessage.MsgEnter("Space Name");
                    GeneralFunctions.SetFocus(txtSpaceName);
                    return;
                }
            }
            else
            {
                spaceId = cmbSpace.EditValue == null ? 0 : GeneralFunctions.fnInt32(cmbSpace.EditValue.ToString());
                if (spaceId <= 0)
                {
                    DocMessage.MsgInformation("Select a space.");
                    return;
                }
            }

            double rent = GeneralFunctions.fnDouble(numRent.Text);
            if (rent <= 0)
            {
                DocMessage.MsgInformation("Enter a rent amount greater than zero.");
                GeneralFunctions.SetFocus(numRent);
                return;
            }
            if (dtStart.EditValue == null)
            {
                DocMessage.MsgInformation("Select a start date.");
                return;
            }

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;

            if (boolNewSpace)
            {
                string type = cmbSpaceType.EditValue == null ? "Cabinet" : cmbSpaceType.EditValue.ToString();
                // DefaultMonthlyRent stored from Rent terms amount (no separate New-space price field)
                string errSpace = obj.InsertUpdateRetailSpace(0, txtSpaceCode.Text.Trim(), txtSpaceName.Text.Trim(), type,
                    "", rent, true, out spaceId);
                if (!string.IsNullOrEmpty(errSpace))
                {
                    DocMessage.MsgInformation("Unable to create the space: " + errSpace);
                    return;
                }
            }

            string period = cmbPeriod.EditValue == null ? "M" : cmbPeriod.EditValue.ToString();
            DateTime start = GeneralFunctions.fnDate(dtStart.EditValue.ToString()).Date;
            int rentalId;
            DateTime? nextDue = intRentalID > 0 ? dtExistingNextDue : null;
            string status = intRentalID > 0 ? strExistingStatus : "A";
            string err = obj.SaveRental(intRentalID, intConsignorID, spaceId, rent, period, start, null, nextDue, status,
                txtNotes.Text.Trim(), out rentalId);
            if (!string.IsNullOrEmpty(err))
            {
                DocMessage.MsgInformation(intRentalID > 0
                    ? "Unable to update the space assignment: " + err
                    : "Unable to assign the space: " + err);
                return;
            }

            intNewRentalID = rentalId;
            DialogResult = true;
            CloseKeyboards();
            Close();
        }

        private void DtStart_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DateEdit editor = sender as DateEdit;
            if (editor != null)
            {
                editor.IsPopupOpen = true;
                editor.ShowPopup();
                e.Handled = true;
            }
        }

        private void CloseKeyboards()
        {
            if (fkybrd != null) fkybrd.Close();
            if (nkybrd != null) nkybrd.Close();
        }

        private void Num_LostFocus(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
        }

        private void Num_GotFocus(object sender, RoutedEventArgs e)
        {
            if (Settings.UseTouchKeyboardInAdmin == "N") return;
            CloseKeyboards();
            Dispatcher.BeginInvoke(new Action(() => (sender as TextEdit).SelectAll()));
            if (!IsAboutNumKybrdOpen)
            {
                nkybrd = new NumKeyboard();
                var location = (sender as TextEdit).PointToScreen(new Point(0, 0));
                nkybrd.Left = location.X + 385 <= SystemParameters.WorkArea.Width ? location.X : location.X - (location.X + 385 - SystemParameters.WorkArea.Width);
                if (location.Y + 35 + 270 > SystemParameters.WorkArea.Height)
                    nkybrd.Top = location.Y - 270;
                else
                    nkybrd.Top = location.Y + 35;
                nkybrd.Height = 270;
                nkybrd.Width = 385;
                nkybrd.IsWindow = true;
                nkybrd.CalledForm = this;
                nkybrd.Closing += NKybrd_Closing;
                nkybrd.Show();
                IsAboutNumKybrdOpen = true;
            }
        }

        private void NKybrd_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsAboutNumKybrdOpen) e.Cancel = true;
            else { IsAboutNumKybrdOpen = false; e.Cancel = false; }
        }

        private void Full_GotFocus(object sender, RoutedEventArgs e)
        {
            if (Settings.UseTouchKeyboardInAdmin == "N") return;
            CloseKeyboards();
            if (!IsAboutFullKybrdOpen)
            {
                fkybrd = new FullKeyboard();
                var location = (sender as TextEdit).PointToScreen(new Point(0, 0));
                fkybrd.Left = GeneralFunctions.fnInt32((SystemParameters.WorkArea.Width - 800) / 2);
                if (location.Y + 35 + 320 > SystemParameters.WorkArea.Height)
                    fkybrd.Top = location.Y - 35 - 320;
                else
                    fkybrd.Top = location.Y + 35;
                fkybrd.Height = 320;
                fkybrd.Width = 800;
                fkybrd.IsWindow = true;
                fkybrd.calledform = this;
                fkybrd.Closing += FKybrd_Closing;
                fkybrd.Show();
                IsAboutFullKybrdOpen = true;
            }
        }

        private void FKybrd_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsAboutFullKybrdOpen) e.Cancel = true;
            else { IsAboutFullKybrdOpen = false; e.Cancel = false; }
        }

        private void Full_LostFocus(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
        }
    }
}
