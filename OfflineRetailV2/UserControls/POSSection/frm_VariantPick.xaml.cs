using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using OfflineRetailV2.Data;
using PosDataObject;

namespace OfflineRetailV2.UserControls.POSSection
{
    public partial class frm_VariantPick : Window
    {
        private class VariantChoice
        {
            public int Id;
            public string Name;
            public string Option;
            public double Price;
            public double Cost;
        }

        private readonly SolidColorBrush normalBorder = new SolidColorBrush(Color.FromRgb(0x6E, 0xC1, 0xDA));
        private readonly SolidColorBrush selectedBorder = new SolidColorBrush(Color.FromRgb(0x04, 0x93, 0xBE));
        private readonly SolidColorBrush normalFill = Brushes.White;
        private readonly SolidColorBrush selectedFill = new SolidColorBrush(Color.FromRgb(0xE8, 0xF6, 0xFB));

        private Button selectedButton;
        private double scrollOffset;

        public int ProductID { get; set; }
        public string HeadingText { get; set; }
        public double FallbackPrice { get; set; }
        public double FallbackCost { get; set; }

        public int VariantID { get; private set; }
        public string VariantName { get; private set; }
        public string OptionName { get; private set; }
        public double SalePrice { get; private set; }
        public double Cost { get; private set; }

        public frm_VariantPick()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnClose);
        }

        private void OnClose(object obj)
        {
            DialogResult = false;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(HeadingText))
                Title.Text = HeadingText;

            ProductVariant obj = new ProductVariant();
            obj.Connection = new SqlConnection(SystemVariables.ConnectionString);
            DataTable dtbl = obj.FetchByProduct(ProductID);
            pnlBody.Children.Clear();

            string symbol = SystemVariables.CurrencySymbol ?? "";
            foreach (DataRow dr in dtbl.Rows)
            {
                double price = GeneralFunctions.fnDouble(dr["SalePrice"].ToString());
                if (price <= 0) price = FallbackPrice;
                double cost = GeneralFunctions.fnDouble(dr["Cost"].ToString());
                string option = dr["OptionName"].ToString().Trim();
                string name = dr["VariantName"].ToString().Trim();
                if (name == "") name = option;
                if (name == "") name = "Variant";

                VariantChoice choice = new VariantChoice
                {
                    Id = GeneralFunctions.fnInt32(dr["ID"].ToString()),
                    Name = dr["VariantName"].ToString(),
                    Option = dr["OptionName"].ToString(),
                    Price = price,
                    Cost = cost
                };

                string line1 = name;
                if (option != "" && !string.Equals(name, option, StringComparison.OrdinalIgnoreCase))
                    line1 = option + ": " + name;

                Button btn = new Button();
                btn.Tag = choice;
                btn.Click += Variant_Click;
                btn.Content = new TextBlock
                {
                    Text = line1 + "\n@ " + symbol + GeneralFunctions.FormatDouble1(price)
                };
                pnlBody.Children.Add(btn);
            }

            if (pnlBody.Children.Count > 0)
                SelectButton(pnlBody.Children[0] as Button);
        }

        private void Variant_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            if (selectedButton == btn)
            {
                Accept();
                return;
            }
            SelectButton(btn);
        }

        private void SelectButton(Button btn)
        {
            if (selectedButton != null)
            {
                selectedButton.BorderBrush = normalBorder;
                selectedButton.Background = normalFill;
            }
            selectedButton = btn;
            if (selectedButton == null) return;
            selectedButton.BorderBrush = selectedBorder;
            selectedButton.Background = selectedFill;
        }

        private void Done_Click(object sender, RoutedEventArgs e)
        {
            Accept();
        }

        private void Accept()
        {
            if (pnlBody.Children.Count == 0)
            {
                new MessageBoxWindow().Show("This product has no variants. Add them on the product screen.", "Variant", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            VariantChoice choice = selectedButton == null ? null : selectedButton.Tag as VariantChoice;
            if (choice == null)
            {
                new MessageBoxWindow().Show("Select a variant.", "Variant", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            VariantID = choice.Id;
            VariantName = choice.Name;
            OptionName = choice.Option;
            SalePrice = choice.Price;
            Cost = choice.Cost;
            if (SalePrice <= 0) SalePrice = FallbackPrice;
            if (Cost <= 0) Cost = FallbackCost;
            DialogResult = true;
        }

        private void BtnUp_Click(object sender, RoutedEventArgs e)
        {
            if (POSActionScrollViewer == null) return;
            scrollOffset -= 250;
            if (scrollOffset < 0) scrollOffset = 0;
            POSActionScrollViewer.ScrollToVerticalOffset(scrollOffset);
        }

        private void BtnDown_Click(object sender, RoutedEventArgs e)
        {
            if (POSActionScrollViewer == null) return;
            if (scrollOffset < POSActionScrollViewer.ExtentHeight)
                scrollOffset += 250;
            if (scrollOffset > POSActionScrollViewer.ExtentHeight)
                scrollOffset = POSActionScrollViewer.ExtentHeight;
            POSActionScrollViewer.ScrollToVerticalOffset(scrollOffset);
        }

        private void ScrlViewer_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
        {
            e.Handled = true;
        }
    }
}
