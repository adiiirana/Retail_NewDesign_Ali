using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using DevExpress.Xpf.Grid;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Approved back-office list pattern (Back_Office_Design_Rating.docx), applied at runtime to every list
    /// screen hosted in the admin shell, so the ~35 list screens keep their own XAML and code:
    ///  - the title row: toolbar buttons on the right of the page title, no Back icon;
    ///  - Edit / Delete inside each row (they press the screen's own Edit / Delete buttons);
    ///  - a clean table (no group bar, no row indicator, no darker focused cell);
    ///  - a pager under the table: Per Page and "&lt; Back 1 2 ... N Next &gt;".
    /// </summary>
    public static class NdListDecorator
    {
        private static readonly System.Windows.Media.Brush SearchLine = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xC9, 0xD3, 0xE3));
        private static readonly HashSet<UserControl> _done = new HashSet<UserControl>();

        /// <param name="ownTitleRow">Items and Customers already draw the title row and row actions.</param>
        /// <param name="header">the shell's page title (title + subtitle), drawn over the list's first row.</param>
        public static void Decorate(UserControl uc, bool ownTitleRow, FrameworkElement header = null)
        {
            if (uc == null || _done.Contains(uc)) return;
            if (!uc.IsLoaded)
            {
                RoutedEventHandler h = null;
                h = (s, e) => { uc.Loaded -= h; Decorate(uc, ownTitleRow, header); };
                uc.Loaded += h;
                return;
            }
            GridControl grid = FindFirst<GridControl>(uc);
            if (grid == null) return;
            _done.Add(uc);

            foreach (GridControl g in FindAll<GridControl>(uc))
            {
                try { StyleTable(uc, g); } catch { }
            }
            if (!ownTitleRow)
            {
                try { TitleRowAndActions(uc, grid, header); } catch { }
            }
            try
            {
                // only the columns that fit in full, no scroll bars
                NdGridPager.Attach(grid, NdTableFit.For(uc, grid));
                foreach (GridControl g in FindAll<GridControl>(uc))
                    if (g != grid) NdTableFit.AttachPlain(g);
            }
            catch { }
        }

        private static void StyleTable(UserControl uc, GridControl grid)
        {
            TableView v = grid.View as TableView;
            if (v == null) return;
            v.ShowGroupPanel = false;
            v.ShowIndicator = false;
            v.ShowVerticalLines = false;

            // dark header text on the light header band (some screens set white header text for the old dark band)
            Style hs = new Style(typeof(ContentControl));
            hs.Setters.Add(new Setter(Control.ForegroundProperty, new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x37, 0x41, 0x51))));
            hs.Setters.Add(new Setter(Control.FontFamilyProperty, new System.Windows.Media.FontFamily("Segoe UI")));
            hs.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.SemiBold));
            hs.Setters.Add(new Setter(Control.FontSizeProperty, 13.0));
            hs.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(10, 0, 0, 1)));
            foreach (GridColumn c in grid.Columns) c.ColumnHeaderContentStyle = hs;
            if (v.RowMinHeight < 46) v.RowMinHeight = 46;
            if (v.CellStyle == null)
            {
                // focused cell: no darker block inside the selected row (based on the theme's own cell style)
                Style baseStyle = grid.TryFindResource(new DevExpress.Xpf.Grid.Themes.GridRowThemeKeyExtension
                    { ResourceKey = DevExpress.Xpf.Grid.Themes.GridRowThemeKeys.LightweightCellStyle }) as Style;
                DependencyPropertyDescriptor bgD = DependencyPropertyDescriptor.FromName("Background", typeof(LightweightCellEditor), typeof(LightweightCellEditor));
                DependencyPropertyDescriptor fgD = DependencyPropertyDescriptor.FromName("Foreground", typeof(LightweightCellEditor), typeof(LightweightCellEditor));
                if (baseStyle != null && bgD != null && fgD != null)
                {
                    Style cs = new Style(typeof(LightweightCellEditor), baseStyle);
                    foreach (SelectionState st in new[] { SelectionState.Focused, SelectionState.FocusedAndSelected, SelectionState.Selected })
                    {
                        Trigger t = new Trigger { Property = LightweightCellEditor.SelectionStateProperty, Value = st };
                        t.Setters.Add(new Setter(bgD.DependencyProperty, System.Windows.Media.Brushes.Transparent));
                        t.Setters.Add(new Setter(fgD.DependencyProperty, new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x1F, 0x29, 0x37))));
                        cs.Triggers.Add(t);
                    }
                    v.CellStyle = cs;
                }
            }
        }

        private static void TitleRowAndActions(UserControl uc, GridControl grid, FrameworkElement header)
        {
            Style editStyle = uc.TryFindResource("EditButton") as Style;
            Style deleteStyle = uc.TryFindResource("DeleteButton") as Style;
            Style addStyle = uc.TryFindResource("AddButton") as Style;
            Button edit = null, del = null, add = null;
            foreach (Button b in FindAll<Button>(uc))
            {
                if (IsInside(b, grid)) continue;
                if (edit == null && editStyle != null && b.Style == editStyle) edit = b;
                else if (del == null && deleteStyle != null && b.Style == deleteStyle) del = b;
                else if (add == null && addStyle != null && b.Style == addStyle) add = b;
            }

            // no Back icon: the sidebar is the navigation
            FrameworkElement back = uc.FindName("btnBack") as FrameworkElement;
            if (back != null) back.Visibility = Visibility.Collapsed;

            // toolbar: the first-row block holding the buttons (or the first button of any kind)
            FrameworkElement anyBtn = (FrameworkElement)add ?? (FrameworkElement)edit ?? del;
            if (anyBtn == null)
                foreach (Button b in FindAll<Button>(uc))
                    if (!IsInside(b, grid) && b.Visibility == Visibility.Visible) { anyBtn = b; break; }
            FrameworkElement toolbar = RowBlockOf(anyBtn, grid);
            if (toolbar != null && header != null) PlaceToolbar(uc, toolbar, header);
            else if (header != null)
            {
                // nothing recognisable: just keep the list below the title
                FrameworkElement root = uc.Content as FrameworkElement;
                if (root != null) root.Margin = new Thickness(root.Margin.Left, root.Margin.Top + 64, root.Margin.Right, root.Margin.Bottom);
            }

            // wide search box like the doc
            FrameworkElement search = uc.FindName("txtSearchGrdData") as FrameworkElement;
            if (search != null)
            {
                search.Height = 40;
                OfflineRetailV2.Controls.CustomTextBox box = search as OfflineRetailV2.Controls.CustomTextBox;
                if (box != null) { box.CornerRadius = new CornerRadius(8); box.BorderThickness = new Thickness(1); box.BorderBrush = SearchLine; box.SetResourceReference(OfflineRetailV2.Controls.CustomTextBox.IconProperty, "ND.SearchImage"); }
                Grid sg = search.Parent as Grid;
                if (sg != null && sg.Children.Count == 1 && sg.ColumnDefinitions.Count > 1)
                    Grid.SetColumnSpan(search, sg.ColumnDefinitions.Count);
            }

            // Edit / Delete inside each row
            if (edit == null && del == null) return;
            foreach (GridColumn c in grid.Columns)
                if (c.Name == "colNdActions") return;

            TableView v = grid.View as TableView;
            string btns = "";
            if (edit != null) btns += "<Button Tag=\"ndEdit\" Style=\"{DynamicResource NdBO.RowEdit}\"/>";
            if (del != null) btns += "<Button Tag=\"ndDel\" Style=\"{DynamicResource NdBO.RowDelete}\" Margin=\"8,0,0,0\"/>";
            string xaml =
                "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
                "<StackPanel Orientation=\"Horizontal\" HorizontalAlignment=\"Right\" VerticalAlignment=\"Center\" Margin=\"0,0,10,0\">" +
                btns + "</StackPanel></DataTemplate>";
            GridColumn col = new GridColumn
            {
                Name = "colNdActions",
                FieldName = "NdActions",
                UnboundType = DevExpress.Data.UnboundColumnType.Object,
                Header = " ",
                Width = new GridColumnWidth(edit != null && del != null ? 96 : 56),
                FixedWidth = true,
                AllowResizing = DevExpress.Utils.DefaultBoolean.False,
                AllowSorting = DevExpress.Utils.DefaultBoolean.False,
                AllowEditing = DevExpress.Utils.DefaultBoolean.False,
                AllowIncrementalSearch = false,
                CellTemplate = (DataTemplate)XamlReader.Parse(xaml)
            };
            grid.Columns.Add(col);
            col.VisibleIndex = grid.Columns.Count;

            grid.AddHandler(Button.ClickEvent, new RoutedEventHandler((s, e) =>
            {
                Button src = e.OriginalSource as Button;
                string tag = src != null ? src.Tag as string : null;
                if (tag != "ndEdit" && tag != "ndDel") return;
                e.Handled = true;
                if (v != null)
                {
                    int h = v.GetRowHandleByTreeElement(src);
                    if (h != GridControl.InvalidRowHandle) v.FocusedRowHandle = h;
                }
                Button target = tag == "ndEdit" ? edit : del;
                if (target != null && target.IsEnabled)
                    target.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, target));
            }));

            if (edit != null) edit.Visibility = Visibility.Collapsed;
            if (del != null) del.Visibility = Visibility.Collapsed;
        }

        // ancestor of el that sits directly in the panel which (also) holds the table
        private static FrameworkElement RowBlockOf(FrameworkElement el, GridControl grid)
        {
            if (el == null) return null;
            HashSet<DependencyObject> gridChain = new HashSet<DependencyObject>();
            for (DependencyObject d = grid; d != null; d = LogicalTreeHelper.GetParent(d)) gridChain.Add(d);
            DependencyObject cur = el;
            while (cur != null)
            {
                DependencyObject parent = LogicalTreeHelper.GetParent(cur);
                if (parent != null && gridChain.Contains(parent)) return cur as FrameworkElement;
                cur = parent;
            }
            return null;
        }

        /// <summary>
        /// Same row as the title when the buttons fit beside it (doc layout); otherwise just below the title.
        /// The buttons shrink (never grow) when they are wider than the page, so nothing is cut off at 1024x768.
        /// </summary>
        private static void PlaceToolbar(UserControl uc, FrameworkElement toolbar, FrameworkElement header)
        {
            Panel host = toolbar.Parent as Panel;
            if (host == null) return;
            int idx = host.Children.IndexOf(toolbar);
            int row = Grid.GetRow(toolbar), col = Grid.GetColumn(toolbar), rs = Grid.GetRowSpan(toolbar), cs = Grid.GetColumnSpan(toolbar);
            Thickness keep = toolbar.Margin;
            host.Children.Remove(toolbar);
            // the toolbar's items in their column order, split in two tidy rows (doc pattern):
            //  actions (buttons) on the right of the title, filters (labels, dates, drop-downs) on a row below.
            // The old grid's spacer columns and hidden buttons no longer push anything out of place.
            List<UIElement> items = new List<UIElement>();
            Panel oldPanel = toolbar as Panel;
            if (oldPanel != null)
            {
                foreach (UIElement c in oldPanel.Children) items.Add(c);
                items.Sort((x, y) => Grid.GetColumn(x).CompareTo(Grid.GetColumn(y)));
                foreach (UIElement c in items) oldPanel.Children.Remove(c);
            }
            else items.Add(toolbar);

            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            StackPanel filters = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            foreach (UIElement c in items)
            {
                if (c.Visibility == Visibility.Hidden) c.Visibility = Visibility.Collapsed;
                bool isAction = c is Button;
                FrameworkElement fe = c as FrameworkElement;
                if (fe != null)
                {
                    fe.VerticalAlignment = VerticalAlignment.Center;
                    fe.HorizontalAlignment = HorizontalAlignment.Left;
                    fe.Margin = isAction ? new Thickness(10, 0, 0, 0) : new Thickness(0, 0, 10, 0);
                }
                TextBlock label = c as TextBlock;
                if (label != null)
                {
                    label.FontFamily = new System.Windows.Media.FontFamily("Segoe UI");
                    label.FontSize = 13.5;
                    label.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x37, 0x41, 0x51));
                }
                (isAction ? actions : filters).Children.Add(c);
            }
            // the main action (Add) comes last, at the right edge
            Button addBtn = actions.Children.OfType<Button>().FirstOrDefault(b => b.Name == "btnAdd");
            if (addBtn != null) { actions.Children.Remove(addBtn); actions.Children.Add(addBtn); }

            Viewbox actVb = new Viewbox { Stretch = System.Windows.Media.Stretch.Uniform, StretchDirection = StretchDirection.DownOnly,
                                          HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Child = actions };
            Viewbox filVb = new Viewbox { Stretch = System.Windows.Media.Stretch.Uniform, StretchDirection = StretchDirection.DownOnly,
                                          HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Child = filters };
            Grid box = new Grid();
            box.Children.Add(filVb);
            box.Children.Add(actVb);
            Grid.SetRow(box, row); Grid.SetColumn(box, col); Grid.SetRowSpan(box, rs); Grid.SetColumnSpan(box, cs);
            host.Children.Insert(idx, box);

            Action fit = () =>
            {
                if (!uc.IsVisible || host.ActualWidth <= 0) return;
                double W = host.ActualWidth;
                actions.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                filters.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double aw = HasVisible(actions) ? actions.DesiredSize.Width : 0, ah = actions.DesiredSize.Height;
                double fw = HasVisible(filters) ? filters.DesiredSize.Width : 0, fh = filters.DesiredSize.Height;
                double hdrW = header.ActualWidth, hdrH = header.ActualHeight;
                double below = hdrH + 12;

                if (aw > 0 && hdrW + 24 + aw <= W)
                {
                    // actions beside the title (vertically centred on it); filters on the row below
                    actVb.Margin = new Thickness(0, keep.Top + Math.Max(0, (hdrH - ah) / 2), 0, 0);
                    if (fw > 0) { filVb.Margin = new Thickness(0, below, 0, 10); filVb.Visibility = Visibility.Visible; }
                    else { filVb.Visibility = Visibility.Collapsed; actVb.Margin = new Thickness(0, actVb.Margin.Top, 0, Math.Max(10, hdrH - ah - actVb.Margin.Top + 10)); }
                }
                else if (fw + aw + 24 <= W)
                {
                    // one row under the title: filters left, actions right
                    actVb.Margin = new Thickness(0, below + Math.Max(0, (fh - ah) / 2), 0, 10);
                    filVb.Margin = new Thickness(0, below + Math.Max(0, (ah - fh) / 2), 0, 10);
                    filVb.Visibility = fw > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                else
                {
                    // narrow: actions row, then filters row (both shrink to fit if still too wide)
                    actVb.Margin = new Thickness(0, below, 0, 10);
                    filVb.Margin = new Thickness(0, below + ah + 10, 0, 10);
                    filVb.Visibility = fw > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
            };
            host.SizeChanged += (s, e) => fit();
            header.SizeChanged += (s, e) => fit();
            uc.IsVisibleChanged += (s, e) => uc.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, fit);
            uc.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, fit);
        }

        private static bool HasVisible(Panel p)
        {
            foreach (UIElement c in p.Children) if (c.Visibility == Visibility.Visible) return true;
            return false;
        }

        private static bool IsInside(DependencyObject d, DependencyObject ancestor)
        {
            while (d != null)
            {
                if (d == ancestor) return true;
                d = LogicalTreeHelper.GetParent(d);
            }
            return false;
        }

        internal static T FindFirst<T>(DependencyObject root) where T : DependencyObject
        {
            foreach (T t in FindAll<T>(root)) return t;
            return null;
        }

        internal static IEnumerable<T> FindAll<T>(DependencyObject root) where T : DependencyObject
        {
            Queue<DependencyObject> q = new Queue<DependencyObject>();
            q.Enqueue(root);
            while (q.Count > 0)
            {
                DependencyObject d = q.Dequeue();
                foreach (object o in LogicalTreeHelper.GetChildren(d))
                {
                    DependencyObject c = o as DependencyObject;
                    if (c == null) continue;
                    if (c is T) yield return (T)c;
                    if (!(c is GridControl)) q.Enqueue(c);
                }
            }
        }
    }

    /// <summary>
    /// Pages a GridControl without touching its data: the grid still holds every row (search, filters,
    /// sorting and the screens' own code work as before) and CustomRowFilter shows only the current page
    /// of the rows the grid would show.
    /// </summary>
    public class NdGridPager
    {
        private static readonly int[] PageSizes = { 10, 25, 50, 100 };

        private readonly GridControl _grid;
        private readonly NdTableFit _fit;
        private HashSet<int> _allowed;
        private int _page = 1, _perPage = 10, _pages = 1;
        private bool _busy, _queued, _queuedReset;
        private IBindingList _watched;

        private readonly StackPanel _numbers = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        private Button _back, _next;
        private readonly FrameworkElement _bar;

        public static void Attach(GridControl grid, NdTableFit fit = null)
        {
            Grid host = grid.Parent as Grid;
            if (host == null) return;
            new NdGridPager(grid, host, fit);
        }

        private NdGridPager(GridControl grid, Grid host, NdTableFit fit)
        {
            _grid = grid;
            _fit = fit;
            _bar = BuildBar();
            Grid.SetRow(_bar, Grid.GetRow(grid));
            Grid.SetColumn(_bar, Grid.GetColumn(grid));
            Grid.SetColumnSpan(_bar, Grid.GetColumnSpan(grid));
            Grid.SetRowSpan(_bar, Grid.GetRowSpan(grid));
            host.Children.Add(_bar);
            Thickness m = grid.Margin;
            grid.Margin = new Thickness(m.Left, m.Top, m.Right, m.Bottom + 60);

            grid.CustomRowFilter += Grid_CustomRowFilter;
            grid.FilterChanged += (s, e) => Queue(true);
            grid.EndSorting += (s, e) => Queue(false);
            grid.ItemsSourceChanged += (s, e) => { Watch(); Queue(true); };
            grid.IsVisibleChanged += (s, e) => { if (grid.IsVisible) Queue(false); };
            Watch();
            Queue(true);
        }

        private void Grid_CustomRowFilter(object sender, RowFilterEventArgs e)
        {
            if (_allowed == null) return;
            e.Visible = _allowed.Contains(e.ListSourceRowIndex);
            e.Handled = true;
        }

        // rows added / removed in the bound table: recount the pages
        private void Watch()
        {
            if (_watched != null) _watched.ListChanged -= Watched_ListChanged;
            _watched = null;
            object src = _grid.ItemsSource;
            if (src is DataTable) _watched = ((DataTable)src).DefaultView;
            else _watched = src as IBindingList;
            if (_watched != null) _watched.ListChanged += Watched_ListChanged;
        }

        private void Watched_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.ListChangedType == ListChangedType.ItemChanged) return;
            Queue(false);
        }

        private void Queue(bool resetPage)
        {
            if (_busy) return;
            _queuedReset |= resetPage;
            if (_queued) return;
            _queued = true;
            _grid.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                _queued = false;
                bool r = _queuedReset;
                _queuedReset = false;
                Recalc(r);
            }));
        }

        private void Recalc(bool resetPage)
        {
            if (_busy) return;
            _busy = true;
            try
            {
                _allowed = null;
                _grid.RefreshData();
                int total = _grid.VisibleRowCount;
                if (_fit != null && resetPage) _fit.Sample(total);
                if (_grid.GroupCount > 0 || total <= 0)
                {
                    _pages = 1; _page = 1;
                    BuildNumbers();
                    FitTable();
                    return;
                }
                _pages = Math.Max(1, (total + _perPage - 1) / _perPage);
                if (resetPage) _page = 1;
                _page = Math.Max(1, Math.Min(_page, _pages));
                if (_pages > 1)
                {
                    HashSet<int> set = new HashSet<int>();
                    int first = (_page - 1) * _perPage;
                    int last = Math.Min(total, first + _perPage);
                    for (int h = first; h < last; h++) set.Add(_grid.GetListIndexByRowHandle(h));
                    _allowed = set;
                    _grid.RefreshData();
                }
                BuildNumbers();
                FitTable();
            }
            catch
            {
                _allowed = null;
            }
            finally
            {
                _busy = false;
            }
        }

        private void FitTable()
        {
            if (_fit == null) return;
            _fit.PerPage = _perPage;
            _fit.Fit();
        }

        private void GoTo(int page)
        {
            if (page < 1 || page > _pages || page == _page) return;
            _page = page;
            Recalc(false);
        }

        private FrameworkElement BuildBar()
        {
            Grid bar = new Grid { Height = 48, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 2) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            left.Children.Add(new TextBlock
            {
                Text = "Per Page:",
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI"),
                FontSize = 14,
                Foreground = Brush("#374151"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            });
            // plain white box (the app's dark drop-down style is not wanted here)
            ComboBox per = new ComboBox { Width = 74, Height = 34, FontSize = 14, VerticalContentAlignment = VerticalAlignment.Center, Focusable = false,
                Style = _grid.TryFindResource("NdBO.Combo") as Style ?? new Style(typeof(ComboBox)), Background = Brush("#FFFFFF"), Foreground = Brush("#1F2937"), BorderBrush = Brush("#C9D3E3"), Padding = new Thickness(8, 0, 4, 0) };
            foreach (int n in PageSizes) per.Items.Add(n);
            per.SelectedItem = _perPage;
            per.SelectionChanged += (s, e) =>
            {
                if (per.SelectedItem is int) { _perPage = (int)per.SelectedItem; Recalc(true); }
            };
            left.Children.Add(per);
            bar.Children.Add(left);

            Border pill = new Border
            {
                CornerRadius = new CornerRadius(22),
                BorderBrush = Brush("#D5DCE8"),
                BorderThickness = new Thickness(1),
                Background = Brush("#FFFFFF"),
                Padding = new Thickness(8, 4, 8, 4),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(pill, 2);
            StackPanel right = new StackPanel { Orientation = Orientation.Horizontal };
            _back = PageButton("< Back");
            _back.Click += (s, e) => GoTo(_page - 1);
            _next = PageButton("Next >");
            _next.Click += (s, e) => GoTo(_page + 1);
            right.Children.Add(_back);
            right.Children.Add(_numbers);
            right.Children.Add(_next);
            pill.Child = right;
            bar.Children.Add(pill);
            return bar;
        }

        private Button PageButton(string text)
        {
            Button b = new Button { Content = text };
            Style st = _grid.TryFindResource("NdBO.PageBtn") as Style;
            if (st != null) b.Style = st;
            return b;
        }

        private void BuildNumbers()
        {
            _numbers.Children.Clear();
            List<int> show = new List<int>();
            for (int p = 1; p <= _pages; p++)
                if (p == 1 || p == _pages || Math.Abs(p - _page) <= 1) show.Add(p);
            int prev = 0;
            foreach (int p in show)
            {
                if (p - prev > 1)
                    _numbers.Children.Add(new TextBlock { Text = "...", Margin = new Thickness(6, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center, Foreground = Brush("#6B7280"), FontSize = 14 });
                Button b = PageButton(p.ToString());
                if (p == _page) b.Tag = "on";
                int target = p;
                b.Click += (s, e) => GoTo(target);
                _numbers.Children.Add(b);
                prev = p;
            }
            _back.IsEnabled = _page > 1;
            _next.IsEnabled = _page < _pages;
        }

        private static System.Windows.Media.Brush Brush(string hex)
        {
            return (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(hex);
        }
    }
}
