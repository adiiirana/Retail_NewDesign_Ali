using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DevExpress.Xpf.Editors;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls
{
    /// <summary>Record a manual rent charge (ledger EntryType 'R') against one of the consignor's active rentals.</summary>
    public partial class frm_ConsignorRentChargeDlg : Window
    {
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;
        FullKeyboard fkybrd;
        bool IsAboutFullKybrdOpen = false;

        private int intConsignorID;
        private string strConsignorName = "";
        private int intSelectedRentalID;
        private DataTable dtRentals;

        public frm_ConsignorRentChargeDlg()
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

        /// <summary>Rental (ConsignorSpaceRental.ID) to preselect.</summary>
        public int SelectedRentalID
        {
            get { return intSelectedRentalID; }
            set { intSelectedRentalID = value; }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            nkybrd = new NumKeyboard();
            fkybrd = new FullKeyboard();
            Title.Text = "Record Rent Charge";
            txtConsignorName.Text = strConsignorName;
            dtDue.EditValue = DateTime.Today.Date;
            string cur = string.IsNullOrEmpty(SystemVariables.CurrencySymbol) ? Settings.CurrencySymbol : SystemVariables.CurrencySymbol;
            if (string.IsNullOrEmpty(cur)) cur = "$";
            TextBlock lbCur = FindName("lbRentCurrency") as TextBlock;
            if (lbCur != null) lbCur.Text = cur;
            numAmount.Mask = "f" + Settings.DecimalPlace;
            numAmount.Text = (0d).ToString("f" + Settings.DecimalPlace);

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            DataTable all = obj.FetchRentalsForConsignor(intConsignorID);
            dtRentals = all.Clone();
            foreach (DataRow dr in all.Select("Status = 'A'"))
                dtRentals.ImportRow(dr);

            cmbRental.ItemsSource = dtRentals;
            cmbRental.DisplayMember = "SpaceDisplay";
            cmbRental.ValueMember = "ID";

            if (dtRentals.Rows.Count > 0)
            {
                DataRow[] pick = intSelectedRentalID > 0 ? dtRentals.Select("ID = " + intSelectedRentalID.ToString()) : new DataRow[0];
                cmbRental.EditValue = (pick.Length > 0 ? pick[0] : dtRentals.Rows[0])["ID"].ToString();
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            CloseKeyboards();
        }

        private void CmbRental_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            if (cmbRental.EditValue == null || dtRentals == null) return;
            DataRow[] rows = dtRentals.Select("ID = " + cmbRental.EditValue.ToString());
            if (rows.Length == 0) return;
            numAmount.Text = GeneralFunctions.fnDouble(rows[0]["RentAmount"].ToString()).ToString("f" + Settings.DecimalPlace);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            CloseKeyboards();
            Close();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (!ConsignmentHelper.IsActive)
            {
                DocMessage.MsgInformation("Consignment is not active.");
                return;
            }
            int rentalId = cmbRental.EditValue == null ? 0 : GeneralFunctions.fnInt32(cmbRental.EditValue.ToString());
            if (rentalId <= 0)
            {
                DocMessage.MsgInformation("Select a space / rental. Assign a space first if none is listed.");
                return;
            }
            double amount = GeneralFunctions.fnDouble(numAmount.Text);
            if (amount <= 0)
            {
                DocMessage.MsgInformation("Enter a rent amount greater than zero.");
                GeneralFunctions.SetFocus(numAmount);
                return;
            }
            if (dtDue.EditValue == null)
            {
                DocMessage.MsgInformation("Select a due date.");
                return;
            }

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            string err = obj.PostRentalCharge(rentalId, amount, GeneralFunctions.fnDate(dtDue.EditValue.ToString()).Date, txtNotes.Text.Trim());
            if (!string.IsNullOrEmpty(err))
            {
                DocMessage.MsgInformation("Unable to record the rent charge: " + err);
                return;
            }
            DialogResult = true;
            CloseKeyboards();
            Close();
        }

        private void DtDue_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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
