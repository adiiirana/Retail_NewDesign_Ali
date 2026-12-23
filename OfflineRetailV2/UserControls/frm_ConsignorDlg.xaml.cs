using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using DevExpress.Xpf.Editors;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls
{
    public partial class frm_ConsignorDlg : Window
    {
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;
        FullKeyboard fkybrd;
        bool IsAboutFullKybrdOpen = false;

        private frm_ConsignorBrwUC frmBrowse;
        private int intID;
        private int intNewID;
        private bool boolControlChanged;

        public frm_ConsignorDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCOmmand);
        }

        private void OnCloseCOmmand(object obj)
        {
            CloseKeyboards();
            Close();
        }

        public int ID
        {
            get { return intID; }
            set { intID = value; }
        }

        public int NewID
        {
            get { return intNewID; }
            set { intNewID = value; }
        }

        public frm_ConsignorBrwUC BrowseForm
        {
            get
            {
                if (frmBrowse == null)
                    frmBrowse = new frm_ConsignorBrwUC();
                return frmBrowse;
            }
            set { frmBrowse = value; }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            nkybrd = new NumKeyboard();
            fkybrd = new FullKeyboard();
            InitConsignorTypeCombo();
            ApplyCurrencyLabels();
            numCommissionPercent.Mask = "f2";
            if (intID == 0)
            {
                Title.Text = "Add Consignor";
                txtConsignorID.IsEnabled = true;
                chkActive.IsChecked = true;
                cmbConsignorType.EditValue = "C";
                ApplyConsignorTypeLabels("C");
                numCommissionPercent.Text = (0d).ToString("f2");
                numOpenBalance.Text = (0d).ToString("f" + Settings.DecimalPlace);
                numRentDue.Text = (0d).ToString("f" + Settings.DecimalPlace);
                tpSalesHistory.IsEnabled = false;
                tpPayments.IsEnabled = false;
                tpSpaces.IsEnabled = false;
                tpStock.IsEnabled = false;
            }
            else
            {
                Title.Text = "Edit Consignor";
                txtConsignorID.IsEnabled = false;
                ShowData();
                LoadOpenBalance();
                LoadRentDue();
                LoadHistoryTabs();
                tpSpaces.IsEnabled = ConsignmentHelper.IsActive;
            }
            boolControlChanged = false;
        }

        private void ApplyCurrencyLabels()
        {
            string cur = string.IsNullOrEmpty(SystemVariables.CurrencySymbol) ? Settings.CurrencySymbol : SystemVariables.CurrencySymbol;
            if (string.IsNullOrEmpty(cur)) cur = "$";
            TextBlock lbOpen = FindName("lbOpenBalanceCurrency") as TextBlock;
            if (lbOpen != null) lbOpen.Text = cur;
            TextBlock lbDue = FindName("lbRentDueCurrency") as TextBlock;
            if (lbDue != null) lbDue.Text = cur;
        }

        private void TcConsignor_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (intID <= 0) return;
            if (tcConsignor == null) return;
            if (tcConsignor.SelectedItem == tpSalesHistory || tcConsignor.SelectedItem == tpPayments || tcConsignor.SelectedItem == tpSpaces
                || tcConsignor.SelectedItem == tpStock)
                LoadHistoryTabs();
        }

        private void LoadOpenBalance()
        {
            if (intID <= 0)
            {
                numOpenBalance.Text = (0d).ToString("f" + Settings.DecimalPlace);
                return;
            }
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            // S - P - R: negative means the consignor owes the shop (unpaid space rent)
            double bal = obj.GetOpenBalance(intID);
            numOpenBalance.Text = bal.ToString("f" + Settings.DecimalPlace);
        }

        private void LoadRentDue()
        {
            if (intID <= 0)
            {
                numRentDue.Text = (0d).ToString("f" + Settings.DecimalPlace);
                return;
            }
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            double due = obj.GetRentDueAmount(intID);
            numRentDue.Text = due.ToString("f" + Settings.DecimalPlace);
        }

        private void LoadHistoryTabs()
        {
            if (intID <= 0) return;
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            grdSalesHistory.ItemsSource = obj.FetchSalesHistory(intID);
            grdPayments.ItemsSource = obj.FetchPaymentHistory(intID);
            grdRentals.ItemsSource = obj.FetchRentalsForConsignor(intID);
            grdStock.ItemsSource = obj.FetchConsignorStock(intID);
            LoadRentDue();
        }

        private bool CanEditRentals()
        {
            if (intID <= 0) return false;
            if (!ConsignmentHelper.IsActive)
            {
                DocMessage.MsgInformation("Consignment is not active.");
                return false;
            }
            if ((!SecurityPermission.AcssConsignorEdit) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return false;
            }
            return true;
        }

        private int SelectedRentalID()
        {
            DataRowView row = grdRentals.CurrentItem as DataRowView;
            if (row == null) return 0;
            return GeneralFunctions.fnInt32(row["ID"].ToString());
        }

        private void BtnAssignSpace_Click(object sender, RoutedEventArgs e)
        {
            if (!CanEditRentals()) return;
            OpenRentalDialog(0);
        }

        private void BtnEditSpace_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedRental();
        }

        private void ViewRentals_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditSelectedRental();
        }

        private void EditSelectedRental()
        {
            if (!CanEditRentals()) return;
            DataRowView row = grdRentals.CurrentItem as DataRowView;
            if (row == null)
            {
                DocMessage.MsgInformation("Select a space assignment to edit.");
                return;
            }
            if (row["Status"].ToString() == "E")
            {
                DocMessage.MsgInformation("Ended rentals cannot be edited.");
                return;
            }
            OpenRentalDialog(GeneralFunctions.fnInt32(row["ID"].ToString()));
        }

        private void OpenRentalDialog(int rentalId)
        {
            frm_ConsignorRentalDlg dlg = new frm_ConsignorRentalDlg();
            dlg.ConsignorID = intID;
            dlg.ConsignorName = txtCompany.Text.Trim();
            dlg.RentalID = rentalId;
            dlg.Owner = this;
            if (dlg.ShowDialog() == true)
            {
                LoadOpenBalance();
                LoadHistoryTabs();
            }
        }

        private void BtnRecordRent_Click(object sender, RoutedEventArgs e)
        {
            if (!CanEditRentals()) return;
            frm_ConsignorRentChargeDlg dlg = new frm_ConsignorRentChargeDlg();
            dlg.ConsignorID = intID;
            dlg.ConsignorName = txtCompany.Text.Trim();
            dlg.SelectedRentalID = SelectedRentalID();
            dlg.Owner = this;
            if (dlg.ShowDialog() == true)
            {
                LoadOpenBalance();
                LoadHistoryTabs();
            }
        }

        private void BtnPostDueRent_Click(object sender, RoutedEventArgs e)
        {
            if (!CanEditRentals()) return;
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            int count;
            double total;
            string err = obj.PostDueRentals(DateTime.Today.Date, intID, out count, out total);
            if (!string.IsNullOrEmpty(err))
            {
                DocMessage.MsgInformation("Unable to post due rent: " + err);
            }
            else if (count == 0)
            {
                DocMessage.MsgInformation("No rent is due for this consignor.");
            }
            else
            {
                DocMessage.MsgInformation("Posted " + count.ToString() + " rent charge(s) totalling " + total.ToString("f" + Settings.DecimalPlace) + ".");
            }
            LoadOpenBalance();
            LoadHistoryTabs();
        }

        private void BtnEndRental_Click(object sender, RoutedEventArgs e)
        {
            if (!CanEditRentals()) return;
            DataRowView row = grdRentals.CurrentItem as DataRowView;
            if (row == null)
            {
                DocMessage.MsgInformation("Select a rental to end.");
                return;
            }
            if (row["Status"].ToString() == "E")
            {
                DocMessage.MsgInformation("This rental has already ended.");
                return;
            }
            MessageBoxResult res = new MessageBoxWindow().Show(
                "End the rental for " + row["SpaceDisplay"].ToString() + "? Posted rent charges are kept.", Properties.Resources.Confirm,
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            string err = obj.EndRental(GeneralFunctions.fnInt32(row["ID"].ToString()), DateTime.Today.Date);
            if (!string.IsNullOrEmpty(err))
                DocMessage.MsgInformation("Unable to end the rental: " + err);
            LoadHistoryTabs();
        }

        private void BtnDeleteSpace_Click(object sender, RoutedEventArgs e)
        {
            if (!CanEditRentals()) return;
            DataRowView row = grdRentals.CurrentItem as DataRowView;
            if (row == null)
            {
                DocMessage.MsgInformation("Select a space assignment to delete.");
                return;
            }

            string spaceName = row["SpaceDisplay"] == null ? "this space" : row["SpaceDisplay"].ToString();
            string status = row["Status"] == null ? "" : row["Status"].ToString();
            string msg = status == "E"
                ? "Delete the ended space assignment for " + spaceName + "? Posted rent charges are kept."
                : "Delete the space assignment for " + spaceName + "? This removes the rental from the list. Posted rent charges are kept.";

            MessageBoxResult res = new MessageBoxWindow().Show(
                msg, Properties.Resources.Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            string err = obj.DeleteRental(GeneralFunctions.fnInt32(row["ID"].ToString()));
            if (!string.IsNullOrEmpty(err))
                DocMessage.MsgInformation("Unable to delete the space assignment: " + err);
            LoadOpenBalance();
            LoadHistoryTabs();
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            if (intID <= 0) return;
            if (!ConsignmentHelper.IsActive)
            {
                DocMessage.MsgInformation("Consignment is not active.");
                return;
            }
            OfflineRetailV2.UserControls.POSSection.frm_POSConsignorPayDlg dlg = new OfflineRetailV2.UserControls.POSSection.frm_POSConsignorPayDlg();
            dlg.ConsignorID = intID;
            dlg.ConsignorName = txtCompany.Text.Trim();
            dlg.Owner = this;
            bool? res = dlg.ShowDialog();
            if (res == true)
            {
                LoadOpenBalance();
                LoadHistoryTabs();
            }
        }

        private void InitConsignorTypeCombo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Code", typeof(string));
            dt.Columns.Add("Desc", typeof(string));
            dt.Rows.Add("C", "Company");
            dt.Rows.Add("P", "Person");
            cmbConsignorType.ItemsSource = dt;
            cmbConsignorType.DisplayMember = "Desc";
            cmbConsignorType.ValueMember = "Code";
        }

        private void CmbConsignorType_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            boolControlChanged = true;
            ApplyConsignorTypeLabels(GetSelectedConsignorType());
        }

        private string GetSelectedConsignorType()
        {
            if (cmbConsignorType.EditValue != null && cmbConsignorType.EditValue.ToString() == "P")
                return "P";
            return "C";
        }

        private void ApplyConsignorTypeLabels(string type)
        {
            if (type == "P")
            {
                lblName.Text = "Person Name *";
                lblContact.Text = "Contact";
            }
            else
            {
                lblName.Text = "Company Name *";
                lblContact.Text = "Contact Person";
            }
        }

        private bool IsValidAll()
        {
            if (txtConsignorID.Text.Trim() == "")
            {
                DocMessage.MsgEnter("Consignor ID");
                GeneralFunctions.SetFocus(txtConsignorID);
                return false;
            }
            if (txtCompany.Text.Trim() == "")
            {
                DocMessage.MsgEnter(lblName.Text.Replace("*", "").Trim());
                GeneralFunctions.SetFocus(txtCompany);
                return false;
            }
            if (txtEmail.Text.Trim() == "")
            {
                DocMessage.MsgEnter("Email");
                GeneralFunctions.SetFocus(txtEmail);
                return false;
            }
            if (!GeneralFunctions.isEmail(txtEmail.Text.Trim()))
            {
                DocMessage.MsgEnter("Valid Email");
                GeneralFunctions.SetFocus(txtEmail);
                return false;
            }
            if (intID == 0 && DuplicateCount() >= 1)
            {
                DocMessage.MsgInformation("Duplicate Consignor ID");
                GeneralFunctions.SetFocus(txtConsignorID);
                return false;
            }
            return true;
        }

        private int DuplicateCount()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            return obj.DuplicateCount(txtConsignorID.Text.Trim());
        }

        public void ShowData()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            DataTable dbtbl = obj.ShowRecord(intID);
            if (dbtbl == null) return;
            foreach (DataRow dr in dbtbl.Rows)
            {
                txtConsignorID.Text = dr["ConsignorID"].ToString();
                string ctypeType = "C";
                if (dr.Table.Columns.Contains("ConsignorType") && dr["ConsignorType"] != null && dr["ConsignorType"] != DBNull.Value
                    && dr["ConsignorType"].ToString() == "P")
                    ctypeType = "P";
                cmbConsignorType.EditValue = ctypeType;
                ApplyConsignorTypeLabels(ctypeType);
                txtCompany.Text = dr["Name"].ToString();
                txtContact.Text = dr["Contact"].ToString();
                txtAccountNo.Text = dr["AccountNo"].ToString();
                txtBadd1.Text = dr["Address1"].ToString();
                txtBadd2.Text = dr["Address2"].ToString();
                txtBcity.Text = dr["City"].ToString();
                txtBstate.Text = dr["State"].ToString();
                txtBcountry.Text = dr["Country"].ToString();
                cmbBzip.Text = dr["Zip"].ToString();
                txtPhone.Text = dr["Phone"].ToString();
                txtFax.Text = dr["Fax"].ToString();
                txtEmail.Text = dr["EMail"].ToString();
                txtNotes.Text = dr["Notes"].ToString();
                numCommissionPercent.Text = GeneralFunctions.fnDouble(dr["CommissionPercent"].ToString()).ToString("f2");
                chkActive.IsChecked = dr["IsActive"].ToString() != "N";
            }
        }

        private bool SaveData()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            obj.ConsignorID = txtConsignorID.Text.Trim();
            obj.AccountNo = txtAccountNo.Text.Trim();
            obj.Name = txtCompany.Text.Trim();
            obj.Contact = txtContact.Text.Trim();
            obj.Address1 = txtBadd1.Text.Trim();
            obj.Address2 = txtBadd2.Text.Trim();
            obj.City = txtBcity.Text.Trim();
            obj.State = txtBstate.Text.Trim();
            obj.Country = txtBcountry.Text.Trim();
            obj.Zip = cmbBzip.Text.Trim();
            obj.Fax = txtFax.Text.Trim();
            obj.Phone = txtPhone.Text.Trim();
            obj.EMail = txtEmail.Text.Trim();
            obj.Notes = txtNotes.Text.Trim();
            obj.CommissionPercent = GeneralFunctions.fnDouble(numCommissionPercent.Text);
            obj.IsActive = (chkActive.IsChecked == true) ? "Y" : "N";
            obj.ConsignorType = GetSelectedConsignorType();
            obj.ID = intID;

            string strError = intID == 0 ? obj.InsertData() : obj.UpdateData();
            if (strError == "")
            {
                if (intID == 0) NewID = obj.ID;
                return true;
            }
            DocMessage.ShowException(intID == 0 ? "Adding Consignor" : "Updating Consignor", strError);
            return false;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValidAll()) return;
            if (SaveData())
            {
                boolControlChanged = false;
                BrowseForm.FetchData();
                CloseKeyboards();
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            boolControlChanged = false;
            CloseKeyboards();
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!boolControlChanged) return;
            MessageBoxResult DlgResult = new MessageBoxWindow().Show(
                Properties.Resources.strSaveChanges, Properties.Resources.Confirm,
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (DlgResult == MessageBoxResult.Yes)
            {
                if (IsValidAll())
                {
                    if (SaveData())
                    {
                        boolControlChanged = false;
                        BrowseForm.FetchData();
                    }
                    else
                        e.Cancel = true;
                }
                else
                    e.Cancel = true;
            }
            if (DlgResult == MessageBoxResult.Cancel)
                e.Cancel = true;
        }

        private void Txt_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            boolControlChanged = true;
        }

        private void ChkActive_Changed(object sender, RoutedEventArgs e)
        {
            boolControlChanged = true;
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
