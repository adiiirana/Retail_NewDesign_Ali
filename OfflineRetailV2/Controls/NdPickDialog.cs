using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.Controls
{
    /// <summary>One line of the selection pop-up.</summary>
    public class NdPickItem
    {
        public string Id, Text, Detail, Group;
        public bool On;
    }

    /// <summary>
    /// New design selection pop-up: tick one or more entries, with search, Select all / Clear all and, when the
    /// entries belong to more than one group, a list of groups on the left. It only changes the entries' On flag,
    /// and only when Save is pressed.
    /// </summary>
    public class NdPickDialog : Window
    {
        private class Row : INotifyPropertyChanged
        {
            public NdPickItem Item;             // null for a group heading
            public string Group;
            public bool IsHead { get { return Item == null; } }
            public string Text { get; set; }
            public string Detail { get; set; }
            private bool _on, _open = true;
            public bool On { get { return _on; } set { if (_on == value) return; _on = value; Changed("On"); } }
            public bool Open { get { return _open; } set { if (_open == value) return; _open = value; Changed("Open"); } }
            public event PropertyChangedEventHandler PropertyChanged;
            private void Changed(string p) { PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p)); }
        }

        private class RowTemplates : DataTemplateSelector
        {
            public DataTemplate Head, Line;
            public override DataTemplate SelectTemplate(object item, DependencyObject container)
            {
                Row r = item as Row;
                return r != null && r.IsHead ? Head : Line;
            }
        }

        private const string AllGroups = "\u0001all";
        private static readonly FontFamily Ui = new FontFamily("Segoe UI");
        private readonly List<Row> _rows = new List<Row>();      // every entry, in order
        private readonly List<Row> _heads = new List<Row>();
        private readonly int _max;
        private readonly string _noun;
        private string _group = AllGroups;
        private ListBox _list;
        private TextBox _search;
        private TextBlock _selected, _count, _nothing, _limit;
        private Border _allBox;
        private FrameworkElement _allRow;
        private FullKeyboard _keyboard;
        private bool _keyboardOpen;

        /// <param name="noun">plural, lower case: "taxes"</param>
        /// <param name="max">most entries that can be ticked; 0 = no limit</param>
        /// <returns>true when Save was pressed; the entries' On flags then hold the choice</returns>
        public static bool Pick(Window owner, string title, string subtitle, string icon, string noun, IList<NdPickItem> items, int max = 0)
        {
            FrameworkElement dim = owner != null ? owner.FindName("blurGrid") as FrameworkElement : null;
            if (dim != null) dim.Visibility = Visibility.Visible;
            try
            {
                NdPickDialog d = new NdPickDialog(title, subtitle, icon, noun, items, max);
                if (owner != null && owner.IsVisible) d.Owner = owner;
                return d.ShowDialog() == true;
            }
            finally
            {
                if (dim != null) dim.Visibility = Visibility.Collapsed;
            }
        }

        internal NdPickDialog(string title, string subtitle, string icon, string noun, IList<NdPickItem> items, int max)
        {
            _max = max;
            _noun = noun;
            Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/OfflineRetailV2;component/Resources/NewDesignStyles.xaml", UriKind.Relative) });
            Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/OfflineRetailV2;component/Resources/NewDesignDialogOverrides.xaml", UriKind.Relative) });

            Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/OfflineRetailV2;component/Controls/ModalWindowLightStyle.xaml", UriKind.Relative) });
            Resources[typeof(Border)] = new Style(typeof(Border));      // the app gives every plain Border a padding of 7

            List<string> groups = items.Select(i => i.Group ?? "").Distinct().OrderBy(g => g == "" ? 1 : 0).ThenBy(g => g, StringComparer.CurrentCultureIgnoreCase).ToList();
            bool grouped = groups.Count > 1;
            foreach (string g in grouped ? groups : new List<string> { null })
            {
                if (grouped) _heads.Add(new Row { Group = g, Text = GroupName(g) });
                foreach (NdPickItem i in items)
                    if (!grouped || (i.Group ?? "") == g)
                        _rows.Add(new Row { Item = i, Group = g, Text = i.Text, Detail = i.Detail, On = i.On });
            }

            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            base.Title = title;
            FontFamily = Ui;
            Width = grouped ? 860 : 580;
            Height = grouped || items.Count > 8 ? 660 : items.Count == 0 ? 430 : 480;
            Content = Build(title, subtitle, icon, grouped, groups);
            Refresh();
            PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { e.Handled = true; Finish(false); } };
            Closed += (s, e) => CloseKeyboard();
        }

        private static string GroupName(string g) { return string.IsNullOrEmpty(g) ? "Other" : g; }

        // ---------------- layout ----------------
        private UIElement Build(string title, string subtitle, string icon, bool grouped, List<string> groups)
        {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition());
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DockPanel head = new DockPanel { Margin = new Thickness(22, 18, 18, 16) };
            Button close = new Button { Width = 38, Height = 38, VerticalAlignment = VerticalAlignment.Top, Style = TryFindResource("CloseButtonStyle") as Style, ToolTip = "Close" };
            close.Click += (s, e) => Finish(false);
            DockPanel.SetDock(close, Dock.Right);
            head.Children.Add(close);
            Border tile = new Border { Width = 48, Height = 48, CornerRadius = new CornerRadius(24), Background = Hex("#082F75"), Child = Icon(icon, 20, Brushes.White) };
            head.Children.Add(tile);
            StackPanel words = new StackPanel { Margin = new Thickness(14, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
            words.Children.Add(Label(title, 22, "#111827", true));
            words.Children.Add(Label(subtitle, 13.5, "#4B5563", false));
            head.Children.Add(words);
            root.Children.Add(head);

            Grid body = new Grid();
            Grid.SetRow(body, 1);
            root.Children.Add(body);
            if (_rows.Count == 0)
            {
                StackPanel none = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                none.Children.Add(new Border { Width = 58, Height = 58, CornerRadius = new CornerRadius(29), Background = Hex("#EAF2FD"), Child = Icon(icon, 22, Hex("#082F75")), Margin = new Thickness(0, 0, 0, 14) });
                TextBlock a = Label("No " + _noun + " available.", 15.5, "#111827", true), b = Label("The " + _noun + " you set up will appear here.", 13.5, "#4B5563", false);
                a.HorizontalAlignment = b.HorizontalAlignment = HorizontalAlignment.Center;
                none.Children.Add(a);
                none.Children.Add(b);
                body.Children.Add(Card(none, new Thickness(22, 0, 22, 0)));
            }
            else
            {
                if (grouped)
                {
                    body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(262) });
                    body.ColumnDefinitions.Add(new ColumnDefinition());
                    DockPanel side = new DockPanel { Margin = new Thickness(18, 0, 14, 0) };
                    FrameworkElement find = SearchBox();
                    find.Margin = new Thickness(0, 0, 0, 10);
                    DockPanel.SetDock(find, Dock.Top);
                    side.Children.Add(find);
                    side.Children.Add(GroupList(groups));
                    body.Children.Add(side);
                }
                DockPanel main = new DockPanel { Margin = new Thickness(grouped ? 4 : 22, 0, 22, 0) };
                Grid.SetColumn(main, grouped ? 1 : 0);
                body.Children.Add(main);
                if (!grouped && _rows.Count > 8)
                {
                    FrameworkElement find = SearchBox();
                    find.Margin = new Thickness(0, 0, 0, 10);
                    DockPanel.SetDock(find, Dock.Top);
                    main.Children.Add(find);
                }

                // Selected (n)                 Clear all
                Button clear = LinkButton("");
                clear.Content = Label("Clear all", 13.5, "#082F75", true);
                clear.Click += (s, e) => { foreach (Row r in _rows) r.On = false; Totals(); };
                _selected = Label("", 14, "#0B1F4D", true);
                _selected.VerticalAlignment = VerticalAlignment.Center;
                DockPanel band = new DockPanel();
                DockPanel.SetDock(clear, Dock.Right);
                band.Children.Add(clear);
                band.Children.Add(_selected);
                Border strip = new Border { Background = Hex("#EAF2FD"), CornerRadius = new CornerRadius(8), Height = 42, Padding = new Thickness(14, 0, 6, 0), Child = band };
                DockPanel.SetDock(strip, Dock.Top);
                main.Children.Add(strip);

                // [ ] Select all               53 items      (not with a limit: only a few may be ticked)
                _allBox = new Border();
                DockPanel all = new DockPanel { Height = 44, Background = Brushes.Transparent, Margin = new Thickness(14, 0, 14, 0) };
                _count = Label("", 13, "#6B7280", false);
                _count.VerticalAlignment = VerticalAlignment.Center;
                DockPanel.SetDock(_count, Dock.Right);
                all.Children.Add(_count);
                if (_max == 0)
                {
                    Button tickAll = LinkButton("Select all");
                    tickAll.HorizontalAlignment = HorizontalAlignment.Left;
                    tickAll.Content = AllContent();
                    tickAll.Margin = new Thickness(-8, 0, 0, 0);
                    tickAll.Click += (s, e) => TickAll(Shown().ToList());
                    all.Children.Add(tickAll);
                }
                else
                {
                    _limit = Label("You can choose up to " + _max + ".", 13, "#4B5563", false);
                    _limit.VerticalAlignment = VerticalAlignment.Center;
                    all.Children.Add(_limit);
                }
                _allRow = all;
                DockPanel.SetDock(all, Dock.Top);
                main.Children.Add(all);

                Grid area = new Grid();
                area.Children.Add(RowList());
                _nothing = Label("", 14, "#4B5563", false);
                _nothing.HorizontalAlignment = HorizontalAlignment.Center;
                _nothing.VerticalAlignment = VerticalAlignment.Center;
                _nothing.TextWrapping = TextWrapping.Wrap;
                area.Children.Add(_nothing);
                main.Children.Add(Card(area, new Thickness(0)));
            }

            Grid foot = new Grid { Margin = new Thickness(22, 16, 22, 20), Height = 46 };
            foot.ColumnDefinitions.Add(new ColumnDefinition());
            foot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            foot.ColumnDefinitions.Add(new ColumnDefinition());
            Button cancel = new Button { Style = TryFindResource("CancelButtonStyle") as Style, Content = NdFormHeader.Caption(this, "CANCEL", "Close", "#082F75") };
            cancel.Click += (s, e) => Finish(false);
            Button save = new Button { Style = TryFindResource("SaveButtonStyle") as Style, Content = NdFormHeader.Caption(this, "SAVE", "Check", "#FFFFFF") };
            save.Click += (s, e) => Finish(true);
            Grid.SetColumn(save, 2);
            foot.Children.Add(cancel);
            foot.Children.Add(save);
            Grid.SetRow(foot, 2);
            root.Children.Add(foot);

            return new Border { Background = Brushes.White, CornerRadius = new CornerRadius(18), BorderBrush = Hex("#DCE3EE"), BorderThickness = new Thickness(1), Child = root };
        }

        private FrameworkElement SearchBox()
        {
            _search = new TextBox
            {
                Style = null, BorderThickness = new Thickness(0), Background = Brushes.Transparent, FontFamily = Ui, FontSize = 14, Foreground = Hex("#111827"),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            TextBlock hint = Label("Search " + _noun, 14, "#6B7280", false);
            hint.VerticalAlignment = VerticalAlignment.Center;
            hint.Margin = new Thickness(3, 0, 0, 0);
            hint.IsHitTestVisible = false;
            _search.TextChanged += (s, e) => { hint.Visibility = _search.Text == "" ? Visibility.Visible : Visibility.Collapsed; Refresh(); };
            _search.GotFocus += (s, e) => OpenKeyboard();
            _search.LostFocus += (s, e) => CloseKeyboard();
            DockPanel p = new DockPanel();
            Path icon = Icon("Search", 15, Hex("#082F75"));
            icon.Margin = new Thickness(12, 0, 8, 0);
            p.Children.Add(icon);
            Grid g = new Grid();
            g.Children.Add(hint);
            g.Children.Add(_search);
            p.Children.Add(g);
            return new Border { Height = 40, CornerRadius = new CornerRadius(8), BorderBrush = Hex("#C9D3E3"), BorderThickness = new Thickness(1), Background = Brushes.White, Child = p };
        }

        private FrameworkElement GroupList(List<string> groups)
        {
            StackPanel sp = new StackPanel();
            List<Button> all = new List<Button>();
            foreach (string g in new[] { AllGroups }.Concat(groups))
            {
                string key = g;
                DockPanel line = new DockPanel();
                TextBlock n = Label((key == AllGroups ? _rows.Count : _rows.Count(r => r.Group == key)).ToString(), 12.5, "#6B7280", false);
                n.VerticalAlignment = VerticalAlignment.Center;
                n.Margin = new Thickness(6, 0, 0, 0);
                DockPanel.SetDock(n, Dock.Right);
                line.Children.Add(n);
                line.Children.Add(Icon(key == AllGroups ? "Grid" : "Tag", 15, Hex("#082F75")));
                TextBlock t = Label(key == AllGroups ? "All " + _noun : GroupName(key), 13.5, "#1F2937", false);
                t.Margin = new Thickness(11, 0, 0, 0);
                t.VerticalAlignment = VerticalAlignment.Center;
                t.TextTrimming = TextTrimming.CharacterEllipsis;
                t.ToolTip = t.Text;
                line.Children.Add(t);
                Button b = LinkButton("");
                b.Height = 42;
                b.Margin = new Thickness(0, 0, 0, 4);
                b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                b.Content = line;
                b.Background = key == _group ? Hex("#EAF2FD") : Brushes.Transparent;
                b.Click += (s, e) =>
                {
                    _group = key;
                    foreach (Button x in all) x.Background = x == b ? Hex("#EAF2FD") : Brushes.Transparent;
                    Refresh();
                };
                all.Add(b);
                sp.Children.Add(b);
            }
            return new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, PanningMode = PanningMode.VerticalOnly, Content = sp };
        }

        private const string Ns = "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"";
        private const string Box =
            "<Border x:Name=\"box\" Width=\"22\" Height=\"22\" CornerRadius=\"5\" Padding=\"0\" BorderThickness=\"1.6\" BorderBrush=\"#5B6B8C\" Background=\"#FFFFFF\" VerticalAlignment=\"Center\"{0}>" +
            "<Path x:Name=\"tick\" Data=\"M1,6 L5,10 L13,1\" Stroke=\"#FFFFFF\" StrokeThickness=\"2.2\" StrokeStartLineCap=\"Round\" StrokeEndLineCap=\"Round\" StrokeLineJoin=\"Round\" Stretch=\"Uniform\" Width=\"12\" Height=\"9\" Visibility=\"Collapsed\"/></Border>";
        private const string Ticked = "<DataTrigger Binding=\"{Binding On}\" Value=\"True\"><Setter TargetName=\"box\" Property=\"Background\" Value=\"#082F75\"/><Setter TargetName=\"box\" Property=\"BorderBrush\" Value=\"#082F75\"/><Setter TargetName=\"tick\" Property=\"Visibility\" Value=\"Visible\"/></DataTrigger>";
        private const string Txt = " FontFamily=\"Segoe UI\" VerticalAlignment=\"Center\" TextTrimming=\"CharacterEllipsis\"";

        private ListBox RowList()
        {
            RowTemplates sel = new RowTemplates
            {
                Line = (DataTemplate)XamlReader.Parse("<DataTemplate " + Ns + "><DockPanel Height=\"44\" Margin=\"14,0,14,0\">" + Box.Replace("{0}", "") +
                    "<TextBlock DockPanel.Dock=\"Right\" Text=\"{Binding Detail}\" FontSize=\"13\" Foreground=\"#6B7280\" Margin=\"12,0,0,0\" MaxWidth=\"170\"" + Txt + "/>" +
                    "<TextBlock Text=\"{Binding Text}\" FontSize=\"14\" Foreground=\"#1F2937\" Margin=\"14,0,0,0\"" + Txt + "/></DockPanel>" +
                    "<DataTemplate.Triggers>" + Ticked + "</DataTemplate.Triggers></DataTemplate>"),
                Head = (DataTemplate)XamlReader.Parse("<DataTemplate " + Ns + "><Border Padding=\"0\" Background=\"#F6F8FC\"><DockPanel Height=\"44\" Margin=\"14,0,14,0\">" + Box.Replace("{0}", " Tag=\"box\" DockPanel.Dock=\"Right\"") +
                    "<Path x:Name=\"arrow\" Data=\"M0,6 L6,0 L12,6\" Stroke=\"#082F75\" StrokeThickness=\"2\" StrokeStartLineCap=\"Round\" StrokeEndLineCap=\"Round\" Stretch=\"Uniform\" Width=\"11\" Height=\"8\" VerticalAlignment=\"Center\" RenderTransformOrigin=\"0.5,0.5\"/>" +
                    "<TextBlock Text=\"{Binding Text}\" FontSize=\"14\" FontWeight=\"SemiBold\" Foreground=\"#0B1F4D\" Margin=\"14,0,10,0\"" + Txt + "/></DockPanel></Border>" +
                    "<DataTemplate.Triggers>" + Ticked + "<DataTrigger Binding=\"{Binding Open}\" Value=\"False\"><Setter TargetName=\"arrow\" Property=\"RenderTransform\"><Setter.Value><RotateTransform Angle=\"180\"/></Setter.Value></Setter></DataTrigger></DataTemplate.Triggers></DataTemplate>")
            };
            Style item = (Style)XamlReader.Parse("<Style " + Ns + " TargetType=\"ListBoxItem\"><Setter Property=\"HorizontalContentAlignment\" Value=\"Stretch\"/><Setter Property=\"FocusVisualStyle\" Value=\"{x:Null}\"/><Setter Property=\"Cursor\" Value=\"Hand\"/>" +
                "<Setter Property=\"Template\"><Setter.Value><ControlTemplate TargetType=\"ListBoxItem\"><Border x:Name=\"bd\" Padding=\"0\" Background=\"Transparent\" BorderBrush=\"#EEF1F6\" BorderThickness=\"0,0,0,1\"><ContentPresenter/></Border>" +
                "<ControlTemplate.Triggers><Trigger Property=\"IsMouseOver\" Value=\"True\"><Setter TargetName=\"bd\" Property=\"Background\" Value=\"#F6F9FE\"/></Trigger><Trigger Property=\"IsKeyboardFocused\" Value=\"True\"><Setter TargetName=\"bd\" Property=\"Background\" Value=\"#EAF2FD\"/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>");
            _list = new ListBox
            {
                Style = null, BorderThickness = new Thickness(0), Background = Brushes.Transparent, ItemTemplateSelector = sel, ItemContainerStyle = item, Margin = new Thickness(1, 6, 1, 6)
            };
            ScrollViewer.SetHorizontalScrollBarVisibility(_list, ScrollBarVisibility.Disabled);
            ScrollViewer.SetPanningMode(_list, PanningMode.VerticalOnly);
            VirtualizingPanel.SetVirtualizationMode(_list, VirtualizationMode.Recycling);
            _list.MouseLeftButtonUp += (s, e) =>
            {
                FrameworkElement src = e.OriginalSource as FrameworkElement;
                Row r = src != null ? src.DataContext as Row : null;
                if (r == null) return;
                bool onBox = false;
                for (DependencyObject d = src; d != null && !(d is ListBoxItem); d = VisualTreeHelper.GetParent(d))
                    if (d is FrameworkElement && "box".Equals(((FrameworkElement)d).Tag)) onBox = true;
                Use(r, onBox);
            };
            _list.PreviewKeyDown += (s, e) =>
            {
                Row r = _list.SelectedItem as Row;
                if (e.Key != Key.Space || r == null) return;
                e.Handled = true;
                Use(r, true);
            };
            return _list;
        }

        // ---------------- behaviour ----------------
        /// <summary>A heading opens / closes its group, its box ticks the whole group; a line ticks itself.</summary>
        private void Use(Row r, bool onBox)
        {
            if (!r.IsHead)
            {
                if (!r.On && _max > 0 && _rows.Count(x => x.On) >= _max)
                {
                    if (_limit != null) { _limit.FontWeight = FontWeights.SemiBold; _limit.Foreground = Hex("#082F75"); _limit.Text = "You can choose up to " + _max + ". Untick one first."; }
                    return;
                }
                r.On = !r.On;
                Totals();
            }
            else if (onBox && _max == 0) TickAll(Shown().Where(x => x.Group == r.Group).ToList());
            else
            {
                r.Open = !r.Open;
                Refresh();
            }
        }

        private void TickAll(List<Row> rows)
        {
            bool on = rows.Any(r => !r.On);
            foreach (Row r in rows) r.On = on;
            Totals();
        }

        // the lines that match the search box and the chosen group
        private IEnumerable<Row> Shown()
        {
            string find = _search != null ? _search.Text.Trim() : "";
            return _rows.Where(r => (_group == AllGroups || r.Group == _group) &&
                (find == "" || Has(r.Text, find) || Has(r.Detail, find)));
        }

        private static bool Has(string s, string find)
        {
            return s != null && s.IndexOf(find, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void Refresh()
        {
            if (_list == null) return;
            List<Row> shown = Shown().ToList(), lines = shown;
            if (_heads.Count > 0)
            {
                lines = new List<Row>();
                foreach (Row h in _heads)
                {
                    List<Row> mine = shown.Where(r => r.Group == h.Group).ToList();
                    if (mine.Count == 0) continue;
                    lines.Add(h);
                    if (h.Open) lines.AddRange(mine);
                }
            }
            _list.ItemsSource = lines;
            _nothing.Text = shown.Count > 0 ? "" : "Nothing matches \"" + (_search != null ? _search.Text.Trim() : "") + "\".";
            _count.Text = shown.Count == 1 ? "1 item" : shown.Count + " items";
            Totals();
        }

        private void Totals()
        {
            int n = _rows.Count(r => r.On);
            _selected.Text = _max > 0 ? "Selected (" + n + " of " + _max + ")" : "Selected (" + n + ")";
            if (_limit != null && n < _max) { _limit.Text = "You can choose up to " + _max + "."; _limit.FontWeight = FontWeights.Normal; _limit.Foreground = Hex("#4B5563"); }
            List<Row> shown = Shown().ToList();
            foreach (Row h in _heads)
            {
                List<Row> mine = shown.Where(r => r.Group == h.Group).ToList();
                h.On = mine.Count > 0 && mine.All(r => r.On);
            }
            bool all = shown.Count > 0 && shown.All(r => r.On);
            _allBox.Background = all ? Hex("#082F75") : Brushes.White;
            _allBox.BorderBrush = Hex(all ? "#082F75" : "#5B6B8C");
        }

        private void Finish(bool save)
        {
            if (save) foreach (Row r in _rows) r.Item.On = r.On;
            CloseKeyboard();
            if (IsVisible) DialogResult = save;
        }

        // ---------------- touch keyboard: same setting and place as the other back-office forms ----------------
        private void OpenKeyboard()
        {
            if (!IsLoaded || _keyboardOpen || Settings.UseTouchKeyboardInAdmin == "N") return;
            Point at = _search.PointToScreen(new Point(0, 0));
            Rect area = SystemParameters.WorkArea;
            _keyboard = new FullKeyboard { Width = 800, Height = 320, IsWindow = true, calledform = this };
            _keyboard.Left = (int)((area.Width - 800) / 2);
            _keyboard.Top = at.Y + 45 + 320 > area.Height ? at.Y - 35 - 320 : at.Y + 45;
            _keyboard.Closing += (s, e) => { if (_keyboardOpen) _keyboardOpen = false; else e.Cancel = true; };
            _keyboard.Show();
            _keyboardOpen = true;
        }

        private void CloseKeyboard()
        {
            FullKeyboard k = _keyboard;
            _keyboard = null;
            if (k != null && _keyboardOpen) k.Close();
        }

        // ---------------- small parts ----------------
        private object AllContent()
        {
            _allBox = new Border { Width = 22, Height = 22, CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1.6), Child = new Path
            {
                Data = Geometry.Parse("M1,6 L5,10 L13,1"), Stroke = Brushes.White, StrokeThickness = 2.2, Stretch = Stretch.Uniform, Width = 12, Height = 9,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
            } };
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(_allBox);
            TextBlock t = Label("Select all", 14, "#0B1F4D", true);
            t.Margin = new Thickness(12, 0, 0, 0);
            t.VerticalAlignment = VerticalAlignment.Center;
            sp.Children.Add(t);
            return sp;
        }

        private static Border Card(UIElement child, Thickness margin)
        {
            return new Border { Background = Brushes.White, BorderBrush = Hex("#DCE3EE"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Margin = margin, Child = child };
        }

        private static Button LinkButton(string text)
        {
            Button b = new Button { Content = text, Cursor = Cursors.Hand, Focusable = false, Background = Brushes.Transparent, FontFamily = Ui, FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = Hex("#082F75"), Height = 36 };
            b.Style = (Style)XamlReader.Parse("<Style " + Ns + " TargetType=\"Button\"><Setter Property=\"Template\"><Setter.Value><ControlTemplate TargetType=\"Button\"><Border x:Name=\"bd\" Background=\"{TemplateBinding Background}\" CornerRadius=\"8\" Padding=\"8,0\">" +
                "<ContentPresenter HorizontalAlignment=\"{TemplateBinding HorizontalContentAlignment}\" VerticalAlignment=\"Center\"/></Border><ControlTemplate.Triggers><Trigger Property=\"IsMouseOver\" Value=\"True\"><Setter TargetName=\"bd\" Property=\"Background\" Value=\"#E3EBF7\"/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>");
            return b;
        }

        private Path Icon(string name, double size, Brush stroke)
        {
            return NdFormHeader.Icon(this, name, size, stroke);
        }

        private static TextBlock Label(string text, double size, string colour, bool bold)
        {
            return new TextBlock { Text = text, Style = null, FontFamily = Ui, FontSize = size, Foreground = Hex(colour), FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal, TextTrimming = TextTrimming.CharacterEllipsis };
        }

        private static Brush Hex(string c) { return NdFormHeader.Hex(c); }
    }
}
