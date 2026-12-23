using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Approved back-office Add / Edit flow (Back_Office_Design_Rating.docx, Add Product / Add Bar Product /
    /// Add Menu Category): a full form opens inside the admin page area, so the sidebar stays in view, and
    /// its tabs become one scrolling page of collapsible sections (navy icon tile, title, divider, chevron).
    /// Small dialogs (pickers, Add Product Type style) stay as compact popups over the dimmed list.
    /// Applied at runtime to every form window opened while the admin shell is on screen; the forms' own
    /// code is unchanged (tab clicks are replayed so tab-dependent code still runs).
    /// </summary>
    public static class NdFormFlow
    {
        /// <summary>Forms designed at least this wide are full forms; narrower ones are compact popups.</summary>
        private const double FullFormWidth = 900;

        private static bool _registered;

        /// <summary>In-page forms with collapsible sections. Off: forms open as modal popups with tabs.</summary>
        public static bool Enabled = false;

        public static void Register()
        {
            // switched off on request: Add / Edit forms stay modal popups with their tabs
            if (!Enabled || _registered) return;
            _registered = true;
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(Window_Loaded));
        }

        private static void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Window w = sender as Window;
            if (w == null || e.OriginalSource != w || w is MainWindow) return;
            frm_MainAdmin shell = frm_MainAdmin.NdActive;
            if (shell == null || !shell.IsVisible) return;
            if (double.IsNaN(w.Width) || w.Width < FullFormWidth) return;
            try
            {
                if (!FitToPage(w, shell)) return;
                w.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() =>
                {
                    try { TabsToSections(w); } catch { }
                }));
            }
            catch { }
        }

        // the form takes the admin page area: sidebar and top bar stay visible and undimmed
        private static bool FitToPage(Window w, frm_MainAdmin shell)
        {
            FrameworkElement page = shell.bdPage;
            PresentationSource src = PresentationSource.FromVisual(page);
            if (src == null || src.CompositionTarget == null || page.ActualWidth <= 0) return false;
            Matrix m = src.CompositionTarget.TransformFromDevice;
            Point tl = m.Transform(page.PointToScreen(new Point(0, 0)));
            Point br = m.Transform(page.PointToScreen(new Point(page.ActualWidth, page.ActualHeight)));

            w.SizeToContent = SizeToContent.Manual;
            w.WindowState = WindowState.Normal;
            w.MinWidth = 0; w.MinHeight = 0;
            w.MaxWidth = double.PositiveInfinity; w.MaxHeight = double.PositiveInfinity;
            w.WindowStartupLocation = WindowStartupLocation.Manual;
            w.Left = tl.X - 6;
            w.Top = tl.Y - 6;
            w.Width = br.X - tl.X + 12;
            w.Height = br.Y - tl.Y + 12;

            MainWindow mw = Application.Current != null ? Application.Current.MainWindow as MainWindow : null;
            if (mw != null && mw.blurGrid != null) mw.blurGrid.Visibility = Visibility.Collapsed;
            return true;
        }

        private static void TabsToSections(Window w)
        {
            TabControl tc = NdListDecorator.FindFirst<TabControl>(w);
            if (tc == null || tc.Items.Count < 2) return;
            Panel host = tc.Parent as Panel;
            if (host == null) return;

            FrameworkElement sel = tc.SelectedContent as FrameworkElement;
            double bodyH = sel != null && sel.ActualHeight > 120 ? sel.ActualHeight : tc.ActualHeight - 60;
            bodyH = Math.Max(380, bodyH);

            StackPanel stack = new StackPanel { Margin = new Thickness(0, 0, 6, 0) };
            ScrollViewer sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = tc.Margin,
                Content = stack
            };
            Grid.SetRow(sv, Grid.GetRow(tc)); Grid.SetColumn(sv, Grid.GetColumn(tc));
            Grid.SetRowSpan(sv, Grid.GetRowSpan(tc)); Grid.SetColumnSpan(sv, Grid.GetColumnSpan(tc));

            Dictionary<TabItem, Action<bool>> expanders = new Dictionary<TabItem, Action<bool>>();
            Dictionary<TabItem, FrameworkElement> cards = new Dictionary<TabItem, FrameworkElement>();
            bool first = true;
            foreach (object o in tc.Items)
            {
                TabItem ti = o as TabItem;
                if (ti == null) continue;
                object content = ti.Content;
                ti.Content = null;
                UIElement body = content as UIElement ?? new ContentControl { Content = content };

                bool open = first && ti.Visibility == Visibility.Visible;
                if (ti.Visibility == Visibility.Visible) first = false;
                FrameworkElement card = Section(w, tc, ti, HeaderText(ti.Header), body, bodyH, open, expanders);
                cards[ti] = card;
                stack.Children.Add(card);
            }

            // the form's own code switches tabs (e.g. back to General on a validation error): open and show it
            tc.SelectionChanged += (s, e) =>
            {
                if (e.OriginalSource != tc) return;
                TabItem ti = tc.SelectedItem as TabItem;
                Action<bool> ex;
                if (ti != null && expanders.TryGetValue(ti, out ex))
                {
                    ex(true);
                    cards[ti].BringIntoView();
                }
            };

            int idx = host.Children.IndexOf(tc);
            tc.Visibility = Visibility.Collapsed;
            host.Children.Insert(idx + 1, sv);
        }

        private static FrameworkElement Section(Window w, TabControl tc, TabItem ti, string title, UIElement body, double bodyH,
                                                bool open, Dictionary<TabItem, Action<bool>> expanders)
        {
            Border card = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                BorderBrush = Brush("#E3E7EF"),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 12),
                Padding = new Thickness(18, 10, 18, 12)
            };
            card.SetBinding(UIElement.VisibilityProperty, new Binding("Visibility") { Source = ti });

            StackPanel inner = new StackPanel();
            card.Child = inner;

            Grid head = new Grid { Height = 52, Background = Brushes.Transparent, Cursor = Cursors.Hand };
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border tile = new Border { Width = 36, Height = 36, CornerRadius = new CornerRadius(9), Background = Brush("#2E3A5C") };
            Path icon = new Path
            {
                Data = w.TryFindResource("ND.Icon." + IconFor(title)) as Geometry,
                Stroke = Brushes.White,
                StrokeThickness = 1.9,
                Width = 17,
                Height = 17,
                Stretch = Stretch.Uniform,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            tile.Child = icon;
            head.Children.Add(tile);

            TextBlock tb = new TextBlock
            {
                Text = title,
                FontFamily = new FontFamily("Segoe UI"),
                FontWeight = FontWeights.SemiBold,
                FontSize = 17,
                Foreground = Brush("#111827"),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 14, 0)
            };
            Grid.SetColumn(tb, 1);
            head.Children.Add(tb);

            Rectangle line = new Rectangle { Height = 1, Fill = Brush("#E5E7EB"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
            Grid.SetColumn(line, 2);
            head.Children.Add(line);

            RotateTransform rot = new RotateTransform(open ? 0 : 180);
            Path chevron = new Path
            {
                Data = Geometry.Parse("M6,15 L12,9 L18,15"),
                Stroke = Brush("#111827"),
                StrokeThickness = 2.4,
                Width = 14,
                Height = 14,
                Stretch = Stretch.Uniform,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                VerticalAlignment = VerticalAlignment.Center,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = rot,
                Margin = new Thickness(0, 0, 4, 0)
            };
            Grid.SetColumn(chevron, 3);
            head.Children.Add(chevron);
            inner.Children.Add(head);

            Border bodyHost = new Border
            {
                Height = bodyH,
                Margin = new Thickness(0, 8, 0, 0),
                Child = body,
                Visibility = open ? Visibility.Visible : Visibility.Collapsed
            };
            inner.Children.Add(bodyHost);

            Action<bool> setOpen = (isOpen) =>
            {
                bodyHost.Visibility = isOpen ? Visibility.Visible : Visibility.Collapsed;
                rot.Angle = isOpen ? 0 : 180;
            };
            expanders[ti] = setOpen;

            head.MouseLeftButtonUp += (s, e) =>
            {
                if (bodyHost.Visibility == Visibility.Visible) { setOpen(false); return; }
                // replay the tab click: select it, then the tab's own click code (it may refuse, e.g. "save first")
                tc.SelectedItem = ti;
                ti.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
                { RoutedEvent = UIElement.PreviewMouseLeftButtonUpEvent, Source = ti });
                tc.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
                { RoutedEvent = UIElement.MouseLeftButtonUpEvent, Source = tc });
                if (tc.SelectedItem == ti) setOpen(true);
            };
            return card;
        }

        private static string HeaderText(object header)
        {
            if (header == null) return "";
            if (header is string) return (string)header;
            TextBlock t = header as TextBlock;
            if (t != null) return t.Text;
            DependencyObject d = header as DependencyObject;
            if (d != null)
            {
                TextBlock inner = NdListDecorator.FindFirst<TextBlock>(d);
                if (inner != null) return inner.Text;
            }
            return header.ToString();
        }

        private static string IconFor(string title)
        {
            string t = (title ?? "").ToLowerInvariant();
            if (t.Contains("general") || t.Contains("basic")) return "Layers";
            if (t.Contains("vendor")) return "Store";
            if (t.Contains("rental")) return "Clock";
            if (t.Contains("history")) return "History";
            if (t.Contains("price") || t.Contains("sale")) return "Tag";
            if (t.Contains("link")) return "Swap";
            if (t.Contains("scale")) return "Barcode";
            if (t.Contains("question")) return "Help";
            if (t.Contains("tax")) return "Percent";
            if (t.Contains("address") || t.Contains("contact")) return "Person";
            if (t.Contains("setting") || t.Contains("option")) return "Sliders";
            if (t.Contains("other") || t.Contains("detail")) return "List";
            return "Grid";
        }

        private static Brush Brush(string hex)
        {
            return (Brush)new BrushConverter().ConvertFromString(hex);
        }
    }
}
