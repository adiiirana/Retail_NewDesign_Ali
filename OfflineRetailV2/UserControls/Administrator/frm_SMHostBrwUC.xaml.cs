using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OfflineRetailV2.Data;
using System.Data;
using System.Data.SqlClient;



namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Interaction logic for frm_DummyBrwUC.xaml
    /// </summary>
    public partial class frm_SMHostBrwUC : UserControl
    {
        public frm_SMHostBrwUC()
        {
            InitializeComponent();
        }

        private frm_MainAdmin fParent;

        public frm_MainAdmin ParentForm
        {
            get { return fParent; }
            set { fParent = value; }
        }

        
        public void LoadSubmenu()
        {
            // New design: section page of white cards (see NdAdminUI)
            NdAdminUI.FillSection(this, pnlBody, lbNdTitle, lbNdSub, "Host", Btn_PreviewMouseLeftButtonDown, n => n == "Customers" ? "Host Customers" : n);
        }

        private void NdBackToOverview_Click(object sender, RoutedEventArgs e)
        {
            if (fParent != null) fParent.NdShowOverviewPage();
        }

        private void Btn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            fParent.ExecuteClickFromSubMenu((sender as System.Windows.Controls.Button).Tag.ToString());
        }

        
    }
}
