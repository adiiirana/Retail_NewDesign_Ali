using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using OfflineRetailV2.Data;

namespace OfflineRetailV2.UserControls.Administrator
{
    /// <summary>
    /// New design (admin side): builds the white "work area" cards used on the Admin Overview page and on
    /// every section page (Items, Customers, Warehouse, ...). Styles and icons come from frm_MainAdmin's
    /// resources (NdAdminCard + NewDesignStyles.xaml), so a host must be inside frm_MainAdmin when it calls this.
    /// </summary>
    public static class NdAdminUI
    {
        // Segoe UI: closest Windows font to the approved admin mock (Inter)
        private static readonly FontFamily NdFont = new FontFamily("Segoe UI");

        // sub-menu name -> { description, icon key (ND.Icon.*) }
        private static readonly Dictionary<string, string[]> SubInfo = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Customers", new[] { "Customer records, contacts and credit", "Person" } },
            { "Host Customers", new[] { "Customers shared from the host office", "Person" } },
            { "Classes", new[] { "Customer classes and pricing levels", "Layers" } },
            { "Groups", new[] { "Customer groups for offers and reports", "Layers" } },
            { "CRM Parameters", new[] { "Custom fields kept on customer records", "Sliders" } },
            { "Products", new[] { "Items, prices, barcodes and stock levels", "Tag" } },
            { "Services", new[] { "Service items sold at the till", "Tag" } },
            { "Families", new[] { "Product families and brands", "Layers" } },
            { "Consignors", new[] { "Consignors, their items and payouts", "UserCog" } },
            { "Departments", new[] { "Departments used to group items", "Grid" } },
            { "Categories", new[] { "Categories shown on the till", "Grid" } },
            { "Stock Journal", new[] { "Stock movements and journal entries", "List" } },
            { "Inventory Adjustment", new[] { "Adjust and count stock on hand", "Refresh" } },
            { "Import Bookers", new[] { "Import products from Bookers", "Send" } },
            { "Purchase Order", new[] { "Create and track purchase orders", "Cart" } },
            { "Receiving", new[] { "Receive stock from suppliers", "Check" } },
            { "Transfer", new[] { "Move stock between stores", "Swap" } },
            { "Vendors", new[] { "Suppliers and their contact details", "Store" } },
            { "Print Labels", new[] { "Print shelf and barcode labels", "Barcode" } },
            { "Products Label Printing", new[] { "Print labels for selected items", "Printer" } },
            { "Zip Codes", new[] { "Post codes used on addresses", "List" } },
            { "Sale Price", new[] { "Temporary sale prices", "Percent" } },
            { "Future Price", new[] { "Price changes scheduled ahead", "Calendar" } },
            { "Discounts", new[] { "Discounts applied at the till", "Percent" } },
            { "Buy 'n Get Free", new[] { "Buy one, get one free offers", "Tag" } },
            { "Mix and Match", new[] { "Mixed bundle offers", "Layers" } },
            { "Break Packs", new[] { "Sell packs as single units", "Grid" } },
            { "Unpaid Invoices", new[] { "Open account invoices and payments", "Wallet" } },
            { "Employees", new[] { "Staff records, roles and passcodes", "UserCog" } },
            { "Shifts", new[] { "Work shifts and rotas", "Clock" } },
            { "Holidays", new[] { "Holidays and store closing days", "Calendar" } },
            { "G/L Account", new[] { "General ledger accounts", "BarChart" } },
            { "Tax", new[] { "Tax rates and rules", "Percent" } },
            { "Tender Types", new[] { "Payment methods accepted at the till", "Card" } },
            { "Security", new[] { "User groups and permissions", "Lock" } },
            { "Fees & Charges", new[] { "Delivery, service and other charges", "Coins" } },
            { "Price Adjustment", new[] { "Bulk price changes", "Sliders" } },
            { "Reorder Report", new[] { "Items below their reorder level", "Report" } },
            { "Registration", new[] { "Licence and registration details", "CheckCircle" } },
            { "General Settings", new[] { "Store, till and receipt settings", "Sliders" } },
            { "XEPOS Host", new[] { "Host office connection", "Monitor" } },
            { "Register / Login", new[] { "Register or sign in to XEPOS Cloud", "LockOpen" } },
            { "XEPOS Cloud Sync", new[] { "Sync data with XEPOS Cloud", "Refresh" } },
            { "Inventory", new[] { "Stock from the host office", "Layers" } },
            { "Gift Certificates", new[] { "Gift certificates and balances", "Wallet" } },
            { "Check New Version", new[] { "Look for an application update", "Refresh" } },
            { "Designer", new[] { "Design receipts and labels", "Edit" } },
            { "Receipt Template", new[] { "Receipt layouts", "NoteEdit" } },
            { "Printer Types", new[] { "Printers used by this till", "Printer" } },
            { "Printer Template Mapping", new[] { "Which template each printer uses", "Printer" } },
            { "Printer Templates", new[] { "Printer layouts", "Printer" } },
        };

        // main menu -> { page title, page subtitle }
        private static readonly Dictionary<string, string[]> SectionInfo = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Customers", new[] { "Customers", "Customer records, groups and classes" } },
            { "Items", new[] { "Items", "Products, departments, categories and labels" } },
            { "Ordering", new[] { "Warehouse", "Purchase orders, receiving, transfers and vendors" } },
            { "Invoice", new[] { "Invoice", "Account invoices and payments" } },
            { "Employee", new[] { "Employee", "Staff, shifts and holidays" } },
            { "Administrator", new[] { "Administrator", "Settings, tax, tenders, security and printers" } },
            { "Discounts", new[] { "Discounts", "Sale prices, discounts and offers" } },
            { "Host", new[] { "XEPOS Host", "Host office data and sync" } },
        };

        public static string SectionTitle(string mainMenu)
        {
            string[] v; return SectionInfo.TryGetValue(mainMenu, out v) ? v[0] : mainMenu;
        }

        public static string SectionSubtitle(string mainMenu)
        {
            string[] v; return SectionInfo.TryGetValue(mainMenu, out v) ? v[1] : "";
        }

        private static string Describe(string subMenu)
        {
            string[] v; return SubInfo.TryGetValue(subMenu, out v) ? v[0] : "Open " + subMenu;
        }

        public static string IconFor(string subMenu)
        {
            string[] v; return SubInfo.TryGetValue(subMenu, out v) ? v[1] : "Layers";
        }

        /// <summary>Visible sub-menu entries of a main menu.</summary>
        public static int CountSections(string mainMenu)
        {
            int n = 0;
            if (SystemVariables.Menu == null) return 0;
            foreach (DataRow dr in SystemVariables.Menu.Rows)
            {
                if (dr["MainMenu"].ToString() != mainMenu) continue;
                if (dr["Visible"].ToString() == "N") continue;
                n++;
            }
            return n;
        }

        /// <summary>One card: dark icon tile, title, description, optional footer ("4 sections"), chevron.</summary>
        public static Button BuildCard(FrameworkElement host, string title, string desc, string iconKey, string footer)
        {
            Button btn = new Button();
            btn.Style = host.TryFindResource("NdAdminCard") as Style;
            btn.Margin = new Thickness(0, 0, 12, 12);
            btn.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            btn.ToolTip = null;

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border tile = new Border
            {
                Width = 48,
                Height = 48,
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromRgb(0x2E, 0x3A, 0x5C)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Path icon = new Path
            {
                Data = host.TryFindResource("ND.Icon." + iconKey) as Geometry ?? host.TryFindResource("ND.Icon.Layers") as Geometry,
                Style = host.TryFindResource("ND.IconPath") as Style,
                Stroke = Brushes.White,
                Width = 18,
                Height = 18,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            tile.Child = icon;
            g.Children.Add(tile);

            StackPanel sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(new TextBlock
            {
                Text = title,
                FontFamily = NdFont,
                FontWeight = FontWeights.SemiBold,
                FontSize = 16,
                Foreground = new SolidColorBrush(Color.FromRgb(0x11, 0x18, 0x27)),
                TextTrimming = TextTrimming.CharacterEllipsis
            });
            if (!string.IsNullOrEmpty(desc))
            {
                sp.Children.Add(new TextBlock
                {
                    Text = desc,
                    FontFamily = NdFont,
                    FontSize = 13.5,
                    Margin = new Thickness(0, 2, 0, 0),
                    Foreground = new SolidColorBrush(Color.FromRgb(0x4B, 0x55, 0x63)),
                    TextWrapping = TextWrapping.Wrap,
                    MaxHeight = 40,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
            }
            if (!string.IsNullOrEmpty(footer))
            {
                sp.Children.Add(new TextBlock
                {
                    Text = footer,
                    FontFamily = NdFont,
                    FontSize = 12.5,
                    Margin = new Thickness(0, 3, 0, 0),
                    Foreground = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80))
                });
            }
            Grid.SetColumn(sp, 2);
            g.Children.Add(sp);

            Path chev = new Path
            {
                Data = host.TryFindResource("ND.Icon.ChevronRight") as Geometry,
                Style = host.TryFindResource("ND.IconPath") as Style,
                Stroke = new SolidColorBrush(Color.FromRgb(0x9C, 0xA3, 0xAF)),
                Width = 7,
                Height = 11,
                Margin = new Thickness(10, 0, 0, 0)
            };
            Grid.SetColumn(chev, 3);
            g.Children.Add(chev);

            btn.Content = g;
            return btn;
        }

        /// <summary>
        /// Fills a section page (frm_SM*BrwUC): heading + one card per visible sub-menu entry.
        /// The card's Tag is the sub-menu name passed to frm_MainAdmin.ExecuteClickFromSubMenu (unchanged behaviour).
        /// </summary>
        public static void FillSection(FrameworkElement host, Panel body, TextBlock title, TextBlock subtitle,
                                       string mainMenu, MouseButtonEventHandler click, Func<string, string> tagFor = null)
        {
            body.Children.Clear();
            if (title != null) title.Text = SectionTitle(mainMenu);
            if (subtitle != null) subtitle.Text = SectionSubtitle(mainMenu);
            if (SystemVariables.Menu == null) return;

            foreach (DataRow dr in SystemVariables.Menu.Rows)
            {
                if (dr["MainMenu"].ToString() != mainMenu) continue;
                if (dr["Visible"].ToString() == "N") continue;

                string name = dr["SubMenu"].ToString();
                Button btn = BuildCard(host, name, Describe(name), IconFor(name), null);
                btn.Tag = tagFor != null ? tagFor(name) : name;
                btn.PreviewMouseLeftButtonDown += click;
                body.Children.Add(btn);
            }
        }
    }
}
