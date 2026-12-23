namespace OfflineRetailV2.Report.Consignor
{
    partial class repConsignorPayout
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        private void InitializeComponent()
        {
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.GroupHeader1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.GroupFooter1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();

            this.rReportHeaderCompany = new DevExpress.XtraReports.UI.XRLabel();
            this.rReportHeader = new DevExpress.XtraReports.UI.XRLabel();
            this.rTitle = new DevExpress.XtraReports.UI.XRLabel();
            this.rDate = new DevExpress.XtraReports.UI.XRLabel();

            this.rConsignor = new DevExpress.XtraReports.UI.XRLabel();
            this.rConsignorCode = new DevExpress.XtraReports.UI.XRLabel();
            this.lblConsignor = new DevExpress.XtraReports.UI.XRLabel();

            this.hDate = new DevExpress.XtraReports.UI.XRLabel();
            this.hInvoice = new DevExpress.XtraReports.UI.XRLabel();
            this.hSKU = new DevExpress.XtraReports.UI.XRLabel();
            this.hDesc = new DevExpress.XtraReports.UI.XRLabel();
            this.hQty = new DevExpress.XtraReports.UI.XRLabel();
            this.hNet = new DevExpress.XtraReports.UI.XRLabel();
            this.hRate = new DevExpress.XtraReports.UI.XRLabel();
            this.hStore = new DevExpress.XtraReports.UI.XRLabel();
            this.hPayable = new DevExpress.XtraReports.UI.XRLabel();

            this.rTransDate = new DevExpress.XtraReports.UI.XRLabel();
            this.rInvoice = new DevExpress.XtraReports.UI.XRLabel();
            this.rSKU = new DevExpress.XtraReports.UI.XRLabel();
            this.rDesc = new DevExpress.XtraReports.UI.XRLabel();
            this.rQty = new DevExpress.XtraReports.UI.XRLabel();
            this.rNetSale = new DevExpress.XtraReports.UI.XRLabel();
            this.rCommRate = new DevExpress.XtraReports.UI.XRLabel();
            this.rStoreComm = new DevExpress.XtraReports.UI.XRLabel();
            this.rPayable = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGroupTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupNet = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupStore = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupPayable = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGrandTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandNet = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandStore = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandPayable = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();

            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();

            // Margins
            this.topMarginBand1.HeightF = 30F;
            this.bottomMarginBand1.HeightF = 30F;

            // Report Header
            this.ReportHeader.HeightF = 90F;
            this.rReportHeaderCompany.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.rReportHeaderCompany.SizeF = new System.Drawing.SizeF(750F, 20F);
            this.rReportHeaderCompany.Font = new DevExpress.Drawing.DXFont("Arial", 12F, DevExpress.Drawing.DXFontStyle.Bold);
            this.rReportHeaderCompany.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rReportHeader.LocationFloat = new DevExpress.Utils.PointFloat(0F, 22F);
            this.rReportHeader.SizeF = new System.Drawing.SizeF(750F, 18F);
            this.rReportHeader.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.rReportHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rTitle.LocationFloat = new DevExpress.Utils.PointFloat(0F, 45F);
            this.rTitle.SizeF = new System.Drawing.SizeF(750F, 20F);
            this.rTitle.Font = new DevExpress.Drawing.DXFont("Arial", 11F, DevExpress.Drawing.DXFontStyle.Bold);
            this.rTitle.Text = "Consignor Commission / Payout Report";
            this.rTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rDate.LocationFloat = new DevExpress.Utils.PointFloat(0F, 68F);
            this.rDate.SizeF = new System.Drawing.SizeF(750F, 18F);
            this.rDate.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.rDate.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rReportHeaderCompany, this.rReportHeader, this.rTitle, this.rDate });

            // Group Header
            this.GroupHeader1.HeightF = 48F;
            this.lblConsignor.LocationFloat = new DevExpress.Utils.PointFloat(0F, 2F);
            this.lblConsignor.SizeF = new System.Drawing.SizeF(80F, 18F);
            this.lblConsignor.Text = "Consignor:";
            this.lblConsignor.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            this.rConsignorCode.LocationFloat = new DevExpress.Utils.PointFloat(80F, 2F);
            this.rConsignorCode.SizeF = new System.Drawing.SizeF(100F, 18F);
            this.rConsignorCode.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            this.rConsignor.LocationFloat = new DevExpress.Utils.PointFloat(185F, 2F);
            this.rConsignor.SizeF = new System.Drawing.SizeF(300F, 18F);
            this.rConsignor.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            float y = 24F;
            float[] widths = { 70F, 60F, 70F, 145F, 40F, 70F, 55F, 70F, 70F };
            string[] headers = { "Date", "Invoice", "SKU", "Description", "Qty", "Net Sale", "Comm %", "Store Comm", "Payable" };
            DevExpress.XtraReports.UI.XRLabel[] hdrs = { hDate, hInvoice, hSKU, hDesc, hQty, hNet, hRate, hStore, hPayable };
            float x = 0F;
            for (int i = 0; i < headers.Length; i++)
            {
                hdrs[i].LocationFloat = new DevExpress.Utils.PointFloat(x, y);
                hdrs[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                hdrs[i].Text = headers[i];
                hdrs[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
                hdrs[i].Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                x += widths[i];
            }

            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblConsignor, this.rConsignorCode, this.rConsignor,
                this.hDate, this.hInvoice, this.hSKU, this.hDesc, this.hQty, this.hNet, this.hRate, this.hStore, this.hPayable });

            // Detail
            this.Detail.HeightF = 20F;
            DevExpress.XtraReports.UI.XRLabel[] details = { rTransDate, rInvoice, rSKU, rDesc, rQty, rNetSale, rCommRate, rStoreComm, rPayable };
            x = 0F;
            for (int i = 0; i < details.Length; i++)
            {
                details[i].LocationFloat = new DevExpress.Utils.PointFloat(x, 0F);
                details[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                details[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F);
                if (i >= 4) details[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }
            this.rNetSale.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.rNetSale_BeforePrint);
            this.rStoreComm.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.rStoreComm_BeforePrint);
            this.rPayable.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.rPayable_BeforePrint);

            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rTransDate, this.rInvoice, this.rSKU, this.rDesc, this.rQty, this.rNetSale, this.rCommRate, this.rStoreComm, this.rPayable });

            // Group Footer
            this.GroupFooter1.HeightF = 24F;
            this.lblGroupTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 2F);
            this.lblGroupTotal.SizeF = new System.Drawing.SizeF(385F, 18F);
            this.lblGroupTotal.Text = "Consignor Total";
            this.lblGroupTotal.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGroupTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            SetupSummaryLabel(this.rGroupNet, 385F, widths[5], "NetSale");
            SetupSummaryLabel(this.rGroupStore, 385F + widths[5] + widths[6], widths[7], "ConsignorCommissionAmount");
            SetupSummaryLabel(this.rGroupPayable, 385F + widths[5] + widths[6] + widths[7], widths[8], "ConsignorAmount");

            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGroupTotal, this.rGroupNet, this.rGroupStore, this.rGroupPayable });

            // Report Footer
            this.ReportFooter.HeightF = 28F;
            this.lblGrandTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 4F);
            this.lblGrandTotal.SizeF = new System.Drawing.SizeF(385F, 18F);
            this.lblGrandTotal.Text = "Grand Total";
            this.lblGrandTotal.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGrandTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            SetupSummaryLabel(this.rGrandNet, 385F, widths[5], "NetSale", DevExpress.XtraReports.UI.SummaryRunning.Report);
            SetupSummaryLabel(this.rGrandStore, 385F + widths[5] + widths[6], widths[7], "ConsignorCommissionAmount", DevExpress.XtraReports.UI.SummaryRunning.Report);
            SetupSummaryLabel(this.rGrandPayable, 385F + widths[5] + widths[6] + widths[7], widths[8], "ConsignorAmount", DevExpress.XtraReports.UI.SummaryRunning.Report);

            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGrandTotal, this.rGrandNet, this.rGrandStore, this.rGrandPayable });

            // Page footer
            this.PageFooter.HeightF = 20F;
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(550F, 0F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(200F, 18F);
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.PageFooter.Controls.Add(this.xrPageInfo1);

            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
                this.topMarginBand1, this.bottomMarginBand1, this.ReportHeader,
                this.GroupHeader1, this.Detail, this.GroupFooter1, this.ReportFooter, this.PageFooter });

            this.Version = "22.1";
            this.PageWidth = 850;
            this.PageHeight = 1100;
            this.Margins = new System.Drawing.Printing.Margins(40, 40, 30, 30);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
        }

        private void SetupSummaryLabel(DevExpress.XtraReports.UI.XRLabel lbl, float left, float width, string field,
            DevExpress.XtraReports.UI.SummaryRunning running = DevExpress.XtraReports.UI.SummaryRunning.Group)
        {
            lbl.LocationFloat = new DevExpress.Utils.PointFloat(left, 2F);
            lbl.SizeF = new System.Drawing.SizeF(width, 18F);
            lbl.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            lbl.DataBindings.Add("Text", null, field);
            lbl.Summary = new DevExpress.XtraReports.UI.XRSummary();
            lbl.Summary.Running = running;
            lbl.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum;
            lbl.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.rNetSale_BeforePrint);
        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand topMarginBand1;
        private DevExpress.XtraReports.UI.BottomMarginBand bottomMarginBand1;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        public DevExpress.XtraReports.UI.GroupHeaderBand GroupHeader1;
        private DevExpress.XtraReports.UI.GroupFooterBand GroupFooter1;
        private DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;

        public DevExpress.XtraReports.UI.XRLabel rReportHeaderCompany;
        public DevExpress.XtraReports.UI.XRLabel rReportHeader;
        public DevExpress.XtraReports.UI.XRLabel rTitle;
        public DevExpress.XtraReports.UI.XRLabel rDate;

        public DevExpress.XtraReports.UI.XRLabel rConsignor;
        public DevExpress.XtraReports.UI.XRLabel rConsignorCode;
        private DevExpress.XtraReports.UI.XRLabel lblConsignor;

        private DevExpress.XtraReports.UI.XRLabel hDate;
        private DevExpress.XtraReports.UI.XRLabel hInvoice;
        private DevExpress.XtraReports.UI.XRLabel hSKU;
        private DevExpress.XtraReports.UI.XRLabel hDesc;
        private DevExpress.XtraReports.UI.XRLabel hQty;
        private DevExpress.XtraReports.UI.XRLabel hNet;
        private DevExpress.XtraReports.UI.XRLabel hRate;
        private DevExpress.XtraReports.UI.XRLabel hStore;
        private DevExpress.XtraReports.UI.XRLabel hPayable;

        public DevExpress.XtraReports.UI.XRLabel rTransDate;
        public DevExpress.XtraReports.UI.XRLabel rInvoice;
        public DevExpress.XtraReports.UI.XRLabel rSKU;
        public DevExpress.XtraReports.UI.XRLabel rDesc;
        public DevExpress.XtraReports.UI.XRLabel rQty;
        public DevExpress.XtraReports.UI.XRLabel rNetSale;
        public DevExpress.XtraReports.UI.XRLabel rCommRate;
        public DevExpress.XtraReports.UI.XRLabel rStoreComm;
        public DevExpress.XtraReports.UI.XRLabel rPayable;

        private DevExpress.XtraReports.UI.XRLabel lblGroupTotal;
        public DevExpress.XtraReports.UI.XRLabel rGroupNet;
        public DevExpress.XtraReports.UI.XRLabel rGroupStore;
        public DevExpress.XtraReports.UI.XRLabel rGroupPayable;

        private DevExpress.XtraReports.UI.XRLabel lblGrandTotal;
        public DevExpress.XtraReports.UI.XRLabel rGrandNet;
        public DevExpress.XtraReports.UI.XRLabel rGrandStore;
        public DevExpress.XtraReports.UI.XRLabel rGrandPayable;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    }
}
