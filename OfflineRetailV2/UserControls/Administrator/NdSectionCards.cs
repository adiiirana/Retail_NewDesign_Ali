using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// New design: turns the section strips of a form column (a Border heading in a Grid row, its fields in
    /// the rows below) into white cards with an icon, the heading and an open/close arrow. The fields keep
    /// their place, names and visibility: closing a section only limits its rows' height, and moving the
    /// focus to a field inside a closed section opens it again.
    /// </summary>
    public static class NdSectionCards
    {
        private static readonly Dictionary<string, string> Icons = new Dictionary<string, string>
        {
            { "Basics", "Tag" }, { "Pricing", "Coins" }, { "Tax", "Percent" }, { "Stock", "Layers" }, { "Photo", "Grid" }, { "Visibility", "Monitor" },
            { "General Details", "NoteEdit" }, { "POS Screen Details", "Monitor" }, { "Style", "Edit" }, { "Product Parameters", "Sliders" },
            { "Fees Type & Rate", "Coins" }, { "Restricted Discount", "Lock" }
        };

        // icons of the cards on the Add / Edit Product tabs (attached by name, so not part of the list above)
        private static readonly Dictionary<string, string> MoreIcons = new Dictionary<string, string>
        {
            { "Options", "Sliders" }, { "Printers & Others", "Printer" }, { "Weighted info.", "Tag" }, { "Miscellaneous", "List" }, { "Notes", "NoteEdit" },
            { "Vendor", "Store" }, { "POS Screen Style", "Monitor" }, { "Rent Rates", "Clock" }, { "Minimum & Deposit", "Wallet" }, { "Sales", "BarChart" },
            { "Rent", "Calendar" }, { "Repair", "Refresh" }, { "Purchase", "Cart" }, { "Sale Price", "Tag" }, { "Future Price", "Calendar" }, { "Mix and Match", "Layers" }, { "G/L Accounts", "Wallet" }
        };

        /// <summary>Every form column that has one of the known section headings.</summary>
        public static void AttachAll(DependencyObject form)
        {
            foreach (Grid g in NdListDecorator.FindAll<Border>(form).Where(b => b.Child is TextBlock && b.Parent is Grid && Icons.ContainsKey(((TextBlock)b.Child).Text))
                .Select(b => (Grid)b.Parent).Distinct().ToList()) Attach(g);
        }

        /// <param name="column">Grid whose section headings are Borders holding one TextBlock</param>
        /// <param name="large">larger heading without the line beside it (Add / Edit Product)</param>
        public static void Attach(Grid column, bool large = false)
        {
            if (column == null || column.RowDefinitions.Count == 0) return;
            List<Border> heads = column.Children.OfType<Border>().Where(b => b.Child is TextBlock)
                .OrderBy(b => Grid.GetRow(b)).ToList();
            int cols = Math.Max(1, column.ColumnDefinitions.Count);
            for (int i = 0; i < heads.Count; i++)
            {
                int first = Grid.GetRow(heads[i]);
                int last = (i + 1 < heads.Count ? Grid.GetRow(heads[i + 1]) : column.RowDefinitions.Count) - 1;
                Section(column, heads[i], first, last, cols, large);
            }
        }

        private static void Section(Grid column, Border head, int first, int last, int cols, bool large)
        {
            TextBlock title = (TextBlock)head.Child;
            head.Child = null;
            Path arrow = Icon(column, "ChevronDown", 10);
            arrow.Margin = new Thickness(8, 0, 4, 0);
            arrow.RenderTransformOrigin = new Point(0.5, 0.5);
            string icon;
            if (!Icons.TryGetValue(title.Text, out icon) && !MoreIcons.TryGetValue(title.Text, out icon)) icon = "List";
            Border tile = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(7), Background = Brush("#EAF2FD"), Child = Icon(column, icon, 13) };
            title.Margin = new Thickness(10, 0, 10, 0);
            Rectangle rule = new Rectangle { Height = 1, Fill = Brush("#E2E6EE"), VerticalAlignment = VerticalAlignment.Center };
            DockPanel row = new DockPanel { Margin = new Thickness(4, 0, 4, 0), Background = Brushes.Transparent };
            DockPanel.SetDock(arrow, Dock.Right);
            row.Children.Add(tile);
            row.Children.Add(title);
            row.Children.Add(arrow);
            row.Children.Add(rule);
            if (large)
            {
                head.Height = 42;
                rule.Fill = Brushes.Transparent;
                title.FontFamily = new FontFamily("Segoe UI");
                title.FontWeight = FontWeights.Bold;
                title.FontSize = 16;
                title.Foreground = Brush("#071B49");
            }
            head.Child = row;
            head.Background = Brushes.Transparent;
            head.Cursor = Cursors.Hand;
            Grid.SetColumnSpan(head, cols);

            // the card itself, behind the heading and its fields
            Border card = new Border
            {
                Background = Brushes.White, BorderBrush = Brush("#DCE3EE"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                Margin = large ? new Thickness(-10, 0, -10, -10) : new Thickness(-6, 0, -6, -7), IsHitTestVisible = false
            };
            Grid.SetRow(card, first);
            Grid.SetRowSpan(card, last - first + 1);
            Grid.SetColumnSpan(card, cols);
            Panel.SetZIndex(card, -1);
            card.SetBinding(UIElement.VisibilityProperty, new Binding("Visibility") { Source = head });     // a section that is not shown has no card
            column.Children.Add(card);

            // the spacer row before the next card stays open, so closed cards do not touch
            int lastField = last > first && last < column.RowDefinitions.Count - 1 ? last - 1 : last;
            if (lastField < last) Grid.SetRowSpan(card, Math.Max(1, last - first));
            Action<bool> open = show =>
            {
                for (int r = first + 1; r <= lastField; r++)
                {
                    if (show) column.RowDefinitions[r].ClearValue(RowDefinition.MaxHeightProperty);
                    else column.RowDefinitions[r].MaxHeight = 0;
                }
                arrow.RenderTransform = show ? new RotateTransform(180) : Transform.Identity;
                head.ToolTip = show ? "Close this section" : "Open this section";
                head.Tag = show;
            };
            open(true);
            head.MouseLeftButtonUp += (s, e) => open(!(bool)head.Tag);
            foreach (UIElement el in column.Children)
            {
                int r = Grid.GetRow(el);
                if (el == card || el == head || r <= first || r > lastField) continue;
                el.IsKeyboardFocusWithinChanged += (s, e) => { if ((bool)e.NewValue && !(bool)head.Tag) open(true); };
            }
        }

        /// <summary>Puts a button in a card's heading, beside the open/close arrow.</summary>
        public static void AddButton(Border head, Button button)
        {
            DockPanel row = head.Child as DockPanel;
            if (row == null) return;
            DockPanel.SetDock(button, Dock.Right);
            row.Children.Insert(row.Children.Count - 1, button);
        }

        private static Path Icon(FrameworkElement host, string name, double size)
        {
            Path p = new Path
            {
                Data = host.TryFindResource("ND.Icon." + name) as Geometry, Style = host.TryFindResource("ND.IconPath") as Style,
                Width = size, Height = size, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            p.Stroke = Brush("#082F75");
            return p;
        }

        private static Brush Brush(string c)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));
        }
    }
}
