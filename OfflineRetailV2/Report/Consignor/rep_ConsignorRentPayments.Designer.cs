namespace OfflineRetailV2.Report.Consignor
{
    partial class repConsignorRentPayments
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

            this.hPosted = new DevExpress.XtraReports.UI.XRLabel();
            this.hDue = new DevExpress.XtraReports.UI.XRLabel();
            this.hMethod = new DevExpress.XtraReports.UI.XRLabel();
            this.hSpace = new DevExpress.XtraReports.UI.XRLabel();
            this.hNotes = new DevExpress.XtraReports.UI.XRLabel();
            this.hAmount = new DevExpress.XtraReports.UI.XRLabel();

            this.rPosted = new DevExpress.XtraReports.UI.XRLabel();
            this.rDue = new DevExpress.XtraReports.UI.XRLabel();
            this.rMethod = new DevExpress.XtraReports.UI.XRLabel();
            this.rSpace = new DevExpress.XtraReports.UI.XRLabel();
            this.rNotes = new DevExpress.XtraReports.UI.XRLabel();
            this.rAmount = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGroupTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupAmount = new DevExpress.XtraReports.UI.XRLabel();
            this.lblGrandTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandAmount = new DevExpress.XtraReports.UI.XRLabel();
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
            this.rTitle.Text = "Consignor Rent Payments";
            this.rTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rDate.LocationFloat = new DevExpress.Utils.PointFloat(0F, 68F);
            this.rDate.SizeF = new System.Drawing.SizeF(750F, 18F);
            this.rDate.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.rDate.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rReportHeaderCompany, this.rReportHeader, this.rTitle, this.rDate });

            this.GroupHeader1.HeightF = 48F;
            this.lblConsignor.LocationFloat = new DevExpress.Utils.PointFloat(0F, 2F);
            this.lblConsignor.SizeF = new System.Drawing.SizeF(80F, 18F);
            this.lblConsignor.Text = "Consignor:";
            this.lblConsignor.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            this.rConsignorCode.LocationFloat = new DevExpress.Utils.PointFloat(80F, 2F);
            this.rConsignorCode.SizeF = new System.Drawing.SizeF(100F, 18F);
            this.rConsignorCode.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            this.rConsignor.LocationFloat = new DevExpress.Utils.PointFloat(185F, 2F);
            this.rConsignor.SizeF = new System.Drawing.SizeF(350F, 18F);
            this.rConsignor.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);

            float y = 24F;
            float[] widths = { 80F, 80F, 70F, 150F, 220F, 90F };
            string[] headers = { "Posted", "Due Date", "Method", "Space", "Notes", "Amount" };
            DevExpress.XtraReports.UI.XRLabel[] hdrs = { hPosted, hDue, hMethod, hSpace, hNotes, hAmount };
            float x = 0F;
            for (int i = 0; i < headers.Length; i++)
            {
                hdrs[i].LocationFloat = new DevExpress.Utils.PointFloat(x, y);
                hdrs[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                hdrs[i].Text = headers[i];
                hdrs[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
                hdrs[i].Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                if (i == 5) hdrs[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }

            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblConsignor, this.rConsignorCode, this.rConsignor,
                this.hPosted, this.hDue, this.hMethod, this.hSpace, this.hNotes, this.hAmount });

            this.Detail.HeightF = 20F;
            DevExpress.XtraReports.UI.XRLabel[] details = { rPosted, rDue, rMethod, rSpace, rNotes, rAmount };
            x = 0F;
            for (int i = 0; i < details.Length; i++)
            {
                details[i].LocationFloat = new DevExpress.Utils.PointFloat(x, 0F);
                details[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                details[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F);
                if (i == 5) details[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }
            this.rNotes.WordWrap = false;
            this.rPosted.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Date_BeforePrint);
            this.rDue.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Date_BeforePrint);
            this.rAmount.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);

            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rPosted, this.rDue, this.rMethod, this.rSpace, this.rNotes, this.rAmount });

            float totalLeft = widths[0] + widths[1] + widths[2] + widths[3] + widths[4];
            this.GroupFooter1.HeightF = 24F;
            this.lblGroupTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 2F);
            this.lblGroupTotal.SizeF = new System.Drawing.SizeF(totalLeft, 18F);
            this.lblGroupTotal.Text = "Consignor Total";
            this.lblGroupTotal.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGroupTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            SetupSummaryLabel(this.rGroupAmount, totalLeft, widths[5], "Amount", DevExpress.XtraReports.UI.SummaryRunning.Group);
            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGroupTotal, this.rGroupAmount });

            this.ReportFooter.HeightF = 28F;
            this.lblGrandTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 4F);
            this.lblGrandTotal.SizeF = new System.Drawing.SizeF(totalLeft, 18F);
            this.lblGrandTotal.Text = "Grand Total";
            this.lblGrandTotal.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGrandTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            SetupSummaryLabel(this.rGrandAmount, totalLeft, widths[5], "Amount", DevExpress.XtraReports.UI.SummaryRunning.Report);
            this.rGrandAmount.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGrandTotal, this.rGrandAmount });

            this.PageFooter.HeightF = 20F;
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(550F, 0F);
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(200F, 18F);
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.PageFooter.Controls.Add(this.xrPageInfo1);

            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
                this.topMarginBand1, this.bottomMarginBand1, this.ReportHeader, this.GroupHeader1,
                this.Detail, this.GroupFooter1, this.ReportFooter, this.PageFooter });

            this.Version = "22.1";
            this.PageWidth = 850;
            this.PageHeight = 1100;
            this.Margins = new System.Drawing.Printing.Margins(40, 40, 30, 30);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
        }

        private void SetupSummaryLabel(DevExpress.XtraReports.UI.XRLabel lbl, float left, float width, string field,
            DevExpress.XtraReports.UI.SummaryRunning running)
        {
            lbl.LocationFloat = new DevExpress.Utils.PointFloat(left, 2F);
            lbl.SizeF = new System.Drawing.SizeF(width, 18F);
            lbl.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            lbl.DataBindings.Add("Text", null, field);
            lbl.Summary = new DevExpress.XtraReports.UI.XRSummary();
            lbl.Summary.Running = running;
            lbl.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum;
            lbl.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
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
        private DevExpress.XtraReports.UI.XRLabel hPosted;
        private DevExpress.XtraReports.UI.XRLabel hDue;
        private DevExpress.XtraReports.UI.XRLabel hMethod;
        private DevExpress.XtraReports.UI.XRLabel hSpace;
        private DevExpress.XtraReports.UI.XRLabel hNotes;
        private DevExpress.XtraReports.UI.XRLabel hAmount;
        public DevExpress.XtraReports.UI.XRLabel rPosted;
        public DevExpress.XtraReports.UI.XRLabel rDue;
        public DevExpress.XtraReports.UI.XRLabel rMethod;
        public DevExpress.XtraReports.UI.XRLabel rSpace;
        public DevExpress.XtraReports.UI.XRLabel rNotes;
        public DevExpress.XtraReports.UI.XRLabel rAmount;
        private DevExpress.XtraReports.UI.XRLabel lblGroupTotal;
        private DevExpress.XtraReports.UI.XRLabel rGroupAmount;
        private DevExpress.XtraReports.UI.XRLabel lblGrandTotal;
        private DevExpress.XtraReports.UI.XRLabel rGrandAmount;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    }
}
