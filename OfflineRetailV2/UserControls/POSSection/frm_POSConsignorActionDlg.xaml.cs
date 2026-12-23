using OfflineRetailV2.Data;
using System.Windows;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_POSConsignorActionDlg : Window
    {
        public enum ConsignorAction
        {
            None = 0,
            PayConsignor = 1,
            ReceiveRent = 2
        }

        private string strConsignorName = "";
        private ConsignorAction selectedAction = ConsignorAction.None;

        public frm_POSConsignorActionDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnClose);
        }

        private void OnClose(object obj)
        {
            selectedAction = ConsignorAction.None;
            DialogResult = false;
            Close();
        }

        public string ConsignorName
        {
            get { return strConsignorName; }
            set { strConsignorName = value; }
        }

        public ConsignorAction SelectedAction
        {
            get { return selectedAction; }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Title.Text = "Pay or Collect Rent";
            lblConsignor.Text = string.IsNullOrWhiteSpace(strConsignorName)
                ? "Select how to settle with this consignor."
                : ("Select how to settle with " + strConsignorName + ".");
        }

        private void BtnPay_Click(object sender, RoutedEventArgs e)
        {
            selectedAction = ConsignorAction.PayConsignor;
            DialogResult = true;
            Close();
        }

        private void BtnRent_Click(object sender, RoutedEventArgs e)
        {
            selectedAction = ConsignorAction.ReceiveRent;
            DialogResult = true;
            Close();
        }
    }
}
