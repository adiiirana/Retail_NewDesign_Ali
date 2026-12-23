using OfflineRetailV2.Data;
using System;
using System.Data;
using System.Windows;
using DevExpress.Xpf.Grid;

namespace OfflineRetailV2.UserControls.POSSection
{
    /// <summary>
    /// Lets the cashier choose between several products that match the same scanned code (SKU / SKU2 / SKU3 / UPC)
    /// so a consigned item is never rung against the wrong provider.
    /// </summary>
    public partial class frm_POSConsignorProductPickDlg : Window
    {
        private DataTable dtblProducts;
        private int intSelectedProductId;
        private string strSelectedSKU = "";

        public frm_POSConsignorProductPickDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnClose);
        }

        private void OnClose(object obj)
        {
            DialogResult = false;
            Close();
        }

        public DataTable Products
        {
            get { return dtblProducts; }
            set { dtblProducts = value; }
        }

        public int SelectedProductId
        {
            get { return intSelectedProductId; }
        }

        public string SelectedSKU
        {
            get { return strSelectedSKU; }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            grdProducts.ItemsSource = dtblProducts;
            if (dtblProducts != null && dtblProducts.Rows.Count > 0)
                grdProducts.CurrentItem = dtblProducts.DefaultView[0];
            grdProducts.Focus();
        }

        private bool TakeSelection()
        {
            DataRowView row = grdProducts.CurrentItem as DataRowView;
            if (row == null)
            {
                DocMessage.MsgInformation("Select a product.");
                return false;
            }
            intSelectedProductId = GeneralFunctions.fnInt32(row["ID"].ToString());
            strSelectedSKU = row["SKU"].ToString();
            return true;
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (!TakeSelection()) return;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            intSelectedProductId = 0;
            strSelectedSKU = "";
            DialogResult = false;
            Close();
        }

        private void ViewProducts_RowDoubleClick(object sender, RowDoubleClickEventArgs e)
        {
            if (!TakeSelection()) return;
            DialogResult = true;
            Close();
        }
    }
}
