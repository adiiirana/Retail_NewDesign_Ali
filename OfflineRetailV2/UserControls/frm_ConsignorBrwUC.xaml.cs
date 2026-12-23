using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls
{
    public partial class frm_ConsignorBrwUC : UserControl
    {
        public frm_ConsignorBrwUC()
        {
            InitializeComponent();
        }

        private FullKeyboard fkybrd;
        bool IsAboutFullKybrdOpen = false;
        bool bOpenKeyBrd = false;
        private int intSelectedRowHandle;
        private frm_MainAdmin fParent;

        public frm_MainAdmin ParentForm
        {
            get { return fParent; }
            set { fParent = value; }
        }

        private void FKybrd_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsAboutFullKybrdOpen)
                e.Cancel = true;
            else
            {
                IsAboutFullKybrdOpen = false;
                e.Cancel = false;
            }
        }

        public void CloseKeyboards()
        {
            if (fkybrd != null)
                fkybrd.Close();
        }

        private void Image_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            fParent.RedirectToSubmenu("Items");
        }

        private DataTable ConsignorGridTable()
        {
            return grdConsignor.ItemsSource as DataTable;
        }

        public async Task SetCurrentRow(int RecordID)
        {
            DataTable dt = ConsignorGridTable();
            if (dt == null || dt.Rows.Count == 0) return;

            int intRecID = 0;
            int intColCtr = 0;
            for (intColCtr = 0; intColCtr < dt.Rows.Count; intColCtr++)
            {
                intRecID = GeneralFunctions.fnInt32((await GeneralFunctions.GetCellValue1(intColCtr, grdConsignor, colID)));
                if (RecordID == intRecID) break;
            }
            if (intColCtr >= 0) gridView1.FocusedRowHandle = intColCtr;
        }

        public async Task<int> ReturnRowID()
        {
            int intRecID = -1;
            DataTable dt = ConsignorGridTable();
            if (dt == null || dt.Rows.Count == 0) return intRecID;
            if (gridView1.FocusedRowHandle < 0) return intRecID;
            intRecID = GeneralFunctions.fnInt32((await GeneralFunctions.GetCellValue1(gridView1.FocusedRowHandle, grdConsignor, colID)));
            return intRecID;
        }

        public void FetchData()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            DataTable dbtbl = obj.FetchData();
            if (dbtbl == null) dbtbl = new DataTable();

            byte[] strip = GeneralFunctions.GetImageAsByteArray();
            DataTable dtblTemp = dbtbl.DefaultView.ToTable();
            DataColumn column = new DataColumn("Image");
            column.DataType = System.Type.GetType("System.Byte[]");
            column.AllowDBNull = true;
            column.Caption = "Image";
            dtblTemp.Columns.Add(column);
            foreach (DataRow dr in dtblTemp.Rows)
                dr["Image"] = strip;

            grdConsignor.ItemsSource = dtblTemp;
            dtblTemp.Dispose();
            dbtbl.Dispose();
        }

        private async void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if ((!SecurityPermission.AcssConsignorAdd) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return;
            }

            int intNewRecID = 0;
            MainWindow mwAdd = Window.GetWindow(this) as MainWindow;
            if (mwAdd != null) mwAdd.blurGrid.Visibility = Visibility.Visible;
            frm_ConsignorDlg frmDlg = new frm_ConsignorDlg();
            try
            {
                frmDlg.ID = 0;
                frmDlg.BrowseForm = this;
                frmDlg.ShowDialog();
                intNewRecID = frmDlg.NewID;
            }
            finally
            {
                frmDlg.Close();
                if (mwAdd != null) mwAdd.blurGrid.Visibility = Visibility.Collapsed;
            }
            if (intNewRecID > 0) await SetCurrentRow(intNewRecID);
        }

        private async Task EditProcess()
        {
            if ((!SecurityPermission.AcssConsignorEdit) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return;
            }

            int intNewRecID = 0;
            DataTable dtEdit = ConsignorGridTable();
            if (dtEdit == null || dtEdit.Rows.Count == 0) return;

            MainWindow mwEdit = Window.GetWindow(this) as MainWindow;
            if (mwEdit != null) mwEdit.blurGrid.Visibility = Visibility.Visible;
            frm_ConsignorDlg frmDlg = new frm_ConsignorDlg();
            try
            {
                frmDlg.ID = await ReturnRowID();
                if (frmDlg.ID > 0)
                {
                    frmDlg.BrowseForm = this;
                    frmDlg.ShowDialog();
                    intNewRecID = frmDlg.ID;
                }
            }
            finally
            {
                frmDlg.Close();
                if (mwEdit != null) mwEdit.blurGrid.Visibility = Visibility.Collapsed;
            }
            await SetCurrentRow(intNewRecID);
        }

        private async void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            await EditProcess();
        }

        private async void GridView1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            await EditProcess();
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if ((!SecurityPermission.AcssConsignorDelete) && (SystemVariables.CurrentUserID > 0))
            {
                DocMessage.MsgPermission();
                return;
            }
            int intRowID = gridView1.FocusedRowHandle;
            DataTable dtDel = ConsignorGridTable();
            if (dtDel == null || dtDel.Rows.Count == 0) return;

            int intRecdID = await ReturnRowID();
            if (intRecdID <= 0) return;

            if (!DocMessage.MsgDelete("Consignor")) return;

            PosDataObject.Consignor objCheck = new PosDataObject.Consignor();
            objCheck.Connection = new SqlConnection(SystemVariables.ConnectionString);
            if (objCheck.IsExistProduct(intRecdID) > 0)
            {
                DocMessage.MsgInformation("This Consignor is assigned to one or more products and cannot be deleted.");
                return;
            }

            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            string strError = obj.DeleteRecord(intRecdID);
            if (strError != "")
                DocMessage.ShowException("Deleting Consignor", strError);
            FetchData();
            DataTable dtAfter = ConsignorGridTable();
            if (dtAfter != null && dtAfter.Rows.Count > 1)
                gridView1.FocusedRowHandle = intRowID - 1;
        }

        private void TxtSearchGrdData_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearchGrdData.InfoText == "Search Consignors")
                txtSearchGrdData.Text = "";

            if (Settings.UseTouchKeyboardInAdmin == "N") return;
            if (bOpenKeyBrd) return;
            CloseKeyboards();

            if (!IsAboutFullKybrdOpen)
            {
                fkybrd = new FullKeyboard();
                var location = (sender as System.Windows.Controls.TextBox).PointToScreen(new Point(0, 0));
                fkybrd.Left = GeneralFunctions.fnInt32((SystemParameters.WorkArea.Width - 800) / 2);
                if (location.Y + 35 + 320 > System.Windows.SystemParameters.WorkArea.Height)
                    fkybrd.Top = location.Y - 35 - 320;
                else
                    fkybrd.Top = location.Y + 35;
                fkybrd.Height = 320;
                fkybrd.Width = 800;
                fkybrd.IsWindow = false;
                fkybrd.calledusercontrol = this;
                fkybrd.UCEdit = sender as System.Windows.Controls.TextBox;
                fkybrd.Closing += new System.ComponentModel.CancelEventHandler(FKybrd_Closing);
                fkybrd.Show();
                IsAboutFullKybrdOpen = true;
            }
        }

        private void TxtSearchGrdData_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearchGrdData.Text == "")
                txtSearchGrdData.InfoText = "Search Consignors";
            bOpenKeyBrd = false;
            CloseKeyboards();
        }

        private void TxtSearchGrdData_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearchGrdData.Text == "Search Consignors") return;
            if (txtSearchGrdData.Text == "")
            {
                grdConsignor.FilterString = "";
                return;
            }
            string filterValue = (txtSearchGrdData.Text ?? "").Replace("'", "''");
            if (!String.IsNullOrEmpty(filterValue))
                grdConsignor.FilterString = "([Name] LIKE '%" + filterValue + "%' OR [Contact] LIKE '%" + filterValue + "%' OR [ConsignorID] LIKE '%" + filterValue + "%')";
        }

        private void TxtSearchGrdData_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if ((!IsAboutFullKybrdOpen) && (Settings.UseTouchKeyboardInAdmin == "Y"))
            {
                fkybrd = new FullKeyboard();
                var location = (sender as System.Windows.Controls.TextBox).PointToScreen(new Point(0, 0));
                fkybrd.Left = GeneralFunctions.fnInt32((SystemParameters.WorkArea.Width - 800) / 2);
                if (location.Y + 35 + 320 > System.Windows.SystemParameters.WorkArea.Height)
                    fkybrd.Top = location.Y - 35 - 320;
                else
                    fkybrd.Top = location.Y + 35;
                fkybrd.Height = 320;
                fkybrd.Width = 800;
                fkybrd.IsWindow = false;
                fkybrd.calledusercontrol = this;
                fkybrd.UCEdit = sender as System.Windows.Controls.TextBox;
                fkybrd.Closing += new System.ComponentModel.CancelEventHandler(FKybrd_Closing);
                bOpenKeyBrd = true;
                fkybrd.Show();
                IsAboutFullKybrdOpen = true;
            }
        }
    }
}
