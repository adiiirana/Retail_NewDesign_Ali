using OfflineRetailV2.Data;
using System;
using System.Windows;
using System.Windows.Controls;

namespace OfflineRetailV2.SumUp
{
    /// <summary>Payment method chooser and the SumUp Solo card reader payment window.</summary>
    public static class SumUpReaderPayDialog
    {
        public const string MethodReader = "READER";
        public const string MethodCardForm = "CARDFORM";

        // Returns MethodReader, MethodCardForm, or "" when the cashier cancels.
        public static string ChooseMethod(Window owner, decimal amount, string currency, bool readerReady)
        {
            string choice = "";
            TextBlock head = new TextBlock
            {
                Text = "How should " + amount.ToString("f2") + " " + currency + " be paid?",
                FontSize = 16,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(20, 20, 20, 10)
            };
            Button btnReader = new Button
            {
                Content = readerReady ? "Pay on SumUp card reader" : "Pay on SumUp card reader (reader not set up)",
                Height = 42,
                Margin = new Thickness(20, 4, 20, 4),
                IsEnabled = readerReady
            };
            Button btnForm = new Button { Content = "Enter card details / payment page", Height = 42, Margin = new Thickness(20, 4, 20, 4) };
            Button btnCancel = new Button { Content = "Don't send to SumUp", Height = 32, Margin = new Thickness(20, 4, 20, 20) };
            StackPanel sp = new StackPanel();
            sp.Children.Add(head);
            sp.Children.Add(btnReader);
            sp.Children.Add(btnForm);
            sp.Children.Add(btnCancel);

            Window w = new Window
            {
                Title = "SumUp Payment Method",
                Content = sp,
                Width = 420,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow,
                Topmost = true
            };
            try { w.Owner = owner; } catch { }
            btnReader.Click += (s, e) => { choice = MethodReader; w.Close(); };
            btnForm.Click += (s, e) => { choice = MethodCardForm; w.Close(); };
            btnCancel.Click += (s, e) => { choice = ""; w.Close(); };
            w.ShowDialog();
            return choice;
        }

        // Sends the amount to the paired SumUp Solo reader and waits for the result. Logs the outcome in SumUpPayment.
        public static void Pay(Window owner, int invoiceNo, decimal amount, string currency, string reference)
        {
            Settings.LoadSumUpSettings();
            if (Settings.SumUpApiKey == "" || Settings.SumUpMerchantCode == "" || Settings.SumUpReaderId == ""
                || Settings.SumUpAffiliateKey == "" || Settings.SumUpAppId == "")
            {
                MessageBox.Show("Card reader payment needs the API key, merchant code, affiliate key, app ID and a paired reader in General Settings > SumUp.", "SumUp");
                return;
            }

            SumUpClient client = new SumUpClient(Settings.SumUpApiKey, Settings.SumUpMerchantCode);
            string readerId = Settings.SumUpReaderId;
            bool running = true;
            bool cancelRequested = false;

            TextBlock status = new TextBlock
            {
                Text = "Sending " + amount.ToString("f2") + " " + currency + " to the card reader...",
                FontSize = 18,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(20, 20, 20, 10)
            };
            Button btnCancel = new Button { Content = "Cancel", Width = 140, Height = 36, Margin = new Thickness(0, 0, 0, 20), HorizontalAlignment = HorizontalAlignment.Center };
            Button btnClose = new Button { Content = "Close", Width = 140, Height = 36, Margin = new Thickness(0, 0, 0, 20), HorizontalAlignment = HorizontalAlignment.Center, Visibility = Visibility.Collapsed };
            StackPanel sp = new StackPanel();
            sp.Children.Add(status);
            sp.Children.Add(btnCancel);
            sp.Children.Add(btnClose);

            Window w = new Window
            {
                Title = "SumUp Card Reader",
                Content = sp,
                Width = 460,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow,
                Topmost = true
            };
            try { w.Owner = owner; } catch { }

            btnCancel.Click += (s, e) =>
            {
                cancelRequested = true;
                btnCancel.IsEnabled = false;
                status.Text = "Cancelling...";
            };
            btnClose.Click += (s, e) => w.Close();
            w.Closing += (s, e) => { if (running) e.Cancel = true; };

            w.Loaded += async (s, e) =>
            {
                string clientTxnId = "";
                string finalStatus = "FAILED";
                string txnCode = "";
                string error = "";
                try
                {
                    clientTxnId = await client.StartReaderCheckoutAsync(readerId, amount, currency, "Sale " + reference,
                        Settings.SumUpAppId, Settings.SumUpAffiliateKey, reference);
                    status.Text = "Present the card on the SumUp reader.\n(" + amount.ToString("f2") + " " + currency + ")";

                    DateTime started = DateTime.Now;
                    bool terminateSent = false;
                    bool done = false;
                    while (!done && (DateTime.Now - started).TotalSeconds < 180)
                    {
                        if (cancelRequested && !terminateSent)
                        {
                            terminateSent = true;
                            try { await client.TerminateReaderCheckoutAsync(readerId); } catch { }
                        }

                        SumUpTransaction t = await client.GetTransactionAsync(clientTxnId);
                        if (t != null)
                        {
                            if (t.Status == "SUCCESSFUL")
                            {
                                finalStatus = "PAID";
                                txnCode = t.TransactionCode ?? "";
                                done = true;
                            }
                            else if (t.Status == "FAILED" || t.Status == "CANCELLED")
                            {
                                finalStatus = t.Status;
                                error = cancelRequested ? "Cancelled at the till." : "Payment declined or not completed.";
                                done = true;
                            }
                        }
                        if (!done) await System.Threading.Tasks.Task.Delay(2000);
                    }
                    if (!done)
                    {
                        finalStatus = "PENDING";
                        error = "Timed out waiting for the reader. Check the SumUp dashboard before retrying.";
                    }
                }
                catch (Exception ex)
                {
                    finalStatus = "FAILED";
                    error = ex.Message;
                }

                SumUpPaymentStore.Insert(invoiceNo, reference, "", amount, currency, finalStatus, error, "", "READER", clientTxnId);
                if (finalStatus == "PAID")
                    status.Text = "Paid. Transaction code: " + txnCode;
                else
                    status.Text = finalStatus + ": " + error;

                running = false;
                btnCancel.Visibility = Visibility.Collapsed;
                btnClose.Visibility = Visibility.Visible;
            };

            w.ShowDialog();
        }
    }
}
