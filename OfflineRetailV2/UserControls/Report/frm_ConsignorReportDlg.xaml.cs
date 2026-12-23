using System;
using System.Data;
using System.Windows;
using System.Windows.Input;
using DevExpress.Xpf.Printing;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls.Report
{
    public partial class frm_ConsignorReportDlg : Window
    {
        private string strReportMode = "Payout";

        public frm_ConsignorReportDlg()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCommandExecute);
        }

        public string ReportMode
        {
            get { return strReportMode; }
            set { strReportMode = value; }
        }

        private void OnCloseCommandExecute(object obj)
        {
            Close();
        }

        public void PopulateConsignor()
        {
            PosDataObject.Consignor obj = new PosDataObject.Consignor();
            obj.Connection = SystemVariables.Conn;
            obj.DataObjectCulture_None = Settings.DataObjectCulture_All ?? "(All)";
            DataTable dbtbl = obj.FetchLookupData();
            if (dbtbl == null) dbtbl = new DataTable();

            // Ensure an All option at ID 0
            if (dbtbl.Rows.Count == 0 || dbtbl.Rows[0]["ID"].ToString() != "0")
            {
                DataRow all = dbtbl.NewRow();
                all["ID"] = "0";
                if (dbtbl.Columns.Contains("ConsignorID")) all["ConsignorID"] = "";
                if (dbtbl.Columns.Contains("Name")) all["Name"] = Settings.DataObjectCulture_All ?? "(All)";
                if (dbtbl.Columns.Contains("Contact")) all["Contact"] = "";
                if (dbtbl.Columns.Contains("CommissionPercent")) all["CommissionPercent"] = "0";
                dbtbl.Rows.InsertAt(all, 0);
            }
            else
            {
                dbtbl.Rows[0]["Name"] = Settings.DataObjectCulture_All ?? "(All)";
            }

            byte[] strip = GeneralFunctions.GetImageAsByteArray();
            DataTable dtblTemp = dbtbl.DefaultView.ToTable();
            if (!dtblTemp.Columns.Contains("Image"))
            {
                DataColumn column = new DataColumn("Image");
                column.DataType = typeof(byte[]);
                column.AllowDBNull = true;
                dtblTemp.Columns.Add(column);
            }
            foreach (DataRow dr in dtblTemp.Rows)
                dr["Image"] = strip;

            cmbConsignor.ItemsSource = dtblTemp;
            cmbConsignor.EditValue = "0";
            dbtbl.Dispose();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (strReportMode == "Summary")
                Title.Text = "Sales Summary";
            else if (strReportMode == "Statement")
                Title.Text = "Consignor Statement";
            else if (strReportMode == "Rent")
                Title.Text = "Consignor Rent Payments";
            else
                Title.Text = "Commission / Payout";

            PopulateConsignor();
            dtFrom.EditValue = DateTime.Today.Date.AddDays(-7);
            dtTo.EditValue = DateTime.Today.Date;
        }

        private void ClickButton(string eventtype)
        {
            Cursor = Cursors.Wait;
            try
            {
                ExecuteReport(eventtype);
            }
            catch (Exception ex)
            {
                DocMessage.ShowException("Consignor report", ex.Message);
            }
            finally
            {
                Cursor = Cursors.Arrow;
            }
        }

        private void ExecuteReport(string eventtype)
        {
            if (dtFrom.EditValue == null || dtTo.EditValue == null)
            {
                DocMessage.MsgInformation("Select From and To dates");
                return;
            }
            if (Settings.ReportHeader == "")
            {
                DocMessage.MsgInformation("Enter Store Details in Settings");
                return;
            }

            int consignId = 0;
            if (cmbConsignor.EditValue != null)
                consignId = GeneralFunctions.fnInt32(cmbConsignor.EditValue.ToString());

            PosDataObject.Sales objSales = new PosDataObject.Sales();
            objSales.Connection = SystemVariables.Conn;

            if (strReportMode == "Summary")
                ExecuteSummary(eventtype, objSales, consignId);
            else if (strReportMode == "Statement")
                ExecuteStatement(eventtype, objSales, consignId);
            else if (strReportMode == "Rent")
                ExecuteRent(eventtype, objSales, consignId);
            else
                ExecutePayout(eventtype, objSales, consignId);
        }

        /// <summary>Rent payments: ledger R (Balance) and C (Pay Now) with space and consignor details.</summary>
        private void ExecuteRent(string eventtype, PosDataObject.Sales objSales, int consignId)
        {
            DataTable dtbl = objSales.FetchConsignorRentPaymentsData(
                consignId,
                GeneralFunctions.fnDate(dtFrom.EditValue.ToString()),
                GeneralFunctions.fnDate(dtTo.EditValue.ToString()));

            if (dtbl == null || dtbl.Rows.Count == 0)
            {
                DocMessage.MsgInformation("No Record Found");
                if (dtbl != null) dtbl.Dispose();
                return;
            }

            OfflineRetailV2.Report.Consignor.repConsignorRentPayments rep = new OfflineRetailV2.Report.Consignor.repConsignorRentPayments();
            try
            {
                GeneralFunctions.MakeReportWatermark(rep);
                rep.rReportHeaderCompany.Text = Settings.ReportHeader_Company;
                rep.rReportHeader.Text = Settings.ReportHeader_Address;
                rep.rDate.Text = GeneralFunctions.fnDate(dtFrom.EditValue).ToString("d") + "  to  " + GeneralFunctions.fnDate(dtTo.EditValue).ToString("d");
                rep.DecimalPlace = Settings.DecimalPlace;
                rep.DataSource = dtbl;
                rep.GroupHeader1.GroupFields.Clear();
                rep.GroupHeader1.GroupFields.Add(rep.CreateGroupField("ConsignorKey"));

                rep.rConsignor.DataBindings.Add("Text", dtbl, "ConsignorName");
                rep.rConsignorCode.DataBindings.Add("Text", dtbl, "ConsignorCode");
                rep.rPosted.DataBindings.Add("Text", dtbl, "PostedOn");
                rep.rDue.DataBindings.Add("Text", dtbl, "DueDate");
                rep.rMethod.DataBindings.Add("Text", dtbl, "Method");
                rep.rSpace.DataBindings.Add("Text", dtbl, "SpaceDisplay");
                rep.rNotes.DataBindings.Add("Text", dtbl, "Notes");
                rep.rAmount.DataBindings.Add("Text", dtbl, "Amount");

                OutputReport(eventtype, rep, dtbl, "consignor_rent_payments.pdf", "Consignor Rent Payments");
            }
            finally
            {
                rep.Dispose();
                dtbl.Dispose();
            }
        }

        /// <summary>Statement: sales (S), rent charges (R) and payouts (P) with a running payable balance per consignor.</summary>
        private void ExecuteStatement(string eventtype, PosDataObject.Sales objSales, int consignId)
        {
            DataTable dtbl = objSales.FetchConsignorStatementData(
                consignId,
                GeneralFunctions.fnDate(dtFrom.EditValue.ToString()),
                GeneralFunctions.fnDate(dtTo.EditValue.ToString()));

            if (dtbl == null || dtbl.Rows.Count == 0)
            {
                DocMessage.MsgInformation("No Record Found");
                if (dtbl != null) dtbl.Dispose();
                return;
            }

            OfflineRetailV2.Report.Consignor.repConsignorStatement rep = new OfflineRetailV2.Report.Consignor.repConsignorStatement();
            try
            {
                GeneralFunctions.MakeReportWatermark(rep);
                rep.rReportHeaderCompany.Text = Settings.ReportHeader_Company;
                rep.rReportHeader.Text = Settings.ReportHeader_Address;
                rep.rDate.Text = GeneralFunctions.fnDate(dtFrom.EditValue).ToString("d") + "  to  " + GeneralFunctions.fnDate(dtTo.EditValue).ToString("d");
                rep.DecimalPlace = Settings.DecimalPlace;
                rep.DataSource = dtbl;
                rep.GroupHeader1.GroupFields.Clear();
                rep.GroupHeader1.GroupFields.Add(rep.CreateGroupField("ConsignorKey"));

                rep.rConsignor.DataBindings.Add("Text", dtbl, "ConsignorName");
                rep.rConsignorCode.DataBindings.Add("Text", dtbl, "ConsignorID");
                rep.rEntryDate.DataBindings.Add("Text", dtbl, "EntryDate");
                rep.rType.DataBindings.Add("Text", dtbl, "TypeLabel");
                rep.rRef.DataBindings.Add("Text", dtbl, "Reference");
                rep.rDesc.DataBindings.Add("Text", dtbl, "Description");
                rep.rSale.DataBindings.Add("Text", dtbl, "SaleAmount");
                rep.rRent.DataBindings.Add("Text", dtbl, "RentAmount");
                rep.rPayout.DataBindings.Add("Text", dtbl, "PayoutAmount");
                rep.rBalance.DataBindings.Add("Text", dtbl, "Balance");

                OutputReport(eventtype, rep, dtbl, "consignor_statement.pdf", "Consignor Statement");
            }
            finally
            {
                rep.Dispose();
                dtbl.Dispose();
            }
        }

        private void ExecutePayout(string eventtype, PosDataObject.Sales objSales, int consignId)
        {
            DataTable dtbl = objSales.FetchConsignorPayoutReportData(
                consignId,
                GeneralFunctions.fnDate(dtFrom.EditValue.ToString()),
                GeneralFunctions.fnDate(dtTo.EditValue.ToString()));

            if (dtbl == null || dtbl.Rows.Count == 0)
            {
                DocMessage.MsgInformation("No Record Found");
                if (dtbl != null) dtbl.Dispose();
                return;
            }

            OfflineRetailV2.Report.Consignor.repConsignorPayout rep = new OfflineRetailV2.Report.Consignor.repConsignorPayout();
            try
            {
                GeneralFunctions.MakeReportWatermark(rep);
                rep.rReportHeaderCompany.Text = Settings.ReportHeader_Company;
                rep.rReportHeader.Text = Settings.ReportHeader_Address;
                rep.rDate.Text = GeneralFunctions.fnDate(dtFrom.EditValue).ToString("d") + "  to  " + GeneralFunctions.fnDate(dtTo.EditValue).ToString("d");
                rep.DecimalPlace = Settings.DecimalPlace;
                rep.DataSource = dtbl;
                rep.GroupHeader1.GroupFields.Clear();
                rep.GroupHeader1.GroupFields.Add(rep.CreateGroupField("ConsignorKey"));

                rep.rConsignor.DataBindings.Add("Text", dtbl, "ConsignorName");
                rep.rConsignorCode.DataBindings.Add("Text", dtbl, "ConsignorID");
                rep.rTransDate.DataBindings.Add("Text", dtbl, "TransDate");
                rep.rInvoice.DataBindings.Add("Text", dtbl, "InvoiceNo");
                rep.rSKU.DataBindings.Add("Text", dtbl, "SKU");
                rep.rDesc.DataBindings.Add("Text", dtbl, "Description");
                rep.rQty.DataBindings.Add("Text", dtbl, "Qty");
                rep.rNetSale.DataBindings.Add("Text", dtbl, "NetSale");
                rep.rCommRate.DataBindings.Add("Text", dtbl, "ConsignorCommissionRate");
                rep.rStoreComm.DataBindings.Add("Text", dtbl, "ConsignorCommissionAmount");
                rep.rPayable.DataBindings.Add("Text", dtbl, "ConsignorAmount");

                OutputReport(eventtype, rep, dtbl, "consignor_payout.pdf", "Consignor Payout");
            }
            finally
            {
                rep.Dispose();
                dtbl.Dispose();
            }
        }

        private void ExecuteSummary(string eventtype, PosDataObject.Sales objSales, int consignId)
        {
            DataTable dtbl = objSales.FetchConsignorSalesSummaryData(
                consignId,
                GeneralFunctions.fnDate(dtFrom.EditValue.ToString()),
                GeneralFunctions.fnDate(dtTo.EditValue.ToString()));

            if (dtbl == null || dtbl.Rows.Count == 0)
            {
                DocMessage.MsgInformation("No Record Found");
                if (dtbl != null) dtbl.Dispose();
                return;
            }

            OfflineRetailV2.Report.Consignor.repConsignorSalesSummary rep = new OfflineRetailV2.Report.Consignor.repConsignorSalesSummary();
            try
            {
                GeneralFunctions.MakeReportWatermark(rep);
                rep.rReportHeaderCompany.Text = Settings.ReportHeader_Company;
                rep.rReportHeader.Text = Settings.ReportHeader_Address;
                rep.rDate.Text = GeneralFunctions.fnDate(dtFrom.EditValue).ToString("d") + "  to  " + GeneralFunctions.fnDate(dtTo.EditValue).ToString("d");
                rep.DecimalPlace = Settings.DecimalPlace;
                rep.DataSource = dtbl;

                rep.rConsignorCode.DataBindings.Add("Text", dtbl, "ConsignorID");
                rep.rConsignorName.DataBindings.Add("Text", dtbl, "ConsignorName");
                rep.rSaleLines.DataBindings.Add("Text", dtbl, "SaleLines");
                rep.rNetSales.DataBindings.Add("Text", dtbl, "NetSales");
                rep.rStoreCommission.DataBindings.Add("Text", dtbl, "StoreCommission");
                rep.rPayable.DataBindings.Add("Text", dtbl, "Payable");

                OutputReport(eventtype, rep, dtbl, "consignor_sales_summary.pdf", "Consignor Sales Summary");
            }
            finally
            {
                rep.Dispose();
                dtbl.Dispose();
            }
        }

        private void OutputReport(string eventtype, DevExpress.XtraReports.UI.XtraReport rep, DataTable dtbl, string attachfile, string emailSubject)
        {
            try
            {
                if (eventtype == "Preview")
                {
                    if (Settings.ReportPrinterName != "") rep.PrinterName = Settings.ReportPrinterName;
                    rep.CreateDocument();
                    rep.PrintingSystem.ShowMarginsWarning = false;
                    rep.PrintingSystem.ShowPrintStatusDialog = false;
                    DocumentPreviewWindow window = new DocumentPreviewWindow() { WindowState = WindowState.Maximized };
                    window.PreviewControl.DocumentSource = rep;
                    window.ShowDialog();
                }
                else if (eventtype == "Print")
                {
                    rep.CreateDocument();
                    rep.PrintingSystem.ShowMarginsWarning = false;
                    GeneralFunctions.PrintReport(rep);
                }
                else if (eventtype == "Email")
                {
                    rep.CreateDocument();
                    rep.PrintingSystem.ShowMarginsWarning = false;
                    GeneralFunctions.EmailReport(rep, attachfile, emailSubject);
                }
            }
            catch (Exception ex)
            {
                DocMessage.ShowException("Consignor report output", ex.Message);
            }
        }

        private void BtnEmail_Click(object sender, RoutedEventArgs e) { ClickButton("Email"); }
        private void BtnPreview_Click(object sender, RoutedEventArgs e) { ClickButton("Preview"); }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) { Close(); }
        private void BtnPrint_Click(object sender, RoutedEventArgs e) { ClickButton("Print"); }

        private void CmbConsignor_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DevExpress.Xpf.Editors.LookUpEditBase editor = sender as DevExpress.Xpf.Editors.LookUpEditBase;
            if (editor != null)
            {
                editor.IsPopupOpen = true;
                editor.ShowPopup();
                e.Handled = true;
            }
        }

        private void DtFrom_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DevExpress.Xpf.Editors.DateEdit editor = sender as DevExpress.Xpf.Editors.DateEdit;
            if (editor != null)
            {
                editor.IsPopupOpen = true;
                editor.ShowPopup();
                e.Handled = true;
            }
        }

        private void gen_PopupOpened(object sender, RoutedEventArgs e)
        {
            var editor = (DevExpress.Xpf.Grid.LookUp.LookUpEdit)sender;
            var grid = editor.GetGridControl();
            var view = (DevExpress.Xpf.Grid.TableView)grid.View;
            view.BestFitColumns();
        }
    }
}
