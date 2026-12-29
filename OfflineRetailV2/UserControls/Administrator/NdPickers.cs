using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using DevExpress.Xpf.Grid;
using OfflineRetailV2.Controls;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// Opens the selection pop-up for the small tables on the back-office forms (taxes, families, departments,
    /// categories, items). The result goes back into the same DataTable the form already saves.
    /// </summary>
    public static class NdPickers
    {
        /// <summary>True when the click was on a row of the table, not on its heading.</summary>
        public static bool OnRow(TableView view, object source)
        {
            DependencyObject d = source as DependencyObject;
            return d != null && view.CalcHitInfo(d).InRow;
        }

        /// <summary>
        /// Tapping a row of the tax table, or the button added under it, opens the Select Tax pop-up
        /// (instead of a drop-down inside the cell).
        /// </summary>
        public static void AttachTaxes(Window owner, GridControl grid, int max, Action changed, Func<bool> locked = null, Button button = null)
        {
            Action open = () =>
            {
                if (!grid.IsEnabled || (locked != null && locked())) return;
                if (Taxes(owner, grid, max)) changed();
            };
            grid.PreviewMouseLeftButtonDown += (s, e) =>
            {
                TableView view = (TableView)grid.View;
                if (e.Handled || !OnRow(view, e.OriginalSource)) return;
                e.Handled = true;
                view.FocusedRowHandle = view.CalcHitInfo((DependencyObject)e.OriginalSource).RowHandle;     // the X in the heading removes this row
                grid.Dispatcher.BeginInvoke(open);
            };
            if (button != null)     // the window has its own button for it
            {
                button.SetBinding(UIElement.IsEnabledProperty, new Binding("IsEnabled") { Source = grid });
                button.Click += (s, e) => open();
                return;
            }
            Grid host = grid.Parent as Grid;
            if (host == null) return;
            Button b = new Button { Height = 36, VerticalAlignment = VerticalAlignment.Bottom, Content = NdFormHeader.Caption(owner, "SELECT TAX", "Percent", "#FFFFFF") };
            b.SetResourceReference(FrameworkElement.StyleProperty, "SaveButtonStyle");
            b.SetBinding(UIElement.VisibilityProperty, new Binding("Visibility") { Source = grid });
            b.SetBinding(UIElement.IsEnabledProperty, new Binding("IsEnabled") { Source = grid });
            b.Click += (s, e) => open();
            Grid.SetRow(b, Grid.GetRow(grid));
            Grid.SetColumn(b, Grid.GetColumn(grid));
            Grid.SetColumnSpan(b, Grid.GetColumnSpan(grid));
            Thickness m = grid.Margin;
            grid.Margin = new Thickness(m.Left, m.Top, m.Right, m.Bottom + 44);
            host.Children.Add(b);
        }

        /// <summary>Taxes of a product, category or fee. The table keeps its blank rows: one per tax it can hold.</summary>
        public static bool Taxes(Window owner, GridControl grid, int max)
        {
            DataTable table = grid.ItemsSource as DataTable;
            if (table == null) return false;
            PosDataObject.Tax tax = new PosDataObject.Tax { Connection = SystemVariables.Conn };
            DataTable list = tax.ShowTaxCombo();
            if (list == null) { DocMessage.MsgInformation("The taxes could not be loaded. Check the database connection."); return false; }
            List<string> now = LiveRows(table).Select(r => r["TaxID"].ToString()).Where(IsTax).ToList();
            List<NdPickItem> items = list.Rows.Cast<DataRow>().Select(r => new NdPickItem { Id = r["TaxID"].ToString(), Text = r["TaxName"].ToString(), On = now.Contains(r["TaxID"].ToString()) }).ToList();
            if (!NdPickDialog.Pick(owner, "Select Tax", "Choose the taxes that apply", "Percent", "taxes", items, max)) return false;
            return SetTaxes(grid, items, max);
        }

        internal static bool SetTaxes(GridControl grid, List<NdPickItem> items, int max)
        {
            DataTable table = (DataTable)grid.ItemsSource;
            List<DataRow> live = LiveRows(table);
            List<string> now = live.Select(r => r["TaxID"].ToString()).Where(IsTax).ToList();
            List<NdPickItem> on = items.Where(i => i.On).ToList();
            if (now.Count == on.Count && on.All(i => now.Contains(i.Id))) return false;   // nothing changed

            object image = live.Count > 0 && table.Columns.Contains("Image") ? live[0]["Image"] : GeneralFunctions.GetImageAsByteArray();
            DataTable next = table.Clone();
            foreach (NdPickItem i in on.OrderBy(i => { int k = now.IndexOf(i.Id); return k < 0 ? int.MaxValue : k; }))
            {
                DataRow old = live.FirstOrDefault(r => r["TaxID"].ToString() == i.Id);
                AddTax(next, old != null ? old["ID"] : "0", i.Id, old != null ? old["TaxName"] : i.Text, image);
            }
            while (next.Rows.Count < max) AddTax(next, "0", "0", "", image);
            grid.ItemsSource = next;
            return true;
        }

        private static void AddTax(DataTable t, object id, string tax, object name, object image)
        {
            DataRow r = t.NewRow();
            r["ID"] = id;
            r["TaxID"] = tax;
            r["TaxName"] = name;
            if (t.Columns.Contains("Image")) r["Image"] = image;
            t.Rows.Add(r);
        }

        /// <param name="level">as in frm_SelectItemDlg: 0 categories, 1 items, 10 discountable items, 2 families, 3 departments</param>
        public static bool Rows(Window owner, GridControl grid, DataTable table, int level)
        {
            PosDataObject.Discounts look = new PosDataObject.Discounts { Connection = SystemVariables.Conn };
            DataTable list = look.LookupProductORCategory(level);
            string noun = level == 0 ? "categories" : level == 2 ? "families" : level == 3 ? "departments" : "items";
            if (list == null) { DocMessage.MsgInformation("The " + noun + " could not be loaded. Check the database connection."); return false; }
            Dictionary<string, string> groups = noun == "items" ? CategoryOfItems() : new Dictionary<string, string>();
            HashSet<string> now = new HashSet<string>(LiveRows(table).Select(r => r["ID"].ToString()));
            List<NdPickItem> items = new List<NdPickItem>();
            foreach (DataRow r in list.Rows)
            {
                string g;
                groups.TryGetValue(r["ID"].ToString(), out g);
                items.Add(new NdPickItem { Id = r["ID"].ToString(), Text = r["Description"].ToString(), Detail = r["Code"].ToString(), Group = g ?? "", On = now.Contains(r["ID"].ToString()) });
            }
            string title = level == 0 ? "Select Categories" : level == 2 ? "Select Families" : level == 3 ? "Select Departments" : "Select Items";
            string icon = level == 0 || level == 3 ? "Grid" : level == 2 ? "Layers" : "Tag";
            if (!NdPickDialog.Pick(owner, title, "Select one or more " + noun, icon, noun, items)) return false;
            return SetRows(grid, table, items);
        }

        /// <summary>Unticked rows leave the table, new ticks join it; rows that are not in the list (no longer active) stay.</summary>
        internal static bool SetRows(GridControl grid, DataTable table, List<NdPickItem> items)
        {
            bool changed = false;
            HashSet<string> off = new HashSet<string>(items.Where(i => !i.On).Select(i => i.Id));
            foreach (DataRow r in LiveRows(table))
                if (off.Contains(r["ID"].ToString())) { table.Rows.Remove(r); changed = true; }
            HashSet<string> have = new HashSet<string>(LiveRows(table).Select(r => r["ID"].ToString()));
            byte[] image = GeneralFunctions.GetImageAsByteArray();
            foreach (NdPickItem i in items)
                if (i.On && have.Add(i.Id)) { table.Rows.Add(new object[] { i.Id, i.Text, image }); changed = true; }
            grid.ItemsSource = table;
            return changed;
        }

        private static List<DataRow> LiveRows(DataTable t)
        {
            return t.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted && r.RowState != DataRowState.Detached).ToList();
        }

        private static bool IsTax(string id) { return GeneralFunctions.fnInt32(id) > 0; }

        // item -> category name, for the list of groups in the pop-up; without it the items are simply not grouped
        private static Dictionary<string, string> CategoryOfItems()
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            try
            {
                using (SqlConnection c = new SqlConnection(SystemVariables.ConnectionString))
                using (SqlCommand q = new SqlCommand("select p.ID, c.Description from product p inner join category c on c.ID = p.CategoryID where p.productstatus = 'Y'", c))
                {
                    c.Open();
                    using (SqlDataReader r = q.ExecuteReader())
                        while (r.Read()) d[r[0].ToString()] = r[1].ToString();
                }
            }
            catch (SqlException) { d.Clear(); }
            return d;
        }
    }
}
