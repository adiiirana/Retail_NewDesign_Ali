using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using DevExpress.Xpf.Grid;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Makes a paged list fit its place without scroll bars: the main columns are always shown, the other ones
    /// only when their values fit in full (they come back on a wider screen), and the rows are as high as the
    /// page allows. A very long name goes on a second line instead of ending in dots.
    /// </summary>
    public class NdTableFit
    {
        private const double RowMin = 34, RowMax = 48, CellSpace = 30, HeaderSpace = 34, HeaderHeight = 46, Side = 1, LongestName = 250, NameSpace = 21;
        private readonly GridControl _grid;
        private readonly TableView _view;
        private readonly string[] _main;
        private readonly string _long;
        private readonly Dictionary<GridColumn, int> _hidden = new Dictionary<GridColumn, int>();     // hidden here -> its place
        private readonly Dictionary<GridColumn, double> _usual = new Dictionary<GridColumn, double>();
        private bool _queued;

        /// <summary>Rows per page; set by the pager. 0 = no pages, all rows.</summary>
        internal int PerPage = 10;

        // Lists with more columns than a small screen holds: the ones that stay, in the order they matter, and the long one ("" = none).
        // Any other list keeps its first three.
        private static readonly Dictionary<string, KeyValuePair<string, string>> Lists = new Dictionary<string, KeyValuePair<string, string>>
        {
            { "frmProductBrwUC", List("SKU,ProductName,PriceA,QtyOnHand", "ProductName") },
            { "frm_CustomerBrwUC", List("CustomerID,FirstName,LastName,WorkPhone", "Company") },
            { "frm_POBrwUC", List("OrderNo,VendorName,NetAmount,OrderDate", "VendorName") },
            { "frm_ReceivingBrwUC", List("BatchID,PurchaseOrder,InvoiceTotal,ReceiveDate", "") },
            { "frm_JournalBrwUC", List("SKU,TranType,Qty,DocDate,StockOnHand", "") },
            { "frm_POSLayawayBrwUC", List("LayawayNo,Description,Balance,Deposit,DateDue", "Description") },
            { "frm_UnpaidInvoicesBrwUC", List("InvoiceID,Customer,AmountDue,PaymentStatus,Total", "Customer") },
            { "frm_ServiceBrwUC", List("SKU,ProductName,PriceA,MinimumServiceTime", "ProductName") },
            { "frm_Mix_n_MatchBrwUC", List("DiscountName,Discount,DiscountStatus,DiscountType", "DiscountName") },
            { "frm_ConsignorBrwUC", List("ConsignorID,Name,Phone,IsActive", "Name") },
            { "frm_ImportCustomerBrwUC", List("CustomerID,FirstName,LastName,WorkPhone", "Company") },
            { "frm_VendorBrwUC", List("VendorID,Name,Phone,Contact", "Name") },
            { "frm_EmployeeBrwUC", List("EmployeeID,FirstName,LastName,Phone1", "") },
            { "frm_TransferBrwUC", List("TransferNo,ToStore,TransferDate,TotalCost,Status", "ToStore") },
            { "frm_TagBrwUC", List("TagID,ItemName,ItemPrice,ItemQty", "ItemName") },
            { "frm_StocktakeBrwUC", List("DocNo,DocDate,StkStatus", "DocComment") }
        };
        private static readonly string[] LongNames = { "Description", "Desc", "Name", "Comment" };

        private static KeyValuePair<string, string> List(string main, string longField) { return new KeyValuePair<string, string>(main, longField); }

        /// <summary>The fitting for one of the admin lists.</summary>
        public static NdTableFit For(UserControl uc, GridControl grid)
        {
            if (!(grid.View is TableView)) return null;
            KeyValuePair<string, string> k;
            if (Lists.TryGetValue(uc.GetType().Name, out k)) return new NdTableFit(grid, k.Key.Split(','), k.Value);
            return Other(grid);
        }

        /// <summary>A second table on the page, without a pager: fits again whenever it gets new rows.</summary>
        public static void AttachPlain(GridControl grid)
        {
            if (!(grid.View is TableView)) return;
            NdTableFit fit = Other(grid);
            fit.PerPage = 0;
            grid.ItemsSourceChanged += (s, e) => fit.Queue();
            fit.Queue();
        }

        private static NdTableFit Other(GridControl grid)
        {
            List<GridColumn> shown = grid.Columns.Where(c => c.Visible && c.Name != "colNdActions").OrderBy(c => c.VisibleIndex).ToList();
            GridColumn name = LongNames.Select(n => shown.FirstOrDefault(c => c.FieldName.EndsWith(n, StringComparison.OrdinalIgnoreCase) && c.EditSettings == null && c.CellTemplate == null)).FirstOrDefault(c => c != null);
            return new NdTableFit(grid, shown.Take(3).Select(c => c.FieldName).ToArray(), name == null ? "" : name.FieldName);
        }

        /// <param name="main">fields that stay, the most important first</param>
        /// <param name="longField">the one that takes the free space, and wraps when it is still too long</param>
        public NdTableFit(GridControl grid, string[] main, string longField)
        {
            _grid = grid;
            _view = (TableView)grid.View;
            _main = main;
            _long = longField;
            GridColumn name = longField == "" ? null : grid.Columns[longField];
            if (name != null)
                name.CellTemplate = (DataTemplate)XamlReader.Parse(
                    "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Border Padding=\"15,0,6,0\">" +
                    "<TextBlock Text=\"{Binding Value}\" TextWrapping=\"Wrap\" VerticalAlignment=\"Center\" FontFamily=\"Segoe UI\" FontSize=\"14\" Foreground=\"#1F2937\"/></Border></DataTemplate>");
            if (_view.CellTemplate == null)
                _view.CellTemplate = (DataTemplate)XamlReader.Parse(      // values start under their heading
                    "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:dxe=\"http://schemas.devexpress.com/winfx/2008/xaml/editors\">" +
                    "<Border Padding=\"10,0,0,0\"><dxe:InplaceBaseEdit x:Name=\"PART_Editor\"/></Border></DataTemplate>");
            // the whole row is selected, no grey cell in it (a list that is edited in its cells keeps them)
            if (!grid.Columns.Any(c => c.AllowEditing == DevExpress.Utils.DefaultBoolean.True)) _view.NavigationStyle = GridViewNavigationStyle.Row;
            grid.SizeChanged += (s, e) => Queue();
        }

        private void Queue()
        {
            if (_queued) return;
            _queued = true;
            _grid.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => { _queued = false; Fit(); }));
        }

        /// <summary>
        /// Usual width of each column, from rows spread over the whole list: decides which columns are shown, so
        /// they do not come and go from page to page. Called while the grid shows every row.
        /// </summary>
        internal void Sample(int total)
        {
            _usual.Clear();
            int step = Math.Max(1, total / 150);
            foreach (GridColumn c in Columns())
            {
                List<double> w = new List<double>();
                for (int h = 0; h < total; h += step) w.Add(TextWidth(_grid.GetCellDisplayText(h, c), 14, FontWeights.Normal));
                w.Sort();
                _usual[c] = w.Count == 0 ? 0 : w[(int)((w.Count - 1) * 0.97)] + CellSpace;
            }
        }

        internal void Fit()
        {
            if (!_grid.IsVisible || _grid.ActualWidth < 200 || _grid.ActualHeight < 100) return;

            NdFormTable.RemoveRowsPadding(_grid);
            double room = _grid.ActualHeight - HeaderHeight;
            bool scroll = _grid.GroupCount > 0 || !Arrange(false, room);     // a grouped list has no pages
            if (scroll) Arrange(true, room);
            _view.VerticalScrollbarVisibility = scroll ? ScrollBarVisibility.Auto : ScrollBarVisibility.Hidden;
        }

        // columns, then the row height; false when the page is higher than its place
        private bool Arrange(bool scroll, double room)
        {
            double free = _grid.ActualWidth - Side - (scroll ? 14 : 0);
            foreach (GridColumn c in _grid.Columns)
                if (c.Name == "colNdActions" && c.Visible) free -= c.ActualWidth > 0 ? c.ActualWidth : 106;

            if (_view.ShowCheckBoxSelectorColumn) free -= _view.CheckBoxSelectorColumnWidth;
            int rows = _grid.VisibleRowCount;
            if (_grid.GroupCount > 0)
            {
                rows = 0;
                while (rows < 150 && _grid.IsValidRowHandle(rows)) rows++;
            }
            else if (PerPage > 0) rows = Math.Min(rows, PerPage);
            List<GridColumn> all = Columns(), show = new List<GridColumn>();
            Dictionary<GridColumn, double> need = new Dictionary<GridColumn, double>();
            foreach (GridColumn c in all)
            {
                double w = TextWidth(Convert.ToString(c.HeaderCaption), 13, FontWeights.SemiBold) + HeaderSpace, usual;
                for (int h = 0; h < rows; h++) w = Math.Max(w, TextWidth(_grid.GetCellDisplayText(h, c), 14, FontWeights.Normal) + CellSpace);
                if (_usual.TryGetValue(c, out usual)) w = Math.Max(w, usual);
                need[c] = Math.Ceiling(c.FieldName == _long ? Math.Min(w, LongestName) : w);
            }
            double used = 0;
            foreach (GridColumn c in all.Where(IsMain).OrderBy(c => Array.IndexOf(_main, c.FieldName))) { show.Add(c); used += need[c]; }
            // too narrow even for the main ones: the last of them go (the long name can wrap)
            while (show.Count > 2 && used - show.Where(c => c.FieldName == _long).Sum(c => Math.Max(0, need[c] - 120)) > free)
            {
                GridColumn last = show.Last(c => c.FieldName != _long);
                show.Remove(last);
                used -= need[last];
            }
            foreach (GridColumn c in all.Where(c => !IsMain(c)))
            {
                if (used + need[c] > free) break;
                show.Add(c);
                used += need[c];
            }

            _view.BeginInit();
            try
            {
                foreach (GridColumn c in all)
                {
                    bool on = show.Contains(c);
                    int place;
                    if (!on && c.Visible) { _hidden[c] = c.VisibleIndex; c.Visible = false; }
                    else if (on && _hidden.TryGetValue(c, out place)) { _hidden.Remove(c); c.Visible = true; c.VisibleIndex = place; }
                }
                // free space: first to the long name, the rest shared out
                double left = free - used;
                GridColumn name = show.FirstOrDefault(c => c.FieldName == _long);
                if (name != null)
                {
                    double extra = left < 0 ? left : Math.Min(left, Math.Max(0, LongestName - need[name]) + 60);
                    need[name] = extra < 0 ? Math.Max(120, need[name] + extra) : need[name] + extra;
                    left -= extra;
                }
                foreach (GridColumn c in show)
                {
                    c.MinWidth = 40;
                    need[c] = Math.Floor(need[c] + Math.Max(0, left) / show.Count);
                }
                if (name != null && left >= 0) need[name] += Math.Max(0, Math.Floor(free - show.Sum(c => need[c])));     // rounding
                foreach (GridColumn c in show) c.Width = new GridColumnWidth(need[c]);
            }
            finally
            {
                _view.EndInit();
            }

            // height: names on two or more lines first, the other rows share the rest
            GridColumn longOne = show.FirstOrDefault(c => c.FieldName == _long);
            List<double> tall = new List<double>();
            for (int h = 0; longOne != null && h < rows; h++)
            {
                double t = TextHeight(_grid.GetCellDisplayText(h, longOne), longOne.Width.Value - NameSpace);
                if (t > 24) tall.Add(t + 3);
            }
            // the highest row with which the whole page still fits; every row is at least that high
            int count = PerPage > 0 ? PerPage : Math.Max(rows, 1);
            double row = RowMax;
            while (row > RowMin && Height(row, count, tall) > room) row--;
            _view.RowMinHeight = scroll ? (room < 250 ? 40 : RowMax) : row;
            return Height(row, count, tall) <= room;
        }

        private static double Height(double row, int count, List<double> tall)
        {
            return (count - tall.Count) * row + tall.Sum(t => Math.Max(t, row));
        }

        private bool IsMain(GridColumn c) { return _main.Contains(c.FieldName); }

        // columns the list wants to show, in order, with the ones hidden here at their own place
        private List<GridColumn> Columns()
        {
            return _grid.Columns.Where(c => c.Name != "colNdActions" && c.GroupIndex < 0 && (c.Visible || _hidden.ContainsKey(c)))
                .OrderBy(c => c.Visible ? c.VisibleIndex : _hidden[c]).ToList();
        }

        private double TextWidth(string text, double size, FontWeight weight)
        {
            return string.IsNullOrEmpty(text) ? 0 : Measure(text, size, weight).WidthIncludingTrailingWhitespace;
        }

        private double TextHeight(string text, double width)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            FormattedText f = Measure(text, 14, FontWeights.Normal);
            f.MaxTextWidth = Math.Max(20, width - 1);
            return f.Height;
        }

        private FormattedText Measure(string text, double size, FontWeight weight)
        {
            return new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, weight, FontStretches.Normal), size, Brushes.Black,
                VisualTreeHelper.GetDpi(_grid).PixelsPerDip);
        }
    }
}
