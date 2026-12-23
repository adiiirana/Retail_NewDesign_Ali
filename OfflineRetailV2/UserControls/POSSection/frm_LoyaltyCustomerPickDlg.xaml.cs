using System;
using System.Data;
using System.Windows;
using System.Windows.Input;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_LoyaltyCustomerPickDlg : Window
    {
        private DataTable _dtAllCustomers;
        private DataView _dvCustomers;

        public int SelectedCustomerID { get; private set; }
        public bool AllowWalkIn { get; set; }
        public bool AllowAddCustomer { get; set; } = true;
        public bool IsWalkIn { get; private set; }

        public frm_LoyaltyCustomerPickDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCommand);
        }

        private void OnCloseCommand(object obj)
        {
            DialogResult = false;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Title.Text = "Select Customer";
            if (btnWalkIn != null)
                btnWalkIn.Visibility = AllowWalkIn ? Visibility.Visible : Visibility.Collapsed;
            if (btnAddCustomer != null)
                btnAddCustomer.Visibility = AllowAddCustomer ? Visibility.Visible : Visibility.Collapsed;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                PosDataObject.Customer objCustomer = new PosDataObject.Customer();
                objCustomer.Connection = SystemVariables.Conn;
                _dtAllCustomers = objCustomer.FetchData(Settings.StoreCode, "Active Customers");
                if (_dtAllCustomers == null)
                {
                    _dtAllCustomers = new DataTable();
                }
                _dvCustomers = new DataView(_dtAllCustomers);
                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                DocMessage.MsgInformation("Could not load customers: " + ex.Message);
                _dvCustomers = new DataView();
            }
        }

        private void ApplySearchFilter()
        {
            string term = (txtSearch?.Text ?? "").Trim();
            if (string.IsNullOrEmpty(term))
            {
                _dvCustomers.RowFilter = "";
            }
            else
            {
                string escaped = term.Replace("'", "''");
                string like = "*" + escaped + "*";
                _dvCustomers.RowFilter =
                    "(CustomerID LIKE '" + like + "' OR FirstName LIKE '" + like + "' OR LastName LIKE '" + like +
                    "' OR WorkPhone LIKE '" + like + "' OR Company LIKE '" + like + "')";
            }
            grdCustomer.ItemsSource = _dvCustomers;
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_dvCustomers != null)
                ApplySearchFilter();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplySearchFilter();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnWalkIn_Click(object sender, RoutedEventArgs e)
        {
            SelectedCustomerID = 0;
            IsWalkIn = true;
            DialogResult = true;
            Close();
        }

        private void BtnAddCustomer_Click(object sender, RoutedEventArgs e)
        {
            if ((!SecurityPermission.AcssCustomerAdd) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return;
            }

            int newId = 0;
            frm_CustomerDlg dlg = new frm_CustomerDlg();
            try
            {
                dlg.ID = 0;
                dlg.Duplicate = false;
                dlg.bPOS = true;
                dlg.AddFromPOS = true;
                dlg.OtherStoreRecord = false;
                dlg.Owner = this;
                dlg.ShowDialog();
                newId = dlg.NewID > 0 ? dlg.NewID : dlg.ID;
            }
            finally
            {
                try { dlg.Close(); } catch { }
            }

            if (newId <= 0)
                return;

            // Prefer returning the newly created customer immediately for POS speed.
            SelectedCustomerID = newId;
            IsWalkIn = false;
            DialogResult = true;
            Close();
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            if (ConfirmSelection())
                CloseWithSelection();
        }

        private void GrdCustomer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ConfirmSelection())
                CloseWithSelection();
        }

        private bool ConfirmSelection()
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                DocMessage.MsgEnter("Please select a customer.");
                return false;
            }
            return true;
        }

        private void CloseWithSelection()
        {
            if (gridView1.FocusedRowHandle < 0) return;
            DataRowView row = _dvCustomers[gridView1.FocusedRowHandle];
            if (row != null && row.Row["ID"] != null && !string.IsNullOrEmpty(row.Row["ID"].ToString()))
            {
                SelectedCustomerID = GeneralFunctions.fnInt32(row.Row["ID"].ToString());
                IsWalkIn = false;
                DialogResult = true;
                Close();
            }
        }
    }
}
