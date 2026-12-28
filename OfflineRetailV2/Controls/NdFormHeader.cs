using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DevExpress.Xpf.Editors;

namespace OfflineRetailV2.Controls
{
    /// <summary>
    /// New design header for the back-office forms: a navy tile with the page's own icon, the title and a line under
    /// it. Small forms (compact) also get their buttons side by side at the bottom and the X inside the card.
    /// The form's own title, buttons and their click code are kept; they are only moved.
    /// </summary>
    public static class NdFormHeader
    {
        public static void Attach(Window form, string icon, string subtitle, bool compact = false)
        {
            TextBlock title = form.FindName("Title") as TextBlock;
            StackPanel left = title != null ? title.Parent as StackPanel : null;
            Grid header = left != null ? left.Parent as Grid : null;
            Grid root = header != null ? header.Parent as Grid : null;
            ModalWindow frame = form.FindName("ModalWindow") as ModalWindow;
            Grid actions = header != null ? header.Children.OfType<Grid>().FirstOrDefault(g => g.Children.OfType<Button>().Any()) : null;
            if (root == null || frame == null || actions == null) return;

            Border tile = left.Children.OfType<Border>().FirstOrDefault();
            if (tile != null)
            {
                tile.Background = Hex("#082F75");
                tile.Width = tile.Height = compact ? 46 : 42;
                tile.CornerRadius = new CornerRadius(compact ? 23 : 11);
                tile.Child = Icon(frame, icon, 19, Brushes.White);
            }
            int at = left.Children.IndexOf(title);
            left.Children.Remove(title);
            StackPanel words = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            words.Children.Add(title);
            words.Children.Add(new TextBlock
            {
                Text = subtitle, Style = null, FontFamily = new FontFamily("Segoe UI"), FontSize = 13, Foreground = Hex("#4B5563"), Margin = new Thickness(10, 0, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis
            });
            left.Children.Insert(at, words);

            foreach (Button b in actions.Children.OfType<Button>())
            {
                string text = b.Content as string;
                if (text == "CANCEL") b.Content = Caption(frame, text, "Close", "#082F75");
                else if (text == "SAVE" || text == "DONE") b.Content = Caption(frame, text, "Check", "#FFFFFF");
            }
            if (!compact || form.SizeToContent != SizeToContent.Manual) return;

            // buttons at the bottom, sharing the width; the X takes their place in the header
            header.Children.Remove(actions);
            header.Margin = new Thickness(header.Margin.Left, header.Margin.Top, 44, header.Margin.Bottom);
            frame.CloseInside = true;
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(actions, root.RowDefinitions.Count - 1);
            actions.HorizontalAlignment = HorizontalAlignment.Stretch;
            actions.Margin = new Thickness(0, 14, 0, 4);
            foreach (Button b in actions.Children.OfType<Button>())
            {
                actions.ColumnDefinitions[Grid.GetColumn(b)].Width = new GridLength(1, GridUnitType.Star);
                b.Width = double.NaN;
                b.Height = 44;
                b.HorizontalAlignment = HorizontalAlignment.Stretch;
            }
            root.Children.Add(actions);
            form.Height += 66;
        }

        /// <summary>Button text with a small icon after it.</summary>
        internal static object Caption(FrameworkElement host, string text, string icon, string colour)
        {
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(new TextBlock { Text = text, Style = null, FontFamily = new FontFamily("Segoe UI"), FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = Hex(colour), VerticalAlignment = VerticalAlignment.Center });
            Path p = Icon(host, icon, 10, Hex(colour));
            p.StrokeThickness = 2;
            p.Margin = new Thickness(9, 0, 0, 0);
            sp.Children.Add(p);
            return sp;
        }

        internal static Path Icon(FrameworkElement host, string name, double size, Brush stroke)
        {
            Path p = new Path { Width = size, Height = size, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            p.SetResourceReference(Path.DataProperty, "ND.Icon." + name);
            p.SetResourceReference(FrameworkElement.StyleProperty, "ND.IconPath");
            p.Stroke = stroke;
            return p;
        }

        internal static Brush Hex(string c)
        {
            SolidColorBrush b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));
            b.Freeze();
            return b;
        }
    }

    /// <summary>
    /// Drop-down fields: the theme draws its arrow on a grey button. This only recolours that button (white, navy
    /// arrow); the button itself and what it does stay as they are.
    /// </summary>
    public static class NdDropArrow
    {
        public static readonly DependencyProperty FlatProperty = DependencyProperty.RegisterAttached("Flat", typeof(bool), typeof(NdDropArrow), new PropertyMetadata(false, OnFlat));
        public static bool GetFlat(DependencyObject o) { return (bool)o.GetValue(FlatProperty); }
        public static void SetFlat(DependencyObject o, bool v) { o.SetValue(FlatProperty, v); }

        private static void OnFlat(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            BaseEdit edit = o as BaseEdit;
            if (edit == null) return;
            edit.Loaded -= Loaded;
            edit.IsVisibleChanged -= Shown;
            if (!(bool)e.NewValue) return;
            edit.Loaded += Loaded;
            edit.IsVisibleChanged += Shown;      // fields on a tab that is opened later
        }

        private static void Loaded(object s, RoutedEventArgs e) { Later((BaseEdit)s); }
        private static void Shown(object s, DependencyPropertyChangedEventArgs e) { if ((bool)e.NewValue) Later((BaseEdit)s); }

        private static void Later(BaseEdit edit)
        {
            if (edit.EditMode == EditMode.Standalone)
                edit.Dispatcher.BeginInvoke(new System.Action(() => Recolour(edit)), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        internal static void Recolour(DependencyObject d)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
            {
                DependencyObject c = VisualTreeHelper.GetChild(d, i);
                Border b = c as Border;
                if (b != null && (b.Name == "DefaultState" || b.Name == "HoverState"))
                {
                    b.Background = b.Name == "HoverState" ? NdFormHeader.Hex("#EAF2FD") : Brushes.Transparent;
                    b.BorderBrush = Brushes.Transparent;
                    b.CornerRadius = new CornerRadius(6);
                    continue;
                }
                Path p = c as Path;
                ContentPresenter host = p != null ? VisualTreeHelper.GetParent(p) as ContentPresenter : null;
                if (host != null && host.Name == "Glyph")
                {
                    if (p.Fill != null) p.Fill = NdFormHeader.Hex("#082F75");
                    if (p.Stroke != null) p.Stroke = NdFormHeader.Hex("#082F75");
                }
                Recolour(c);
            }
        }
    }
}
