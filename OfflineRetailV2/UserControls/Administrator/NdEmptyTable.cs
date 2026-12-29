using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// New design: a picture and a short text over a form table that has no entries yet. These tables always hold
    /// blank rows to type in, so "empty" means that no row has a value in one of the given columns. Add() starts a
    /// new entry in the first blank row: it opens the drop-down of the key column, as a click in that cell does.
    /// </summary>
    public sealed class NdEmptyTable
    {
        private const double HeaderHeight = 39;
        private readonly GridControl grid;
        private readonly TableView view;
        private readonly string[] fields;
        private readonly Action<int> addBlank;
        private DataTable table;
        private bool adding, starting;      // starting: until the list of the new entry is open

        /// <summary>The cover itself; the caller may add a button to it.</summary>
        public StackPanel Body { get; private set; }
        public Border Cover { get; private set; }

        /// <param name="fields">columns that make a row an entry; the first one is the key column</param>
        /// <param name="addBlank">adds blank rows to the table, given the number of rows in it</param>
        public NdEmptyTable(GridControl grid, string icon, string text, string detail, Action<int> addBlank, params string[] fields)
        {
            this.grid = grid;
            this.fields = fields;
            this.addBlank = addBlank;
            view = (TableView)grid.View;
            Path sign = new Path { Width = 30, Height = 30, Stroke = Brush("#7C8DA8"), StrokeThickness = 1.7 };
            sign.SetResourceReference(Path.DataProperty, "ND.Icon." + icon);
            sign.SetResourceReference(FrameworkElement.StyleProperty, "ND.IconPath");
            Body = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(6, 0, 6, 0) };
            Body.Children.Add(detail == null ? (UIElement)sign : new Border
            {
                Width = 64, Height = 64, Padding = new Thickness(0), CornerRadius = new CornerRadius(12), Background = Brush("#EAF2FD"), HorizontalAlignment = HorizontalAlignment.Center, Child = sign
            });
            Body.Children.Add(Text(text, detail == null ? 14 : 18, detail == null ? "#4B5563" : "#071B49", detail == null ? FontWeights.Normal : FontWeights.Bold, 10));
            if (detail != null) Body.Children.Add(Text(detail, 13.5, "#4B5563", FontWeights.Normal, 5));
            Cover = new Border { Background = Brushes.White, Padding = new Thickness(0), Margin = new Thickness(1, HeaderHeight, 1, 2), Child = Body };
            Grid host = (Grid)grid.Parent;
            Grid.SetRow(Cover, Grid.GetRow(grid));
            Grid.SetRowSpan(Cover, Grid.GetRowSpan(grid));
            Grid.SetColumn(Cover, Grid.GetColumn(grid));
            Grid.SetColumnSpan(Cover, Grid.GetColumnSpan(grid));
            host.Children.Add(Cover);
            grid.ItemsSourceChanged += (s, e) => Watch();
            grid.IsVisibleChanged += (s, e) => Refresh();
            view.HiddenEditor += (s, e) => Later(() => { if (view.ActiveEditor == null && !starting) { adding = false; Refresh(); } });
            Watch();
        }

        /// <summary>True while at least one row is an entry.</summary>
        public bool HasEntries
        {
            get { return table != null && table.Rows.Cast<DataRow>().Any(r => r.RowState != DataRowState.Deleted && r.RowState != DataRowState.Detached && !Blank(r)); }
        }

        /// <summary>Starts a new entry in the first blank row.</summary>
        public void Add()
        {
            if (table == null || !grid.IsEnabled) return;
            view.CloseEditor();
            int row = FirstBlank();
            if (row < 0)
            {
                addBlank(table.Rows.Count);
                row = FirstBlank();
                if (row < 0) return;
            }
            adding = starting = true;
            Refresh();
            GridColumn key = grid.Columns[fields[0]];
            grid.Focus();
            view.FocusedRowHandle = row;
            grid.CurrentColumn = key;
            view.ScrollIntoView(row);
            Later(() =>
            {
                view.ShowEditor();
                // the cell makes its editor a moment later
                grid.Dispatcher.BeginInvoke(new Action(() =>
                {
                    starting = false;
                    LookUpEditBase list = view.ActiveEditor as LookUpEditBase;
                    if (list != null) { list.Focus(); list.ShowPopup(); }
                    else { adding = false; Refresh(); }     // the cell cannot be edited now
                }), DispatcherPriority.Background);
            });
        }

        public void Refresh()
        {
            Cover.Visibility = grid.Visibility == Visibility.Visible && !adding && !HasEntries ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Watch()
        {
            DataTable now = grid.ItemsSource as DataTable;
            if (now != table)
            {
                if (table != null) { table.RowChanged -= Changed; table.RowDeleted -= Changed; }
                table = now;
                if (table != null) { table.RowChanged += Changed; table.RowDeleted += Changed; }
            }
            Refresh();
        }

        private void Changed(object sender, DataRowChangeEventArgs e) { Refresh(); }

        private int FirstBlank()
        {
            for (int i = 0; i < grid.VisibleRowCount; i++)
            {
                int handle = grid.GetRowHandleByVisibleIndex(i);
                DataRowView r = grid.GetRow(handle) as DataRowView;
                if (r != null && Blank(r.Row)) return handle;
            }
            return -1;
        }

        private bool Blank(DataRow r)
        {
            return fields.Where(f => r.Table.Columns.Contains(f)).All(f => { string v = r[f].ToString().Trim(); return v == "" || v == "0"; });
        }

        private void Later(Action a) { grid.Dispatcher.BeginInvoke(a, DispatcherPriority.Input); }

        private static TextBlock Text(string text, double size, string colour, FontWeight weight, double top)
        {
            return new TextBlock
            {
                Text = text, Style = null, FontFamily = new FontFamily("Segoe UI"), FontSize = size, FontWeight = weight, Foreground = Brush(colour),
                TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, top, 0, 0)
            };
        }

        private static Brush Brush(string c) { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(c)); }
    }
}
