using OfflineRetailV2.Data;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_POSConsignorPayDlg : Window
    {
        private int intConsignorID;
        private string strConsignorName = "";
        private double dblBalance;
        private double dblPayment;
        /// <summary>When true (admin Record Payout), posts ledger immediately. When false (POS), only returns Payment for the cart.</summary>
        private bool boolPostToLedgerOnOk = true;
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;

        public frm_POSConsignorPayDlg()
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

        public double Payment
        {
            get { return dblPayment; }
            set { dblPayment = value; }
        }

        public double Balance
        {
            get { return dblBalance; }
        }

        public bool PostToLedgerOnOk
        {
            get { return boolPostToLedgerOnOk; }
            set { boolPostToLedgerOnOk = value; }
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
            Title.Text = "Consignor Payout";
            txtConsignorName.Text = strConsignorName;
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            dblBalance = obj.GetOpenBalance(intConsignorID);
            if (dblBalance < 0) dblBalance = 0;
            numBalance.Text = dblBalance.ToString("f" + Settings.DecimalPlace);
            numPayment.Text = dblBalance.ToString("f" + Settings.DecimalPlace);
            numPayment.Focus();
            numPayment.SelectAll();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            CloseKeyboards();
            Close();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            double pay = GeneralFunctions.fnDouble(numPayment.Text);
            if (pay <= 0)
            {
                DocMessage.MsgInformation("Enter a payment amount greater than zero.");
                GeneralFunctions.SetFocus(numPayment);
                return;
            }
            if (pay > dblBalance + 0.0001)
            {
                DocMessage.MsgInformation("Payment cannot exceed the balance owed (" + dblBalance.ToString("f" + Settings.DecimalPlace) + ").");
                GeneralFunctions.SetFocus(numPayment);
                return;
            }
            // Re-check live balance
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            double liveBal = obj.GetOpenBalance(intConsignorID);
            if (pay > liveBal + 0.0001)
            {
                DocMessage.MsgInformation("Balance changed. Available balance is " + liveBal.ToString("f" + Settings.DecimalPlace) + ".");
                dblBalance = liveBal < 0 ? 0 : liveBal;
                numBalance.Text = dblBalance.ToString("f" + Settings.DecimalPlace);
                GeneralFunctions.SetFocus(numPayment);
                return;
            }
            if (boolPostToLedgerOnOk)
            {
                // Admin Record Payout: post immediately (no till)
                string err = obj.InsertLedgerEntry(intConsignorID, "P", pay, 0, 0, 0, null, "Payout", SystemVariables.CurrentUserID);
                if (!string.IsNullOrEmpty(err))
                {
                    DocMessage.MsgInformation("Unable to record the payout: " + err);
                    return;
                }
            }
            dblPayment = pay;
            DialogResult = true;
            CloseKeyboards();
            Close();
        }
    }
}
