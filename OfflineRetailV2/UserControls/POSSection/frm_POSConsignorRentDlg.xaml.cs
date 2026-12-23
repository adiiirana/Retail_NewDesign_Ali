using OfflineRetailV2.Data;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_POSConsignorRentDlg : Window
    {
        public enum RentPayMethod
        {
            PayNow = 0,
            DeductFromBalance = 1
        }

        private int intConsignorID;
        private string strConsignorName = "";
        private double dblBalance;
        private double dblRentDue;
        private double dblAmount;
        private RentPayMethod selectedMethod = RentPayMethod.PayNow;
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;

        public frm_POSConsignorRentDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnClose);
        }

        private void OnClose(object obj)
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

        public double Amount
        {
            get { return dblAmount; }
        }

        public double Balance
        {
            get { return dblBalance; }
        }

        public double RentDue
        {
            get { return dblRentDue; }
        }

        public RentPayMethod Method
        {
            get { return selectedMethod; }
        }

        private void CloseKeyboards()
        {
            if (nkybrd != null)
                nkybrd.Close();
        }

        private void Num_LostFocus(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
        }

        private void Num_GotFocus(object sender, RoutedEventArgs e)
        {
            if (Settings.UseTouchKeyboardInPOS == "N") return;
            CloseKeyboards();
            DevExpress.Xpf.Editors.TextEdit te = sender as DevExpress.Xpf.Editors.TextEdit;
            if (te == null) return;
            Dispatcher.BeginInvoke(new Action(() => { if (te != null) te.SelectAll(); }));
            if (!IsAboutNumKybrdOpen)
            {
                nkybrd = new NumKeyboard();
                var location = te.PointToScreen(new Point(0, 0));
                nkybrd.Left = location.X + 385 <= System.Windows.SystemParameters.WorkArea.Width ? location.X : location.X - (location.X + 385 - System.Windows.SystemParameters.WorkArea.Width);
                if (location.Y + 35 + 270 > System.Windows.SystemParameters.WorkArea.Height)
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
            if (!IsAboutNumKybrdOpen)
                e.Cancel = true;
            else
            {
                IsAboutNumKybrdOpen = false;
                e.Cancel = false;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            nkybrd = new NumKeyboard();
            Title.Text = "Receive Rent";
            txtConsignorName.Text = strConsignorName;

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            obj.LoginUserID = SystemVariables.CurrentUserID;
            dblBalance = obj.GetOpenBalance(intConsignorID);
            if (dblBalance < 0) dblBalance = 0;
            dblRentDue = obj.GetRentDueAmount(intConsignorID);

            string dp = "f" + Settings.DecimalPlace;
            numBalance.Text = dblBalance.ToString(dp);
            numRentDue.Text = dblRentDue.ToString(dp);
            double defaultAmt = dblRentDue > 0 ? dblRentDue : 0;
            numAmount.Text = defaultAmt.ToString(dp);
            numAmount.Focus();
            numAmount.SelectAll();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            CloseKeyboards();
            Close();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            double amt = GeneralFunctions.fnDouble(numAmount.Text);
            if (amt <= 0)
            {
                DocMessage.MsgInformation("Enter a rent amount greater than zero.");
                GeneralFunctions.SetFocus(numAmount);
                return;
            }

            if (dblRentDue <= 0)
            {
                DocMessage.MsgInformation("No rent is due for this consignor. Cannot charge rent.");
                GeneralFunctions.SetFocus(numAmount);
                return;
            }

            bool deduct = rbDeduct.IsChecked == true;
            selectedMethod = deduct ? RentPayMethod.DeductFromBalance : RentPayMethod.PayNow;

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            obj.LoginUserID = SystemVariables.CurrentUserID;

            if (deduct)
            {
                double liveBal = obj.GetOpenBalance(intConsignorID);
                if (liveBal < 0) liveBal = 0;
                if (amt > liveBal + 0.0001)
                {
                    DocMessage.MsgInformation("Deduct amount cannot exceed the open balance (" + liveBal.ToString("f" + Settings.DecimalPlace) + ").");
                    dblBalance = liveBal;
                    numBalance.Text = dblBalance.ToString("f" + Settings.DecimalPlace);
                    GeneralFunctions.SetFocus(numAmount);
                    return;
                }

                string err = obj.SettleRentFromBalance(intConsignorID, amt);
                if (!string.IsNullOrEmpty(err))
                {
                    DocMessage.MsgInformation("Unable to deduct rent: " + err);
                    return;
                }
            }

            dblAmount = amt;
            DialogResult = true;
            CloseKeyboards();
            Close();
        }
    }
}
