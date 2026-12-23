using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Threading;
using OfflineRetailV2.Data;
using PosDataObject;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_VariantProduct : Window
    {
        private DataTable dtbl;
        public int PID { get; set; }
        public bool OK { get; private set; }

        public frm_VariantProduct()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnClose);
        }

        private void OnClose(object obj)
        {
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ProductVariant obj = new ProductVariant();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            dtbl = obj.FetchByProduct(PID);
            if (dtbl.Rows.Count > 0 && dtbl.Rows[0]["OptionName"].ToString().Trim() != "")
                txtOptionName.Text = dtbl.Rows[0]["OptionName"].ToString();
            grdVariant.ItemsSource = dtbl;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            PostGrid();
            DataRow row = dtbl.NewRow();
            row["ID"] = 0;
            row["VariantName"] = "";
            row["SalePrice"] = 0d;
            row["Cost"] = 0d;
            row["QtyOnHand"] = 0d;
            row["OptionName"] = txtOptionName.Text.Trim();
            row["DisplayOrder"] = dtbl.Rows.Count + 1;
            dtbl.Rows.Add(row);
            Dispatcher.BeginInvoke(new Action(delegate
            {
                int handle = grdVariant.GetRowHandleByListIndex(dtbl.Rows.IndexOf(row));
                if (handle < 0) return;
                gridView.FocusedRowHandle = handle;
                gridView.FocusedColumn = colVariantName;
                gridView.ShowEditor();
            }), DispatcherPriority.Background);
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            PostGrid();
            DataRow row = SelectedRow();
            if (row == null) return;
            row.Delete();
        }

        private DataRow SelectedRow()
        {
            if (gridView.FocusedRowHandle < 0) return null;
            DataRowView view = grdVariant.GetRow(gridView.FocusedRowHandle) as DataRowView;
            if (view == null) return null;
            return view.Row;
        }

        private void PostGrid()
        {
            try
            {
                gridView.PostEditor();
            }
            catch { }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            PostGrid();
            string option = txtOptionName.Text.Trim();
            if (option == "")
            {
                new MessageBoxWindow().Show("Enter the option name, for example Size.", "Variant", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int named = 0;
            foreach (DataRow dr in dtbl.Rows)
            {
                if (dr.RowState == DataRowState.Deleted) continue;
                string name = dr["VariantName"].ToString().Trim();
                if (name == "") continue;
                named++;
                foreach (DataRow other in dtbl.Rows)
                {
                    if (other == dr || other.RowState == DataRowState.Deleted) continue;
                    if (string.Equals(other["VariantName"].ToString().Trim(), name, StringComparison.OrdinalIgnoreCase))
                    {
                        new MessageBoxWindow().Show("Each variant name must be unique.", "Variant", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }
            }
            if (named == 0)
            {
                new MessageBoxWindow().Show("Add at least one variant.", "Variant", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ProductVariant obj = new ProductVariant();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            obj.ProductID = PID;
            obj.LoginUserID = SystemVariables.CurrentUserID;
            obj.OptionName = option;
            obj.Variants = dtbl;
            string err = obj.Save();
            if (err != "")
            {
                new MessageBoxWindow().Show(err, "Variant", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            OK = true;
            Close();
        }

        public double GetStockTotal()
        {
            double total = 0;
            foreach (DataRow dr in dtbl.Rows)
            {
                if (dr.RowState == DataRowState.Deleted) continue;
                total += GeneralFunctions.fnDouble(dr["QtyOnHand"].ToString());
            }
            return total;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
