using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using DevExpress.Xpf.Editors;
using OfflineRetailV2.Data;
using Figures = PosDataObject.Dashboard;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// New design (admin side): the Overview, Sales and Operations dashboards. One page, three views
    /// (ShowView); figures come from PosDataObject.Dashboard on a background thread, read only.
    /// Icons and fonts come from frm_MainAdmin's resources, so the page must sit inside frm_MainAdmin.
    /// </summary>
    public class NdDashboardPage : UserControl
    {
        public const string Overview = "Overview", Sales = "Sales", Operations = "Operations";
        private const string Custom = "Custom dates";
        private const int AttendancePageSize = 8;

        private static readonly FontFamily Font = new FontFamily("Segoe UI");
        private static readonly Brush Navy = Hex("#082F75"), Ink = Hex("#111827"), Body = Hex("#374151"), Muted = Hex("#5B6474"),
            Line = Hex("#E2E6EE"), Tint = Hex("#EAF2FD"), Band = Hex("#E7EDF6");

        /// <summary>Opens a back-office page by its menu name; null when the user may not open it.</summary>
        public Func<string, Action> PageOpener;

        private string _view = Overview, _period = "Last 7 days";
        private DateTime _from = DateTime.Today.AddDays(-6), _to = DateTime.Today;
        private int _load;                 // number of the latest request: older answers are dropped
        private bool _settingDates, _hoursAsTable, _attendanceAll;
        private int _attendancePage;

        private readonly Grid _header = new Grid { Margin = new Thickness(0, 0, 0, 16) };
        private readonly StackPanel _titles = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left };
        private readonly StackPanel _filter = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        private readonly StackPanel _content = new StackPanel();
        private ComboBoxEdit _cmbPeriod;
        private DateEdit _dtFrom, _dtTo;
        private TextBlock _range;
        private Border _boxFrom, _boxTo;
        private UniformGrid2 _cards;

        public NdDashboardPage()
        {
            Focusable = false;
            StackPanel root = new StackPanel { Margin = new Thickness(0, 0, 10, 10) };
            _header.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _header.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _header.Children.Add(_titles);
            _header.Children.Add(_filter);
            root.Children.Add(_header);
            root.Children.Add(_content);
            Content = new ScrollViewer
            {
                Content = root, Focusable = false,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            _header.SizeChanged += (s, e) => PlaceFilter();
        }

        public void ShowView(string view)
        {
            _view = view;
            _hoursAsTable = false;
            _attendanceAll = false;
            _attendancePage = 0;
            BuildHeader();
            ((ScrollViewer)Content).ScrollToTop();
            Load();
        }

        // ---------------- title + period ----------------
        private void BuildHeader()
        {
            _titles.Children.Clear();
            string title = _view, sub = "Track revenue, orders and product performance.";
            if (_view == Overview)
            {
                int h = DateTime.Now.Hour;
                string name = SystemVariables.CurrentUserID > 0 ? (SystemVariables.CurrentUserName ?? "").Trim() : "";
                title = (h < 12 ? "Good morning, " : h < 18 ? "Good afternoon, " : "Good evening, ") + (name.Length > 0 ? name : "store owner");
                sub = "Here's how your business is performing.";
            }
            else if (_view == Operations) sub = "Monitor voids, cancellations, invoices and staff attendance.";
            TextBlock t = Text(title, 25, Ink, FontWeights.SemiBold);
            t.TextTrimming = TextTrimming.CharacterEllipsis;
            _titles.Children.Add(t);
            TextBlock st = Text(sub, 14, Muted);
            st.Margin = new Thickness(0, 2, 0, 0);
            _titles.Children.Add(st);

            if (_cmbPeriod == null) BuildFilter();
            SyncFilter();
        }

        private void BuildFilter()
        {
            _dtFrom = DateBox();
            _dtTo = DateBox();
            _range = Text("", 13.5, Body, FontWeights.SemiBold);
            _range.VerticalAlignment = VerticalAlignment.Center;
            _range.Margin = new Thickness(0, 0, 12, 0);
            _cmbPeriod = new ComboBoxEdit { Width = 150, Height = 38, IsTextEditable = false, FontFamily = Font, FontSize = 13.5, VerticalContentAlignment = VerticalAlignment.Center };
            foreach (string p in new[] { "Today", "Yesterday", "Last 7 days", "Last 30 days", "This month", "Last month", "This year", Custom }) _cmbPeriod.Items.Add(p);
            _cmbPeriod.EditValueChanged += (s, e) =>
            {
                if (_settingDates || _cmbPeriod.EditValue == null) return;
                _period = _cmbPeriod.EditValue.ToString();
                PeriodDates(_period, DateTime.Today, ref _from, ref _to);
                SyncFilter();
                if (_period != Custom) Load();
            };
            EditValueChangedEventHandler dates = (s, e) =>
            {
                if (_settingDates || !(_dtFrom.EditValue is DateTime) || !(_dtTo.EditValue is DateTime)) return;
                DateTime a = _dtFrom.DateTime.Date, b = _dtTo.DateTime.Date;
                _from = a < b ? a : b;
                _to = a < b ? b : a;
                Load();
            };
            _dtFrom.EditValueChanged += dates;
            _dtTo.EditValueChanged += dates;
            _filter.Children.Add(_range);
            _filter.Children.Add(_boxFrom = Boxed(_dtFrom));
            _filter.Children.Add(_boxTo = Boxed(_dtTo));
            _filter.Children.Add(Boxed(_cmbPeriod));
        }

        // the editor in a rounded white frame, like the other fields of the back office
        private static Border Boxed(BaseEdit edit)
        {
            edit.ShowBorder = false;
            edit.Background = Brushes.Transparent;
            edit.Foreground = Ink;
            Border b = new Border { Background = Brushes.White, BorderBrush = Hex("#C9D3E3"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(6, 0, 2, 0), Margin = edit.Margin, Child = edit };
            edit.Margin = new Thickness(0);
            return b;
        }

        private static DateEdit DateBox()
        {
            return new DateEdit
            {
                Width = 128, Height = 38, Margin = new Thickness(0, 0, 8, 0), FontFamily = Font, FontSize = 13.5,
                Mask = "dd MMM yyyy", MaskUseAsDisplayFormat = true, VerticalContentAlignment = VerticalAlignment.Center
            };
        }

        /// <summary>First and last day of a named period; a custom period keeps the dates it is given.</summary>
        public static void PeriodDates(string period, DateTime today, ref DateTime from, ref DateTime to)
        {
            DateTime month = new DateTime(today.Year, today.Month, 1);
            switch (period)
            {
                case "Today": from = to = today; break;
                case "Yesterday": from = to = today.AddDays(-1); break;
                case "Last 7 days": from = today.AddDays(-6); to = today; break;
                case "Last 30 days": from = today.AddDays(-29); to = today; break;
                case "This month": from = month; to = today; break;
                case "Last month": from = month.AddMonths(-1); to = month.AddDays(-1); break;
                case "This year": from = new DateTime(today.Year, 1, 1); to = today; break;
            }
        }

        private void SyncFilter()
        {
            // a named period follows the calendar (the till can stay open overnight)
            PeriodDates(_period, DateTime.Today, ref _from, ref _to);
            _settingDates = true;
            _cmbPeriod.EditValue = _period;
            _dtFrom.EditValue = _from;
            _dtTo.EditValue = _to;
            _settingDates = false;
            bool custom = _period == Custom;
            _boxFrom.Visibility = _boxTo.Visibility = custom ? Visibility.Visible : Visibility.Collapsed;
            _range.Visibility = custom ? Visibility.Collapsed : Visibility.Visible;
            _range.Text = _from == _to ? Day(_from) : Day(_from) + " - " + Day(_to);
            PlaceFilter();
        }

        // period beside the title when both fit, otherwise on the row below
        private void PlaceFilter()
        {
            Size any = new Size(double.PositiveInfinity, double.PositiveInfinity);
            _titles.Measure(any);
            _filter.Measure(any);
            double w = _header.ActualWidth;
            bool below = w > 0 && _titles.DesiredSize.Width + _filter.DesiredSize.Width + 16 > w;
            Grid.SetRow(_filter, below ? 1 : 0);
            _filter.Margin = new Thickness(0, below ? 12 : 0, 0, 0);
            _filter.HorizontalAlignment = below ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            _titles.InvalidateMeasure();
            _filter.InvalidateMeasure();
        }

        // ---------------- loading ----------------
        private void Load()
        {
            int ticket = ++_load;
            string view = _view, cs = SystemVariables.ConnectionString;
            DateTime from = _from, to = _to;
            bool inclusive = Settings.TaxInclusive == "Y";
            Message("Loading...", null);
            Task.Run(() =>
            {
                object result = null;
                try
                {
                    Figures data = new Figures(cs, inclusive);
                    result = view == Operations ? (object)data.FetchOperations(from, to) : data.FetchSales(from, to);
                }
                catch (Exception) { } // shown below as "could not be loaded"
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (ticket != _load) return; // another view or period was asked for meanwhile
                    if (result == null) Message("The figures could not be loaded. Check the database connection and try again.", Load);
                    else Render(result);
                }));
            });
        }

        /// <summary>Draws the figures of the current view (SalesFigures, or OperationsFigures for Operations).</summary>
        public void Render(object figures)
        {
            _content.Children.Clear();
            Figures.OperationsFigures ops = figures as Figures.OperationsFigures;
            if (ops != null) RenderOperations(ops);
            else if (_view == Sales) RenderSales((Figures.SalesFigures)figures);
            else RenderOverview((Figures.SalesFigures)figures);
        }

        private void Message(string text, Action retry)
        {
            _content.Children.Clear();
            StackPanel sp = new StackPanel { Margin = new Thickness(20, 60, 20, 60) };
            TextBlock tb = Text(text, 14.5, Muted);
            tb.TextAlignment = TextAlignment.Center;
            tb.TextWrapping = TextWrapping.Wrap;
            sp.Children.Add(tb);
            if (retry != null)
            {
                Button b = NavyButton("Try again", retry);
                b.Margin = new Thickness(0, 16, 0, 0);
                b.HorizontalAlignment = HorizontalAlignment.Center;
                sp.Children.Add(b);
            }
            _content.Children.Add(Card(sp));
        }

        // ---------------- Overview ----------------
        private void RenderOverview(Figures.SalesFigures f)
        {
            StartCards(3);
            AddCard("Total revenue", Money(f.Current.Gross), Delta(f.Current.Gross, f.Previous.Gross), "BarChart");
            AddCard("Total orders", Count(f.Current.Orders), Delta(f.Current.Orders, f.Previous.Orders), "Cart");
            AddCard("Discounts", Money(f.Current.Discounts), Delta(f.Current.Discounts, f.Previous.Discounts, false), "Percent");
            HoursCard("Revenue & Orders", "By hour of the day, for the whole period", f);
        }

        // ---------------- Sales ----------------
        private void RenderSales(Figures.SalesFigures f)
        {
            StartCards(5);
            AddCard("Gross sales", Money(f.Current.Gross), Delta(f.Current.Gross, f.Previous.Gross), "BarChart", "What customers paid, tax included");
            AddCard("Net sales", Money(f.Current.Net), Delta(f.Current.Net, f.Previous.Net), "Coins", "Gross sales without tax");
            AddCard("Total orders", Count(f.Current.Orders), Delta(f.Current.Orders, f.Previous.Orders), "Cart");
            AddCard("Avg order value", Money(f.Current.Average), Delta(f.Current.Average, f.Previous.Average), "Report");
            AddCard("Tax collected", Money(f.Current.Tax), Delta(f.Current.Tax, f.Previous.Tax, null), "Percent");
            HoursCard("Hourly sales", null, f);

            UniformGrid2 two = new UniformGrid2 { MinCell = 300, MaxColumns = 2 };
            two.Children.Add(RankCard("Top products", "Products sold in this period will appear here.", f.Products));
            two.Children.Add(RankCard("Sales by category", "Categories sold in this period will appear here.", f.Categories));
            _content.Children.Add(two);
        }

        private UIElement RankCard(string title, string empty, List<Figures.NamedFigure> rows)
        {
            StackPanel sp = new StackPanel();
            sp.Children.Add(CardTitle(title, null, null));
            if (rows.Count == 0) sp.Children.Add(Empty("No sales in this period yet.", empty));
            decimal max = rows.Count == 0 ? 1 : Math.Max(rows.Max(r => r.Amount), 0.01m);
            foreach (Figures.NamedFigure r in rows.Take(8))
            {
                Grid g = new Grid { Margin = new Thickness(0, 5, 0, 5) };
                g.ColumnDefinitions.Add(new ColumnDefinition());
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                TextBlock name = Text(r.Name, 13.5, Ink);
                name.TextTrimming = TextTrimming.CharacterEllipsis;
                name.ToolTip = r.Name;
                TextBlock amount = Text(Money(r.Amount), 13.5, Ink, FontWeights.SemiBold);
                amount.Margin = new Thickness(10, 0, 0, 0);
                amount.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetColumn(amount, 1);
                double share = (double)(r.Amount / max);
                Grid bar = new Grid { Height = 6, Margin = new Thickness(0, 5, 0, 0) };
                bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(share, 0.01), GridUnitType.Star) });
                bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(1 - share, 0), GridUnitType.Star) });
                bar.Children.Add(new Border { Background = Navy, CornerRadius = new CornerRadius(0, 3, 3, 0) });
                Grid.SetRow(bar, 1);
                TextBlock qty = Text(r.Qty.ToString("#,0.##") + " sold", 12, Muted);
                qty.Margin = new Thickness(10, 1, 0, 0);
                qty.HorizontalAlignment = HorizontalAlignment.Right;
                Grid.SetRow(qty, 1);
                Grid.SetColumn(qty, 1);
                g.Children.Add(name); g.Children.Add(amount); g.Children.Add(bar); g.Children.Add(qty);
                sp.Children.Add(g);
            }
            return Card(sp);
        }

        // ---------------- hours chart ----------------
        private void HoursCard(string title, string sub, Figures.SalesFigures f)
        {
            StackPanel sp = new StackPanel();
            Border card = Card(sp);
            Action draw = null;
            draw = () =>
            {
                sp.Children.Clear();
                bool any = f.Hours.Any(h => h.Orders > 0);
                sp.Children.Add(CardTitle(title, any ? (_hoursAsTable ? "View chart" : "View table") : null, () => { _hoursAsTable = !_hoursAsTable; draw(); }));
                if (!any) sp.Children.Add(Empty("No sales in this period yet.", "Hourly sales will appear here."));
                else if (_hoursAsTable)
                {
                    sp.Children.Add(Table(new[] { "Hour", "Orders", "Revenue" }, new[] { 1.0, 1.0, 1.0 },
                        f.Hours.Where(h => h.Orders > 0).Select(h => new object[] { HourName(h.Hour) + " - " + HourName((h.Hour + 1) % 24), Count(h.Orders), Money(h.Amount) })));
                }
                else
                {
                    if (sub != null)
                    {
                        TextBlock s = Text(sub, 13, Muted);
                        s.Margin = new Thickness(0, -8, 0, 10);
                        sp.Children.Add(s);
                    }
                    sp.Children.Add(new NdHourChart(f.Hours));
                }
            };
            draw();
            _content.Children.Add(card);
        }

        // ---------------- Operations ----------------
        private void RenderOperations(Figures.OperationsFigures f)
        {
            StartCards(4);
            AddCard("Voided items", Count(f.VoidedItems), Note(Money(f.VoidedValue) + " in value"), "Trash");
            AddCard("Cancelled sales", Count(f.VoidedSales), Note("voided in this period"), "Close");
            AddCard("Unpaid invoices", Count(f.UnpaidInvoices), Note(Money(f.UnpaidAmount) + " outstanding"), "Wallet", null, "Unpaid Invoices");
            AddCard("Late / absent staff", Count(f.Late + f.Absent), Note(f.Late + " late, " + f.Absent + " absent"), "Clock");

            StackPanel sp = new StackPanel();
            Border card = Card(sp);
            Action draw = null;
            draw = () =>
            {
                sp.Children.Clear();
                int total = f.Attendance.Count, size = _attendanceAll ? Math.Max(total, 1) : AttendancePageSize;
                int pages = Math.Max(1, (total + size - 1) / size);
                _attendancePage = Math.Max(0, Math.Min(_attendancePage, pages - 1));
                List<Figures.AttendanceRow> rows = f.Attendance.Skip(_attendancePage * size).Take(size).ToList();
                sp.Children.Add(CardTitle("Staff attendance", total > AttendancePageSize ? (_attendanceAll ? "View pages" : "View all") : null,
                    () => { _attendanceAll = !_attendanceAll; _attendancePage = 0; draw(); }));
                sp.Children.Add(Table(new[] { "Staff member", "Date", "Clock in", "Clock out", "Status" }, new[] { 1.7, 1.2, 0.9, 0.9, 1.0 },
                    rows.Select(r => new object[]
                    {
                        r.Name.Length > 0 ? r.Name : "Employee " + r.EmployeeId, Day(r.Date),
                        r.ClockIn.HasValue ? r.ClockIn.Value.ToString("HH:mm") : "-",
                        r.ClockOut.HasValue ? r.ClockOut.Value.ToString("HH:mm") : "-", StatusChip(r)
                    })));
                if (total == 0) sp.Children.Add(Empty("No attendance data available", "Staff clock-ins for this period will appear here."));

                DockPanel foot = new DockPanel { Margin = new Thickness(0, 12, 0, 0), LastChildFill = false };
                TextBlock count = Text(total == 0 ? "Showing 0 records" : "Showing " + (_attendancePage * size + 1) + " - " + (_attendancePage * size + rows.Count) + " of " + total + " records", 13, Muted);
                count.VerticalAlignment = VerticalAlignment.Center;
                foot.Children.Add(count);
                Button next = PagerButton("Next", _attendancePage < pages - 1, () => { _attendancePage++; draw(); });
                Button prev = PagerButton("Previous", _attendancePage > 0, () => { _attendancePage--; draw(); });
                DockPanel.SetDock(next, Dock.Right);
                DockPanel.SetDock(prev, Dock.Right);
                foot.Children.Add(next);
                foot.Children.Add(prev);
                sp.Children.Add(foot);
            };
            draw();
            _content.Children.Add(card);
        }

        private static UIElement StatusChip(Figures.AttendanceRow r)
        {
            string text = !r.ClockIn.HasValue ? "Absent" : r.IsLate ? "Late" : !r.ClockOut.HasValue && r.Date == DateTime.Today ? "Working" : "On time";
            bool flag = text == "Absent" || text == "Late";
            TextBlock t = Text(text, 12.5, flag ? Hex("#8A4B08") : Navy, FontWeights.SemiBold);
            return new Border { Background = flag ? Hex("#FDF1DC") : Tint, CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 2, 10, 3), HorizontalAlignment = HorizontalAlignment.Left, Child = t };
        }

        // ---------------- building blocks ----------------
        private void StartCards(int max)
        {
            _cards = new UniformGrid2 { MinCell = max == 5 ? 172 : 160, MaxColumns = max };
            _content.Children.Add(_cards);
        }

        private void AddCard(string label, string value, UIElement foot, string icon, string tip = null, string page = null)
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            StackPanel sp = new StackPanel();
            TextBlock l = Text(label, 13.5, Muted, FontWeights.SemiBold);
            l.TextTrimming = TextTrimming.CharacterEllipsis;
            sp.Children.Add(l);
            sp.Children.Add(new Viewbox
            {
                Child = Text(value, 24, Ink, FontWeights.SemiBold), StretchDirection = StretchDirection.DownOnly,
                HorizontalAlignment = HorizontalAlignment.Left, Height = 34, Margin = new Thickness(0, 5, 0, 5)
            });
            sp.Children.Add(foot);
            Border tile = new Border { Width = 36, Height = 36, CornerRadius = new CornerRadius(9), Background = Tint, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(6, 0, 0, 0), Child = Icon(icon, 17) };
            Grid.SetColumn(tile, 1);
            g.Children.Add(sp);
            g.Children.Add(tile);
            Border card = Card(g);
            card.ToolTip = tip;
            Action open = page != null && PageOpener != null ? PageOpener(page) : null;
            if (open != null)
            {
                card.Cursor = System.Windows.Input.Cursors.Hand;
                card.ToolTip = "Open " + page;
                card.MouseLeftButtonUp += (s, e) => open();
            }
            _cards.Children.Add(card);
        }

        /// <param name="upIsGood">null: neither direction is good or bad</param>
        private static UIElement Delta(decimal now, decimal before, bool? upIsGood = true)
        {
            if (before <= 0) return Note(now == before ? "No change vs last period" : "None last period");
            decimal pct = Math.Round((now - before) / before * 100, 1);
            if (pct == 0) return Note("No change vs last period");
            bool up = pct > 0;
            Brush color = upIsGood == null ? Body : up == upIsGood ? Hex("#146C3A") : Hex("#A4262C");
            TextBlock t = Text("", 12.5, Muted);
            t.TextWrapping = TextWrapping.Wrap;
            t.Inlines.Clear();
            t.Inlines.Add(new System.Windows.Documents.Run((up ? "\u25B2 " : "\u25BC ") + Math.Abs(pct).ToString("#,0.#") + "%") { Foreground = color, FontWeight = FontWeights.SemiBold });
            t.Inlines.Add(new System.Windows.Documents.Run(" vs last period") { Foreground = Muted });
            return t;
        }

        private static TextBlock Note(string text)
        {
            TextBlock t = Text(text, 12.5, Muted);
            t.TextWrapping = TextWrapping.Wrap;
            return t;
        }

        private static Border Card(UIElement child)
        {
            return new Border
            {
                Background = Brushes.White, BorderBrush = Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16, 14, 16, 14), Margin = new Thickness(0, 0, 0, 14), Child = child
            };
        }

        private static UIElement CardTitle(string title, string link, Action click)
        {
            DockPanel d = new DockPanel { Margin = new Thickness(0, 0, 0, 12), LastChildFill = false };
            TextBlock t = Text(title, 17, Ink, FontWeights.SemiBold);
            t.VerticalAlignment = VerticalAlignment.Center;
            d.Children.Add(t);
            if (link != null)
            {
                Button b = PagerButton(link, true, click);
                DockPanel.SetDock(b, Dock.Right);
                d.Children.Add(b);
            }
            return d;
        }

        private static UIElement Empty(string title, string sub)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(0, 34, 0, 38) };
            TextBlock a = Text(title, 14.5, Body, FontWeights.SemiBold);
            a.TextAlignment = TextAlignment.Center;
            TextBlock b = Text(sub, 13, Muted);
            b.TextAlignment = TextAlignment.Center;
            b.TextWrapping = TextWrapping.Wrap;
            b.Margin = new Thickness(0, 3, 0, 0);
            sp.Children.Add(a);
            sp.Children.Add(b);
            return sp;
        }

        private static UIElement Table(string[] heads, double[] widths, IEnumerable<object[]> rows)
        {
            StackPanel sp = new StackPanel();
            sp.Children.Add(new Border { Background = Band, CornerRadius = new CornerRadius(8, 8, 0, 0), Child = TableRow(heads, widths, true) });
            foreach (object[] r in rows)
                sp.Children.Add(new Border { BorderBrush = Line, BorderThickness = new Thickness(0, 0, 0, 1), Child = TableRow(r, widths, false) });
            return sp;
        }

        private static Grid TableRow(object[] cells, double[] widths, bool head)
        {
            Grid g = new Grid { MinHeight = 42 };
            for (int i = 0; i < cells.Length; i++)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(widths[i], GridUnitType.Star) });
                FrameworkElement el = cells[i] as FrameworkElement;
                if (el == null)
                {
                    TextBlock t = Text((string)cells[i], 13.5, head ? Body : Ink, head ? FontWeights.SemiBold : FontWeights.Normal);
                    t.TextTrimming = TextTrimming.CharacterEllipsis;
                    el = t;
                }
                el.VerticalAlignment = VerticalAlignment.Center;
                el.Margin = new Thickness(12, 0, 4, 0);
                Grid.SetColumn(el, i);
                g.Children.Add(el);
            }
            return g;
        }

        private Path Icon(string name, double size)
        {
            Path p = new Path
            {
                Data = TryFindResource("ND.Icon." + name) as Geometry, Style = TryFindResource("ND.IconPath") as Style,
                Width = size, Height = size, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            p.Stroke = Navy;
            return p;
        }

        private static Button NavyButton(string text, Action click)
        {
            return FlatButton(text, Navy, Brushes.White, Navy, Hex("#0F4AA6"), 38, click);
        }

        private static Button PagerButton(string text, bool enabled, Action click)
        {
            Button b = FlatButton(text, Brushes.White, Navy, Hex("#C9D3E6"), Tint, 34, click);
            b.Margin = new Thickness(8, 0, 0, 0);
            b.IsEnabled = enabled;
            return b;
        }

        private static Button FlatButton(string text, Brush back, Brush fore, Brush border, Brush hover, double height, Action click)
        {
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border), "bd");
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(Border.BorderThicknessProperty, new Thickness(1.2));
            bd.SetValue(Border.BackgroundProperty, back);
            bd.SetValue(Border.BorderBrushProperty, border);
            bd.SetValue(Border.PaddingProperty, new Thickness(14, 0, 14, 0));
            FrameworkElementFactory tb = new FrameworkElementFactory(typeof(TextBlock));
            tb.SetValue(TextBlock.TextProperty, text);
            tb.SetValue(TextBlock.ForegroundProperty, fore);
            tb.SetValue(TextBlock.FontFamilyProperty, Font);
            tb.SetValue(TextBlock.FontSizeProperty, 13.5);
            tb.SetValue(TextBlock.FontWeightProperty, FontWeights.SemiBold);
            tb.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            tb.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(tb);
            ControlTemplate ct = new ControlTemplate(typeof(Button)) { VisualTree = bd };
            Trigger over = new Trigger { Property = IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, hover, "bd"));
            Trigger off = new Trigger { Property = IsEnabledProperty, Value = false };
            off.Setters.Add(new Setter(OpacityProperty, 0.45, "bd"));
            ct.Triggers.Add(over);
            ct.Triggers.Add(off);
            Button b = new Button { Template = ct, Height = height, Cursor = System.Windows.Input.Cursors.Hand, Focusable = false, Content = text };
            b.Click += (s, e) => click();
            return b;
        }

        // ---------------- text ----------------
        internal static TextBlock Text(string text, double size, Brush color, FontWeight? weight = null)
        {
            return new TextBlock { Text = text, FontFamily = Font, FontSize = size, Foreground = color, FontWeight = weight ?? FontWeights.Normal };
        }

        internal static Brush Hex(string c)
        {
            SolidColorBrush b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));
            b.Freeze();
            return b;
        }

        internal static string Money(decimal v, string format = "#,0.00")
        {
            return (v < 0 ? "-" : "") + SystemVariables.CurrencySymbol + Math.Abs(v).ToString(format);
        }

        private static string Count(int n) { return n.ToString("#,0"); }

        private static string Day(DateTime d) { return d.ToString("dd MMM yyyy"); }

        internal static string HourName(int h) { return (h % 12 == 0 ? 12 : h % 12) + (h < 12 ? "AM" : "PM"); }
    }

    /// <summary>Equal columns with a 14px gap; fewer columns when a cell would become narrower than MinCell. Cells of a row share its height.</summary>
    public class UniformGrid2 : Panel
    {
        private const double Gap = 14;
        public double MinCell = 160;
        public int MaxColumns = 4;
        private int _cols = 1;

        protected override Size MeasureOverride(Size available)
        {
            double w = double.IsInfinity(available.Width) ? MaxColumns * (MinCell + Gap) : available.Width;
            _cols = Math.Max(1, Math.Min(MaxColumns, (int)((w + Gap) / (MinCell + Gap))));
            if (InternalChildren.Count == 4 && _cols == 3) _cols = 2; // two rows of two rather than three and one
            double cell = Math.Max(0, (w - Gap * (_cols - 1)) / _cols), h = 0;
            for (int i = 0; i < InternalChildren.Count; i += _cols) h += RowHeight(i, cell, true);
            return new Size(w, h);
        }

        protected override Size ArrangeOverride(Size final)
        {
            double cell = Math.Max(0, (final.Width - Gap * (_cols - 1)) / _cols), y = 0;
            for (int i = 0; i < InternalChildren.Count; i += _cols)
            {
                double h = RowHeight(i, cell, false);
                for (int k = 0; k < _cols && i + k < InternalChildren.Count; k++)
                    InternalChildren[i + k].Arrange(new Rect(k * (cell + Gap), y, cell, h));
                y += h;
            }
            return final;
        }

        private double RowHeight(int first, double cell, bool measure)
        {
            double h = 0;
            for (int k = first; k < first + _cols && k < InternalChildren.Count; k++)
            {
                if (measure) InternalChildren[k].Measure(new Size(cell, double.PositiveInfinity));
                h = Math.Max(h, InternalChildren[k].DesiredSize.Height);
            }
            return h;
        }
    }

    /// <summary>
    /// Revenue and orders by hour. Two bar rows over one hour axis, each with its own scale, so the two
    /// measures are never read against the wrong axis. Hover (or touch) an hour for both numbers.
    /// </summary>
    public class NdHourChart : Canvas
    {
        private const double Left0 = 58, RevenueTop = 24, RevenueHeight = 170, OrdersHeight = 56, OrdersTop = RevenueTop + RevenueHeight + 34;
        private static readonly Brush RevenueColor = NdDashboardPage.Hex("#082F75"), OrdersColor = NdDashboardPage.Hex("#4F8BE8"),
            GridColor = NdDashboardPage.Hex("#E8ECF3"), BaseColor = NdDashboardPage.Hex("#C5CCD9"), TextColor = NdDashboardPage.Hex("#5B6474");
        private readonly List<Figures.HourFigure> _hours;

        public NdHourChart(IEnumerable<Figures.HourFigure> hours)
        {
            List<Figures.HourFigure> all = hours.ToList();
            // trading day 8AM-10PM, wider when something was sold outside it
            int first = Math.Min(8, all.Where(h => h.Orders > 0).Select(h => h.Hour).DefaultIfEmpty(8).Min());
            int last = Math.Max(22, all.Where(h => h.Orders > 0).Select(h => h.Hour).DefaultIfEmpty(22).Max());
            _hours = all.Where(h => h.Hour >= first && h.Hour <= last).ToList();
            Height = OrdersTop + OrdersHeight + 24;
            SizeChanged += (s, e) => { if (e.WidthChanged) Draw(); };
        }

        /// <summary>A round axis step giving at most "ticks" steps up to max (1, 2, 2.5 or 5 times a power of ten).</summary>
        public static double Step(double max, int ticks, bool whole)
        {
            if (max <= 0) return 1;
            double raw = max / ticks, pow = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            foreach (double m in new[] { 1, 2, 2.5, 5, 10 })
                if (m * pow >= raw * 0.9999 && (!whole || (m * pow) % 1 == 0)) return m * pow;
            return Math.Ceiling(raw);
        }

        private void Draw()
        {
            Children.Clear();
            double plot = ActualWidth - Left0;
            if (plot < 60) return;
            double slot = plot / _hours.Count, bar = Math.Min(24, slot * 0.62);

            Legend(0, RevenueColor, "Revenue");
            Bars(RevenueTop, RevenueHeight, _hours.Select(h => (double)h.Amount).ToArray(), slot, bar, RevenueColor, 4, false,
                v => NdDashboardPage.Money((decimal)v, Math.Abs(v) >= 10000 ? "#,0,.#K" : v % 1 == 0 ? "#,0" : "#,0.00"));
            Legend(OrdersTop - 24, OrdersColor, "Orders");
            Bars(OrdersTop, OrdersHeight, _hours.Select(h => (double)h.Orders).ToArray(), slot, bar, OrdersColor, 2, true, v => v.ToString("#,0"));

            int every = slot >= 36 ? 1 : slot >= 18 ? 2 : 3;
            for (int i = 0; i < _hours.Count; i++)
            {
                Figures.HourFigure h = _hours[i];
                if (i % every == 0) Label(NdDashboardPage.HourName(h.Hour), Left0 + slot * i + slot / 2 - 24, OrdersTop + OrdersHeight + 5, 48, TextAlignment.Center);
                // the whole column answers the pointer, not only the bar
                Rectangle hit = new Rectangle { Width = slot, Height = OrdersTop + OrdersHeight - RevenueTop, Fill = Brushes.Transparent };
                hit.ToolTip = NdDashboardPage.HourName(h.Hour) + " - " + NdDashboardPage.HourName((h.Hour + 1) % 24)
                    + "\nRevenue: " + NdDashboardPage.Money(h.Amount) + "\nOrders: " + h.Orders.ToString("#,0");
                ToolTipService.SetInitialShowDelay(hit, 0);
                ToolTipService.SetBetweenShowDelay(hit, 0);
                hit.MouseEnter += (s, e) => hit.Fill = NdDashboardPage.Hex("#14082F75");
                hit.MouseLeave += (s, e) => hit.Fill = Brushes.Transparent;
                Put(hit, Left0 + slot * i, RevenueTop);
            }
        }

        private void Bars(double top, double height, double[] values, double slot, double bar, Brush color, int ticks, bool whole, Func<double, string> name)
        {
            double max = Math.Max(0, values.Max()), min = Math.Min(0, values.Min());
            double step = Step(Math.Max(max, -min), ticks, whole);
            double hi = Math.Ceiling(max / step - 1e-9) * step, lo = Math.Floor(min / step + 1e-9) * step;
            if (hi <= lo) hi = lo + step;
            double k = height / (hi - lo), zero = top + hi * k;
            for (double v = lo; v <= hi + step / 1000; v += step)
            {
                double y = Math.Round(top + (hi - v) * k) + 0.5;
                bool isZero = Math.Abs(v) < step / 1000;
                Children.Add(new Line { X1 = Left0, X2 = ActualWidth, Y1 = y, Y2 = y, Stroke = isZero ? BaseColor : GridColor, StrokeThickness = 1, SnapsToDevicePixels = true });
                Label(name(isZero ? 0 : v), 0, y - 9, Left0 - 8, TextAlignment.Right);
            }
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == 0) continue;
                double h = Math.Max(2, Math.Abs(values[i]) * k), r = Math.Min(4, h);
                Border b = new Border { Width = bar, Height = h, Background = color, CornerRadius = values[i] > 0 ? new CornerRadius(r, r, 0, 0) : new CornerRadius(0, 0, r, r) };
                Put(b, Left0 + slot * i + (slot - bar) / 2, values[i] > 0 ? zero - h : zero);
            }
        }

        private void Legend(double y, Brush color, string text)
        {
            Put(new Border { Width = 10, Height = 10, CornerRadius = new CornerRadius(3), Background = color }, 0, y + 4);
            TextBlock t = NdDashboardPage.Text(text, 12.5, NdDashboardPage.Hex("#374151"), FontWeights.SemiBold);
            Put(t, 16, y);
        }

        private void Label(string text, double x, double y, double width, TextAlignment align)
        {
            TextBlock t = NdDashboardPage.Text(text, 11.5, TextColor);
            t.Width = width;
            t.TextAlignment = align;
            Put(t, x, y);
        }

        private void Put(UIElement el, double x, double y)
        {
            SetLeft(el, x);
            SetTop(el, y);
            Children.Add(el);
        }
    }
}
