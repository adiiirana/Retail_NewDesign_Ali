namespace OfflineRetailV2.Report.Consignor
{
    partial class repConsignorStatement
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
            this.hType = new DevExpress.XtraReports.UI.XRLabel();
            this.hRef = new DevExpress.XtraReports.UI.XRLabel();
            this.hDesc = new DevExpress.XtraReports.UI.XRLabel();
            this.hSale = new DevExpress.XtraReports.UI.XRLabel();
            this.hRent = new DevExpress.XtraReports.UI.XRLabel();
            this.hPayout = new DevExpress.XtraReports.UI.XRLabel();
            this.hBalance = new DevExpress.XtraReports.UI.XRLabel();

            this.rEntryDate = new DevExpress.XtraReports.UI.XRLabel();
            this.rType = new DevExpress.XtraReports.UI.XRLabel();
            this.rRef = new DevExpress.XtraReports.UI.XRLabel();
            this.rDesc = new DevExpress.XtraReports.UI.XRLabel();
            this.rSale = new DevExpress.XtraReports.UI.XRLabel();
            this.rRent = new DevExpress.XtraReports.UI.XRLabel();
            this.rPayout = new DevExpress.XtraReports.UI.XRLabel();
            this.rBalance = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGroupTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupSale = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupRent = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupPayout = new DevExpress.XtraReports.UI.XRLabel();
            this.lblClosing = new DevExpress.XtraReports.UI.XRLabel();
            this.rGroupClosing = new DevExpress.XtraReports.UI.XRLabel();

            this.lblGrandTotal = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandSale = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandRent = new DevExpress.XtraReports.UI.XRLabel();
            this.rGrandPayout = new DevExpress.XtraReports.UI.XRLabel();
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
            this.rTitle.Text = "Consignor Statement";
            this.rTitle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.rDate.LocationFloat = new DevExpress.Utils.PointFloat(0F, 68F);
            this.rDate.SizeF = new System.Drawing.SizeF(750F, 18F);
            this.rDate.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.rDate.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;

            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rReportHeaderCompany, this.rReportHeader, this.rTitle, this.rDate });

            // Group Header (one block per consignor)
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
            float[] widths = { 62F, 78F, 52F, 198F, 80F, 80F, 80F, 90F };
            string[] headers = { "Date", "Type", "Ref", "Description", "Sales (S)", "Rent (R)", "Payout (P)", "Payable" };
            DevExpress.XtraReports.UI.XRLabel[] hdrs = { hDate, hType, hRef, hDesc, hSale, hRent, hPayout, hBalance };
            float x = 0F;
            for (int i = 0; i < headers.Length; i++)
            {
                hdrs[i].LocationFloat = new DevExpress.Utils.PointFloat(x, y);
                hdrs[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                hdrs[i].Text = headers[i];
                hdrs[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
                hdrs[i].Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
                if (i >= 4) hdrs[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }

            this.GroupHeader1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblConsignor, this.rConsignorCode, this.rConsignor,
                this.hDate, this.hType, this.hRef, this.hDesc, this.hSale, this.hRent, this.hPayout, this.hBalance });

            // Detail
            this.Detail.HeightF = 20F;
            DevExpress.XtraReports.UI.XRLabel[] details = { rEntryDate, rType, rRef, rDesc, rSale, rRent, rPayout, rBalance };
            x = 0F;
            for (int i = 0; i < details.Length; i++)
            {
                details[i].LocationFloat = new DevExpress.Utils.PointFloat(x, 0F);
                details[i].SizeF = new System.Drawing.SizeF(widths[i], 18F);
                details[i].Font = new DevExpress.Drawing.DXFont("Arial", 8F);
                if (i >= 4) details[i].TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
                x += widths[i];
            }
            this.rDesc.WordWrap = false;
            this.rSale.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
            this.rRent.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
            this.rPayout.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);
            this.rBalance.BeforePrint += new DevExpress.XtraReports.UI.BeforePrintEventHandler(this.Amount_BeforePrint);

            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.rEntryDate, this.rType, this.rRef, this.rDesc, this.rSale, this.rRent, this.rPayout, this.rBalance });

            // Group Footer: totals + closing payable
            float totalLeft = widths[0] + widths[1] + widths[2] + widths[3];
            this.GroupFooter1.HeightF = 46F;
            this.lblGroupTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 2F);
            this.lblGroupTotal.SizeF = new System.Drawing.SizeF(totalLeft, 18F);
            this.lblGroupTotal.Text = "Consignor Total";
            this.lblGroupTotal.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGroupTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            SetupSummaryLabel(this.rGroupSale, totalLeft, widths[4], "SaleAmount", 2F,
                DevExpress.XtraReports.UI.SummaryRunning.Group, DevExpress.XtraReports.UI.SummaryFunc.Sum);
            SetupSummaryLabel(this.rGroupRent, totalLeft + widths[4], widths[5], "RentAmount", 2F,
                DevExpress.XtraReports.UI.SummaryRunning.Group, DevExpress.XtraReports.UI.SummaryFunc.Sum);
            SetupSummaryLabel(this.rGroupPayout, totalLeft + widths[4] + widths[5], widths[6], "PayoutAmount", 2F,
                DevExpress.XtraReports.UI.SummaryRunning.Group, DevExpress.XtraReports.UI.SummaryFunc.Sum);

            this.lblClosing.LocationFloat = new DevExpress.Utils.PointFloat(0F, 24F);
            this.lblClosing.SizeF = new System.Drawing.SizeF(totalLeft + widths[4] + widths[5] + widths[6], 18F);
            this.lblClosing.Text = "Closing payable to consignor (negative = consignor owes shop)";
            this.lblClosing.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblClosing.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            // ClosingBalance is identical on every row of a consignor, so Max returns it
            SetupSummaryLabel(this.rGroupClosing, totalLeft + widths[4] + widths[5] + widths[6], widths[7], "ClosingBalance", 24F,
                DevExpress.XtraReports.UI.SummaryRunning.Group, DevExpress.XtraReports.UI.SummaryFunc.Max);

            this.GroupFooter1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGroupTotal, this.rGroupSale, this.rGroupRent, this.rGroupPayout, this.lblClosing, this.rGroupClosing });

            // Report Footer
            this.ReportFooter.HeightF = 28F;
            this.lblGrandTotal.LocationFloat = new DevExpress.Utils.PointFloat(0F, 4F);
            this.lblGrandTotal.SizeF = new System.Drawing.SizeF(totalLeft, 18F);
            this.lblGrandTotal.Text = "Grand Total";
            this.lblGrandTotal.Font = new DevExpress.Drawing.DXFont("Arial", 9F, DevExpress.Drawing.DXFontStyle.Bold);
            this.lblGrandTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;

            SetupSummaryLabel(this.rGrandSale, totalLeft, widths[4], "SaleAmount", 4F,
                DevExpress.XtraReports.UI.SummaryRunning.Report, DevExpress.XtraReports.UI.SummaryFunc.Sum);
            SetupSummaryLabel(this.rGrandRent, totalLeft + widths[4], widths[5], "RentAmount", 4F,
                DevExpress.XtraReports.UI.SummaryRunning.Report, DevExpress.XtraReports.UI.SummaryFunc.Sum);
            SetupSummaryLabel(this.rGrandPayout, totalLeft + widths[4] + widths[5], widths[6], "PayoutAmount", 4F,
                DevExpress.XtraReports.UI.SummaryRunning.Report, DevExpress.XtraReports.UI.SummaryFunc.Sum);

            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
                this.lblGrandTotal, this.rGrandSale, this.rGrandRent, this.rGrandPayout });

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

        private void SetupSummaryLabel(DevExpress.XtraReports.UI.XRLabel lbl, float left, float width, string field, float top,
            DevExpress.XtraReports.UI.SummaryRunning running, DevExpress.XtraReports.UI.SummaryFunc func)
        {
            lbl.LocationFloat = new DevExpress.Utils.PointFloat(left, top);
            lbl.SizeF = new System.Drawing.SizeF(width, 18F);
            lbl.Font = new DevExpress.Drawing.DXFont("Arial", 8F, DevExpress.Drawing.DXFontStyle.Bold);
            lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            lbl.DataBindings.Add("Text", null, field);
            lbl.Summary = new DevExpress.XtraReports.UI.XRSummary();
            lbl.Summary.Running = running;
            lbl.Summary.Func = func;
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

        private DevExpress.XtraReports.UI.XRLabel hDate;
        private DevExpress.XtraReports.UI.XRLabel hType;
        private DevExpress.XtraReports.UI.XRLabel hRef;
        private DevExpress.XtraReports.UI.XRLabel hDesc;
        private DevExpress.XtraReports.UI.XRLabel hSale;
        private DevExpress.XtraReports.UI.XRLabel hRent;
        private DevExpress.XtraReports.UI.XRLabel hPayout;
        private DevExpress.XtraReports.UI.XRLabel hBalance;

        public DevExpress.XtraReports.UI.XRLabel rEntryDate;
        public DevExpress.XtraReports.UI.XRLabel rType;
        public DevExpress.XtraReports.UI.XRLabel rRef;
        public DevExpress.XtraReports.UI.XRLabel rDesc;
        public DevExpress.XtraReports.UI.XRLabel rSale;
        public DevExpress.XtraReports.UI.XRLabel rRent;
        public DevExpress.XtraReports.UI.XRLabel rPayout;
        public DevExpress.XtraReports.UI.XRLabel rBalance;

        private DevExpress.XtraReports.UI.XRLabel lblGroupTotal;
        public DevExpress.XtraReports.UI.XRLabel rGroupSale;
        public DevExpress.XtraReports.UI.XRLabel rGroupRent;
        public DevExpress.XtraReports.UI.XRLabel rGroupPayout;
        private DevExpress.XtraReports.UI.XRLabel lblClosing;
        public DevExpress.XtraReports.UI.XRLabel rGroupClosing;

        private DevExpress.XtraReports.UI.XRLabel lblGrandTotal;
        public DevExpress.XtraReports.UI.XRLabel rGrandSale;
        public DevExpress.XtraReports.UI.XRLabel rGrandRent;
        public DevExpress.XtraReports.UI.XRLabel rGrandPayout;
        private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo1;
    }
}
