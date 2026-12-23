using System;
using System.Data;
using System.Windows;
using System.Windows.Input;
using OfflineRetailV2.Data;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Editors;


namespace OfflineRetailV2.UserControls.POSSection
{
    /// <summary>
    /// Interaction logic for frm_SaleSetDlg.xaml
    /// </summary>
    public partial class frm_SaleSetDlg : Window
    {
        NumKeyboard nkybrd;
        bool IsAboutNumKybrdOpen = false;
        FullKeyboard fkybrd;
        bool IsAboutFullKybrdOpen = false;

        private string strITMFAMILY;
        private int intITMID;
        private string strITMTXT;
        private string strITMSKU;
        private double dblITMPRICE;

        private bool boolOK;
        private bool boolLoading = false;
        private bool boolSelecting = false;
        private DataTable dtblLookup;

        public frm_SaleSetDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCOmmand);
        }

        private void OnCloseCOmmand(object obj)
        {
            CloseKeyboards();
            Close();
        }

        public bool OK
        {
            get { return boolOK; }
            set { boolOK = value; }
        }

        public string ITMFAMILY
        {
            get { return strITMFAMILY; }
            set { strITMFAMILY = value; }
        }

        public double ITMPRICE
        {
            get { return dblITMPRICE; }
            set { dblITMPRICE = value; }
        }

        public int ITMID
        {
            get { return intITMID; }
            set { intITMID = value; }
        }

        public string ITMSKU
        {
            get { return strITMSKU; }
            set { strITMSKU = value; }
        }

        public string ITMTXT
        {
            get { return strITMTXT; }
            set { strITMTXT = value; }
        }

        private bool IsItemMode
        {
            get { return rgTypeI.IsChecked == true; }
        }

        public void populatebrand()
        {
            PosDataObject.Discounts objCategory = new PosDataObject.Discounts();
            objCategory.Connection = SystemVariables.Conn;
            DataTable dbtblCat = objCategory.LookupBrand();

            byte[] strip = GeneralFunctions.GetImageAsByteArray();
            DataTable dtblTemp = dbtblCat.DefaultView.ToTable();
            DataColumn column = new DataColumn("Image");
            column.DataType = System.Type.GetType("System.Byte[]");
            column.AllowDBNull = true;
            column.Caption = "Image";
            dtblTemp.Columns.Add(column);

            foreach (DataRow dr in dtblTemp.Rows)
            {
                dr["Image"] = strip;
            }

            BindLookup(dtblTemp, "BrandID", "BrandDescription");
        }

        public void populatelkup()
        {
            PosDataObject.Discounts objCategory = new PosDataObject.Discounts();
            objCategory.Connection = SystemVariables.Conn;
            DataTable dbtblCat = objCategory.LookupProduct();

            byte[] strip = GeneralFunctions.GetImageAsByteArray();
            DataTable dtblTemp = dbtblCat.DefaultView.ToTable();
            DataColumn column = new DataColumn("Image");
            column.DataType = System.Type.GetType("System.Byte[]");
            column.AllowDBNull = true;
            column.Caption = "Image";
            dtblTemp.Columns.Add(column);

            foreach (DataRow dr in dtblTemp.Rows)
            {
                dr["Image"] = strip;
            }

            BindLookup(dtblTemp, "SKU", "Description");
        }

        private void BindLookup(DataTable source, string codeField, string descField)
        {
            dtblLookup = source;
            colCode.FieldName = codeField;
            colCode.Header = IsItemMode ? "SKU" : "Code";
            colCode.Visible = true;
            colCode.Width = 150;
            colCode.FixedWidth = true;

            colDesc.FieldName = descField;
            colDesc.Header = "Description";
            colDesc.Visible = true;
            colDesc.VisibleIndex = 1;

            boolSelecting = true;
            grdLookup.ItemsSource = null;
            grdLookup.ItemsSource = dtblLookup;
            viewLookup.FocusedRowHandle = DataControlBase.InvalidRowHandle;
            boolSelecting = false;

            ApplySearchFilter(txtSearch.Text);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            nkybrd = new NumKeyboard();
            Title.Text = Properties.Resources.Set_Sale_Price;

            HidePriceFields();

            if (strITMFAMILY == "I")
            {
                rgTypeI.IsChecked = true;
                lbText.Text = Properties.Resources.Select_Item;
                populatelkup();
            }
            else if (strITMFAMILY == "F")
            {
                rgTypeF.IsChecked = true;
                lbText.Text = Properties.Resources.Select_Family;
                populatebrand();
            }
            else
            {
                lbText.Text = Properties.Resources.Select_Item;
                populatelkup();
            }

            if (intITMID > 0)
            {
                SelectLookupRowById(intITMID);
                numSale.Text = dblITMPRICE.ToString("f2");
                LoadPricesForSelected();
            }

            boolLoading = true;
        }

        private void HidePriceFields()
        {
            label2.Visibility = label3.Visibility = label4.Visibility = Visibility.Hidden;
            numA.Visibility = numB.Visibility = numC.Visibility = Visibility.Hidden;
            label5.Visibility = numSale.Visibility = Visibility.Hidden;
        }

        private void ShowPriceFields()
        {
            label2.Visibility = label3.Visibility = label4.Visibility = Visibility.Visible;
            numA.Visibility = numB.Visibility = numC.Visibility = Visibility.Visible;
            label5.Visibility = numSale.Visibility = Visibility.Visible;
        }

        private void RgTypeI_Checked(object sender, RoutedEventArgs e)
        {
            CloseKeyboards();
            if (!boolLoading) return;

            HidePriceFields();
            txtSearch.Text = "";
            intITMID = 0;
            strITMTXT = "";
            strITMSKU = "";

            if (IsItemMode)
            {
                lbText.Text = Properties.Resources.Select_Item;
                populatelkup();
            }
            else
            {
                lbText.Text = Properties.Resources.Select_Family;
                populatebrand();
            }
        }

        private void TxtSearch_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            ApplySearchFilter(txtSearch.Text);
        }

        private void ApplySearchFilter(string text)
        {
            if (dtblLookup == null)
            {
                grdLookup.ItemsSource = null;
                return;
            }

            string filter = (text ?? "").Trim();
            DataView view = dtblLookup.DefaultView;
            if (string.IsNullOrEmpty(filter))
            {
                view.RowFilter = "";
            }
            else
            {
                string escaped = filter.Replace("'", "''");
                string codeField = colCode.FieldName;
                string descField = colDesc.FieldName;
                view.RowFilter = string.Format(
                    "Convert([{0}], 'System.String') LIKE '%{2}%' OR Convert([{1}], 'System.String') LIKE '%{2}%'",
                    codeField, descField, escaped);
            }

            boolSelecting = true;
            grdLookup.ItemsSource = view;
            viewLookup.FocusedRowHandle = DataControlBase.InvalidRowHandle;
            boolSelecting = false;
        }

        private void ViewLookup_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (boolSelecting) return;
            if (viewLookup.FocusedRowHandle < 0) return;
            LoadPricesForSelected();
        }

        private void GrdLookup_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (viewLookup.FocusedRowHandle < 0) return;
            LoadPricesForSelected();
        }

        private int GetSelectedLookupId()
        {
            if (viewLookup.FocusedRowHandle < 0) return 0;
            object val = grdLookup.GetCellValue(viewLookup.FocusedRowHandle, "ID");
            return GeneralFunctions.fnInt32(val);
        }

        private string GetSelectedLookupText()
        {
            if (viewLookup.FocusedRowHandle < 0) return "";
            object val = grdLookup.GetCellValue(viewLookup.FocusedRowHandle, colDesc.FieldName);
            return val == null ? "" : val.ToString();
        }

        private void SelectLookupRowById(int id)
        {
            if (dtblLookup == null || id <= 0) return;

            ApplySearchFilter("");
            for (int i = 0; i < grdLookup.VisibleRowCount; i++)
            {
                int rowHandle = grdLookup.GetRowHandleByVisibleIndex(i);
                if (GeneralFunctions.fnInt32(grdLookup.GetCellValue(rowHandle, "ID")) == id)
                {
                    boolSelecting = true;
                    viewLookup.FocusedRowHandle = rowHandle;
                    boolSelecting = false;

                    object desc = grdLookup.GetCellValue(rowHandle, colDesc.FieldName);
                    txtSearch.Text = desc == null ? "" : desc.ToString();
                    return;
                }
            }
        }

        private void LoadPricesForSelected()
        {
            int id = GetSelectedLookupId();
            if (id <= 0) return;

            PosDataObject.Product objp = new PosDataObject.Product();
            objp.Connection = SystemVariables.Conn;
            DataTable dtbl = IsItemMode
                ? objp.ShowRecord(id)
                : objp.ShowRecordOfFamily(id);

            foreach (DataRow dr in dtbl.Rows)
            {
                numA.Text = GeneralFunctions.fnDouble(dr["PriceA"].ToString()).ToString("f2");
                numB.Text = GeneralFunctions.fnDouble(dr["PriceB"].ToString()).ToString("f2");
                numC.Text = GeneralFunctions.fnDouble(dr["PriceC"].ToString()).ToString("f2");
                break;
            }
            dtbl.Dispose();
            ShowPriceFields();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            int iEditValue = GetSelectedLookupId();
            if (iEditValue <= 0) return;

            if (GeneralFunctions.fnDouble(numSale.Text) == 0)
            {
                if (DocMessage.MsgConfirmation(Properties.Resources.You_have_set_sale_price_to + " 0.00." + "\n" + Properties.Resources.Do_you_want_to_continue_) == MessageBoxResult.No) return;
            }

            intITMID = iEditValue;
            strITMTXT = GetSelectedLookupText();
            strITMFAMILY = IsItemMode ? "I" : "F";
            strITMSKU = GetSKUorBrandCode(strITMFAMILY, iEditValue);
            dblITMPRICE = GeneralFunctions.fnDouble(numSale.Text);
            boolOK = true;
            CloseKeyboards();
            Close();
        }

        private string GetSKUorBrandCode(string GetType, int RefID)
        {
            string val = "";
            if (GetType == "F")
            {
                DataTable dtbl = new DataTable();
                PosDataObject.Brand objp = new PosDataObject.Brand();
                objp.Connection = SystemVariables.Conn;
                dtbl = objp.ShowRecord(RefID);
                foreach (DataRow dr in dtbl.Rows)
                {
                    val = dr["BrandID"].ToString();
                    break;
                }
                dtbl.Dispose();
            }

            if (GetType == "I")
            {
                PosDataObject.Product objp = new PosDataObject.Product();
                objp.Connection = SystemVariables.Conn;
                val = objp.GetProductSKU(RefID);
            }

            return val;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            boolOK = false;
            CloseKeyboards();
            Close();
        }

        private void CloseKeyboards()
        {
            if (fkybrd != null && IsAboutFullKybrdOpen)
            {
                fkybrd.Close();
            }
            if (nkybrd != null && IsAboutNumKybrdOpen)
            {
                nkybrd.Close();
            }
        }

        private void Full_LostFocus(object sender, RoutedEventArgs e)
        {
            // Keep keyboard open while typing; close only when leaving search field.
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!txtSearch.IsKeyboardFocusWithin)
                {
                    CloseKeyboards();
                }
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void TxtSearch_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Re-open keyboard even when the search box already has focus.
            TextEdit editor = sender as TextEdit;
            if (editor != null && !editor.IsKeyboardFocusWithin)
            {
                editor.Focus();
            }
            ShowSearchKeyboard();
        }

        private void Full_GotFocus(object sender, RoutedEventArgs e)
        {
            ShowSearchKeyboard();
        }

        private void ShowSearchKeyboard()
        {
            if (Settings.UseTouchKeyboardInAdmin == "N") return;

            if (IsAboutFullKybrdOpen && fkybrd != null)
            {
                fkybrd.Topmost = true;
                return;
            }

            if (nkybrd != null && IsAboutNumKybrdOpen)
            {
                nkybrd.Close();
            }

            fkybrd = new FullKeyboard();
            fkybrd.Width = 800;
            fkybrd.Height = 320;
            fkybrd.Left = GeneralFunctions.fnInt32((SystemParameters.WorkArea.Width - fkybrd.Width) / 2);
            fkybrd.Top = SystemParameters.WorkArea.Height - fkybrd.Height;
            fkybrd.IsWindow = true;
            fkybrd.calledform = this;
            fkybrd.Closing += new System.ComponentModel.CancelEventHandler(FKybrd_Closing);
            IsAboutFullKybrdOpen = true;
            fkybrd.Show();
        }

        private void FKybrd_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            IsAboutFullKybrdOpen = false;
            e.Cancel = false;
            fkybrd = null;
        }

        private void Num_LostFocus(object sender, RoutedEventArgs e)
        {
            if (nkybrd != null)
            {
                nkybrd.Close();
            }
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
                {
                    nkybrd.Top = location.Y - 270;
                }
                else
                {
                    nkybrd.Top = location.Y + 35;
                }

                nkybrd.Height = 270;
                nkybrd.Width = 385;
                nkybrd.IsWindow = true;
                nkybrd.CalledForm = this;
                nkybrd.Closing += new System.ComponentModel.CancelEventHandler(NKybrd_Closing);
                nkybrd.Show();
                IsAboutNumKybrdOpen = true;
            }
        }

        private void NKybrd_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsAboutNumKybrdOpen)
            {
                e.Cancel = true;
            }
            else
            {
                IsAboutNumKybrdOpen = false;
                e.Cancel = false;
            }
        }
    }
}
