using OfflineRetailV2.Data;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Interaction logic for frm_SMInvoiceBrwUC.xaml
    /// </summary>
    public partial class frm_SMInvoiceBrwUC : UserControl
    {
        public frm_MainAdmin ParentForm { get; set; }

        public frm_SMInvoiceBrwUC()
        {
            InitializeComponent();
        }

        public void LoadSubmenu()
        {
            // New design: section page of white cards (see NdAdminUI)
            NdAdminUI.FillSection(this, pnlBody, lbNdTitle, lbNdSub, "Invoice", Btn_PreviewMouseLeftButtonDown);
        }

        private void NdBackToOverview_Click(object sender, RoutedEventArgs e)
        {
            if (ParentForm != null) ParentForm.NdShowOverviewPage();
        }

        private void Btn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            ParentForm.ExecuteClickFromSubMenu(((Button)sender).Tag.ToString());
        }
    }
}
