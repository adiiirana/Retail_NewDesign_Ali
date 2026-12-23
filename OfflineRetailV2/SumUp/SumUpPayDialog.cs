using OfflineRetailV2.Data;
using System;
using System.Windows;
using System.Windows.Controls;

namespace OfflineRetailV2.SumUp
{
    /// <summary>
    /// Form to pay a SumUp checkout with a SumUp SANDBOX test card (PUT /v0.1/checkouts/{id}).
    /// Refuses checkouts that are not on a sandbox account. Live customers pay on SumUp's own payment page instead.
    /// </summary>
    public static class SumUpPayDialog
    {
        public static void Show(Window owner, int paymentRowId, string checkoutId, string reference,
            decimal amount, string currency, string payUrl, Action onChanged, bool forSale = false, bool sandbox = true)
        {
            Settings.LoadSumUpSettings();
            if (Settings.SumUpApiKey == "" || Settings.SumUpMerchantCode == "")
            {
                MessageBox.Show("Please enter the SumUp API key and merchant code first.", "SumUp");
                return;
            }
            string amountText = amount.ToString("f2") + " " + currency;

            TextBox txtName = new TextBox { Text = "Test Customer" };
            TextBox txtNumber = new TextBox();
            TextBox txtExpiry = new TextBox { MaxLength = 5 };
            TextBox txtCvv = new TextBox { MaxLength = 4 };

            Grid g = new Grid { Margin = new Thickness(20) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Action<int, string, UIElement> addRow = (i, label, ctl) =>
            {
                g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                TextBlock tb = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 8, 4) };
                Grid.SetRow(tb, i);
                g.Children.Add(tb);
                Grid.SetRow(ctl, i);
                Grid.SetColumn(ctl, 1);
                ((FrameworkElement)ctl).Margin = new Thickness(0, 4, 0, 4);
                g.Children.Add(ctl);
            };
            addRow(0, "Checkout reference", new TextBlock { Text = reference, FontWeight = FontWeights.SemiBold });
            addRow(1, "Amount", new TextBlock { Text = amountText, FontWeight = FontWeights.SemiBold });
            addRow(2, "Cardholder name", txtName);
            addRow(3, "Card number", txtNumber);
            addRow(4, "Expiry (MM/YY)", txtExpiry);
            addRow(5, "CVV", txtCvv);

            Button btnFill = new Button { Content = "Use SumUp Sandbox Test Card", Height = 32, Margin = new Thickness(0, 8, 0, 4) };
            Button btnPay = new Button { Content = "Pay " + amountText, Height = 38, Margin = new Thickness(0, 4, 0, 4) };
            Button btnPage = new Button { Content = "Open SumUp Payment Page", Height = 32, Margin = new Thickness(0, 4, 0, 4) };
            Button btnLater = new Button { Content = forSale ? "Cancel payment" : "Close (pay later)", Height = 32, Margin = new Thickness(0, 4, 0, 4) };
            TextBlock note = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontSize = 11,
                Margin = new Thickness(0, 6, 0, 0),
                Text = "Sandbox testing only. SumUp test cards: Visa 4200 0000 0000 0091 or 4200 0000 0000 0026, "
                     + "Mastercard 5200 0000 0000 0007 or 5200 0000 0000 0056. Any future expiry (e.g. 12/30) and any 3-digit CVV (e.g. 123). "
                     + "Never enter a real card here. The payment is refused unless the checkout belongs to a SumUp sandbox account."
            };
            TextBlock result = new TextBlock { TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 6, 0, 0) };

            StackPanel below = new StackPanel { Margin = new Thickness(20, 0, 20, 20) };
            below.Children.Add(btnFill);
            below.Children.Add(btnPay);
            if (!string.IsNullOrEmpty(payUrl)) below.Children.Add(btnPage);
            below.Children.Add(btnLater);
            below.Children.Add(result);
            below.Children.Add(note);
            if (!sandbox)
            {
                // Live account: the customer pays on SumUp's own page. No card details are typed into the till.
                foreach (UIElement el in g.Children)
                    if (Grid.GetRow(el) >= 2) el.Visibility = Visibility.Collapsed;
                btnFill.Visibility = Visibility.Collapsed;
                btnPay.Visibility = Visibility.Collapsed;
                note.Text = "The customer enters the card details on SumUp's payment page. This window closes by itself once SumUp confirms the payment.";
            }
            StackPanel sp = new StackPanel();
            sp.Children.Add(g);
            sp.Children.Add(below);

            Window w = new Window
            {
                Title = sandbox ? "Pay SumUp Checkout (Sandbox Test)" : "SumUp Card Payment",
                Content = sp,
                Width = 480,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                Topmost = true
            };
            try { w.Owner = owner; } catch { }

            btnFill.Click += (s, ev) =>
            {
                txtName.Text = "Test Customer";
                txtNumber.Text = "4200 0000 0000 0091";
                txtExpiry.Text = "12/30";
                txtCvv.Text = "123";
            };
            btnPage.Click += (s, ev) => { try { System.Diagnostics.Process.Start(payUrl); } catch { } };
            btnLater.Click += (s, ev) => w.Close();

            btnPay.Click += async (s, ev) =>
            {
                string number = (txtNumber.Text ?? "").Replace(" ", "").Trim();
                string[] exp = (txtExpiry.Text ?? "").Split('/');
                string cvv = (txtCvv.Text ?? "").Trim();
                if (number.Length < 12 || exp.Length != 2 || exp[0].Trim().Length == 0 || exp[1].Trim().Length == 0 || cvv.Length < 3)
                {
                    result.Text = "Enter card number, expiry as MM/YY and CVV.";
                    return;
                }
                btnPay.IsEnabled = false;
                result.Text = "Paying...";
                try
                {
                    SumUpClient client = new SumUpClient(Settings.SumUpApiKey, Settings.SumUpMerchantCode);
                    SumUpCheckout current = await client.GetCheckoutAsync(checkoutId);
                    if (!current.MerchantSandbox)
                    {
                        result.Text = "Refused: this checkout is not on a SumUp sandbox account. Test cards can only be used in the sandbox.";
                        return;
                    }
                    if (current.Status == "PAID")
                    {
                        SumUpPaymentStore.UpdateStatus(paymentRowId, "PAID", current.TransactionCode);
                        if (onChanged != null) onChanged();
                        result.Text = "Already paid.";
                        return;
                    }

                    SumUpCheckout paid = await client.PayCheckoutWithCardAsync(checkoutId, (txtName.Text ?? "").Trim(), number,
                        exp[0].Trim().PadLeft(2, '0'), exp[1].Trim(), cvv);
                    SumUpPaymentStore.UpdateStatus(paymentRowId, paid.Status, paid.TransactionCode);
                    if (onChanged != null) onChanged();

                    if (paid.Status == "PAID")
                    {
                        result.Text = "Paid. Transaction code: " + paid.TransactionCode + ". It now appears under Sales in your SumUp dashboard.";
                    }
                    else if (paid.RequiresNextStep)
                    {
                        result.Text = "SumUp asks for 3D Secure on this card. Use one of the frictionless test cards listed below.";
                    }
                    else
                    {
                        result.Text = "Payment status: " + paid.Status;
                    }
                }
                catch (Exception ex)
                {
                    result.Text = ex.Message;
                }
                finally
                {
                    btnPay.IsEnabled = true;
                }
            };

            if (forSale)
            {
                // Watches the checkout, so a payment made on SumUp's page is noticed without the cashier doing anything.
                SumUpClient watcher = new SumUpClient(Settings.SumUpApiKey, Settings.SumUpMerchantCode);
                bool checking = false;
                System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
                timer.Tick += async (s, ev) =>
                {
                    if (checking) return;
                    checking = true;
                    try
                    {
                        SumUpCheckout co = await watcher.GetCheckoutAsync(checkoutId);
                        if (co.Status == "PAID" && timer.IsEnabled) w.Close();
                    }
                    catch (Exception) { }   // tried again on the next tick
                    finally { checking = false; }
                };
                w.Closed += (s, ev) => timer.Stop();
                timer.Start();
            }

            w.ShowDialog();
        }
    }
}
