/*
 USER CLASS : Report - Consignor Rent Payments (ledger EntryType R with space details)
 */
using System;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Native.Presenters;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.Report.Consignor
{
    public partial class repConsignorRentPayments : XtraReport
    {
        private int intDecimalPlace;

        public int DecimalPlace
        {
            get { return intDecimalPlace; }
            set { intDecimalPlace = value; }
        }

        public GroupField CreateGroupField(string groupFieldName)
        {
            GroupField groupField = new GroupField();
            groupField.FieldName = groupFieldName;
            return groupField;
        }

        public repConsignorRentPayments()
        {
            InitializeComponent();
        }

        protected override BandPresenter CreateBandPresenter()
        {
            var bandPresenter = base.CreateBandPresenter();
            return new BandPresenterWrapper(bandPresenter, Settings.SetCulture(), this);
        }

        private void FormatAmount(XRLabel lbl)
        {
            if (lbl == null || string.IsNullOrEmpty(lbl.Text)) return;
            double v;
            if (!double.TryParse(lbl.Text, out v)) return;
            lbl.Text = intDecimalPlace == 3 ? v.ToString("f3") : v.ToString("f");
        }

        private void Amount_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            FormatAmount(sender as XRLabel);
        }

        private void Date_BeforePrint(object sender, System.ComponentModel.CancelEventArgs e)
        {
            XRLabel lbl = sender as XRLabel;
            if (lbl == null || string.IsNullOrEmpty(lbl.Text)) return;
            DateTime dt;
            if (DateTime.TryParse(lbl.Text, out dt))
                lbl.Text = dt.ToString("d");
        }
    }
}
