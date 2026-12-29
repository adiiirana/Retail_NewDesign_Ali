using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DevExpress.Xpf.Grid;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// New design: the small tables inside a form. Columns share the whole width, rows start right under their
    /// headings, and a scroll bar is there only when there are more rows than fit.
    /// </summary>
    public static class NdFormTable
    {
        public const double RowHeight = 36;

        public static void Apply(params GridControl[] grids)
        {
            foreach (GridControl g in grids) Apply(g);
        }

        private static void Apply(GridControl grid)
        {
            TableView view = grid.View as TableView;
            if (view == null) return;
            // a "*" column takes the free width; without one, all columns stretch together
            view.AutoWidth = !grid.Columns.Any(c => c.Visible && c.Width.IsStar);
            Style heading = new Style(typeof(ContentControl));
            heading.Setters.Add(new Setter(Control.ForegroundProperty, new SolidColorBrush(Color.FromRgb(0x37, 0x41, 0x51))));
            heading.Setters.Add(new Setter(Control.FontFamilyProperty, new FontFamily("Segoe UI")));
            heading.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.SemiBold));
            heading.Setters.Add(new Setter(Control.FontSizeProperty, 13.0));
            foreach (GridColumn c in grid.Columns) c.ColumnHeaderContentStyle = heading;
            view.RowMinHeight = RowHeight;
            view.ShowVerticalLines = false;
            view.HorizontalScrollbarVisibility = ScrollBarVisibility.Hidden;
            view.VerticalScrollbarVisibility = ScrollBarVisibility.Auto;
            grid.BorderBrush = new SolidColorBrush(Color.FromRgb(0xDC, 0xE3, 0xEE));

            // the rows only exist once the tab has been opened and the table filled
            EventHandler tidy = null;
            tidy = (s, e) => { if (RemoveRowsPadding(grid)) grid.LayoutUpdated -= tidy; };
            grid.LayoutUpdated += tidy;
        }

        /// <summary>
        /// The app gives every plain Border a padding of 7, also the one round the rows, which moves them away
        /// from their headings. False while the table has no rows yet.
        /// </summary>
        public static bool RemoveRowsPadding(GridControl grid)
        {
            RowControl first = FirstRow(grid);
            if (first == null) return false;
            for (DependencyObject d = first; d != null && d != grid; d = VisualTreeHelper.GetParent(d))
            {
                Border b = d as Border;
                if (b != null && b.Padding == new Thickness(7)) b.Padding = new Thickness(0);
            }
            return true;
        }

        private static RowControl FirstRow(DependencyObject d)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
            {
                DependencyObject c = VisualTreeHelper.GetChild(d, i);
                RowControl r = c as RowControl ?? FirstRow(c);
                if (r != null) return r;
            }
            return null;
        }
    }
}
