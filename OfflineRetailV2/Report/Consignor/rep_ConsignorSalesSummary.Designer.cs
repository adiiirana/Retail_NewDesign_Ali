namespace OfflineRetailV2.Report.Consignor
{
    partial class repConsignorSalesSummary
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
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();

            this.rReportHeaderCompany = new DevExpress.XtraReports.UI.XRLabel();
            this.rReportHeader = new DevExpress.XtraReports.UI.XRLabel();
            this.rTitle = new DevExpress.XtraReports.UI.XRLabel();
            this.rDate = new DevExpress.XtraReports.UI.XRLabel();

            this.hCode = new DevExpress.XtraReports.UI.XRLabel();
            this.hName = new DevExpress.XtraReports.UI.XRLabel();
            this.hLines = new DevExpress.XtraReports.UI.XRLabel();
            this.hNet = new DevExpress.XtraReports.UI.XRLabel();
            this.hStore = new DevExpress.XtraReports.UI.XRLabel();
            this.hPayable = new DevExpress.XtraReports.UI.XRLabel();

            this.rConsignorCode = new DevExpress.XtraReports.UI.XRLabel();
            this.rConsignorName = new DevExpress.XtraReports.UI.XRLabel();
            this.rSaleLines = new DevExpress.XtraReports.UI.XRLabel();
            this.rNetSales = new DevExpress.XtraReports.UI.XRLabel();
            this.rStoreCommission = new DevExpress.XtraReports.UI.XRLabel();
            this.rPayable = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGrandTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandLines = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandNet = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandStore = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandPayable = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();

            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();

            this.topMarginBand1.HeightF = 30F;
            this.bottomMarginBand1.HeightF = 30F;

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
            this.rTitle.Text = "Consignor Sales Summary";
            this.rTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rDate.LocationFloat = new DevExpress.Utils.PointFloat(0F, 68F);
            this.rDate.SizeF = new System.Drawing.SizeF(750F, 18F);
            this.rDate.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.rDate.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rReportHeaderCompany, this.rReportHeader, this.rTitle, this.rDate });

            float[] widths = { 100F, 220F, 70F, 100F, 110F, 110F };
            string[] headers = { "Code", "Consignor", "Lines", "Net Sales", "Store Commission", "Payable" };
            DevExpress.XtraReports.UI.XRLabel[] hdrs = { hCode, hName, hLines, hNet, hStore, hPayable };

            this.PageHeader.HeightF = 22F;
            float x = 0F;
            for (int i = 0; i < headers.Length; i++)
            {
                hdrs[i].LocationFloat = new DevExpress.Utils.PointFloat(x, 0F);
                hdrs[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                hdrs[i].Text = headers[i];
                hdrs[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
                hdrs[i].Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                x += widths[i];
            }
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.hCode, this.hName, this.hLines, this.hNet, this.hStore, this.hPayable });

            this.Detail.HeightF = 20F;
            DevExpress.XtraReports.UI.XRLabel[] details = { rConsignorCode, rConsignorName, rSaleLines, rNetSales, rStoreCommission, rPayable };
            x = 0F;
            for (int i = 0; i < details.Length; i++)
            {
                details[i].LocationFloat = new DevExpress.Utils.PointFloat(x, 0F);
                details[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                details[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F);
                if (i >= 2) details[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }
            this.rNetSales.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
            this.rStoreCommission.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
            this.rPayable.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);

            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rConsignorCode, this.rConsignorName, this.rSaleLines, this.rNetSales, this.rStoreCommission, this.rPayable });

            this.ReportFooter.HeightF = 28F;
            this.lblGrandTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 4F);
            this.lblGrandTotal.SizeF = new System.Drawing.SizeF(320F, 18F);
            this.lblGrandTotal.Text = "Grand Total";
            this.lblGrandTotal.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGrandTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            SetupSummary(this.rGrandLines, 320F, widths[2], "SaleLines");
            SetupSummary(this.rGrandNet, 320F + widths[2], widths[3], "NetSales");
            SetupSummary(this.rGrandStore, 320F + widths[2] + widths[3], widths[4], "StoreCommission");
            SetupSummary(this.rGrandPayable, 320F + widths[2] + widths[3] + widths[4], widths[5], "Payable");

            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGrandTotal, this.rGrandLines, this.rGrandNet, this.rGrandStore, this.rGrandPayable });

            this.PageFooter.HeightF = 20F;
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(550F, 0F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(200F, 18F);
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.PageFooter.Controls.Add(this.xrPageInfo1);

            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
                this.topMarginBand1, this.bottomMarginBand1, this.ReportHeader, this.PageHeader,
                this.Detail, this.ReportFooter, this.PageFooter });

            this.Version = "22.1";
            this.PageWidth = 850;
            this.PageHeight = 1100;
            this.Margins = new System.Drawing.Printing.Margins(40, 40, 30, 30);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
        }

        private void SetupSummary(DevExpress.XtraReports.UI.XRLabel lbl, float left, float width, string field)
        {
            lbl.LocationFloat = new DevExpress.Utils.PointFloat(left, 4F);
            lbl.SizeF = new System.Drawing.SizeF(width, 18F);
            lbl.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            lbl.Summary = new DevExpress.XtraReports.UI.XRSummary()
            {
                Running = DevExpress.XtraReports.UI.SummaryRunning.Report,
                Func = DevExpress.XtraReports.UI.SummaryFunc.Sum
            };
            lbl.DataBindings.Add("Text", null, field);
            lbl.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            lbl.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum;
            lbl.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand topMarginBand1;
        private DevExpress.XtraReports.UI.BottomMarginBand bottomMarginBand1;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;

        public DevExpress.XtraReports.UI.XRLabel rReportHeaderCompany;
        public DevExpress.XtraReports.UI.XRLabel rReportHeader;
        public DevExpress.XtraReports.UI.XRLabel rTitle;
        public DevExpress.XtraReports.UI.XRLabel rDate;

        private DevExpress.XtraReports.UI.XRLabel hCode;
        private DevExpress.XtraReports.UI.XRLabel hName;
        private DevExpress.XtraReports.UI.XRLabel hLines;
        private DevExpress.XtraReports.UI.XRLabel hNet;
        private DevExpress.XtraReports.UI.XRLabel hStore;
        private DevExpress.XtraReports.UI.XRLabel hPayable;

        public DevExpress.XtraReports.UI.XRLabel rConsignorCode;
        public DevExpress.XtraReports.UI.XRLabel rConsignorName;
        public DevExpress.XtraReports.UI.XRLabel rSaleLines;
        public DevExpress.XtraReports.UI.XRLabel rNetSales;
        public DevExpress.XtraReports.UI.XRLabel rStoreCommission;
        public DevExpress.XtraReports.UI.XRLabel rPayable;

        private DevExpress.XtraReports.UI.XRLabel lblGrandTotal;
        public DevExpress.XtraReports.UI.XRLabel rGrandLines;
        public DevExpress.XtraReports.UI.XRLabel rGrandNet;
        public DevExpress.XtraReports.UI.XRLabel rGrandStore;
        public DevExpress.XtraReports.UI.XRLabel rGrandPayable;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    }
}
