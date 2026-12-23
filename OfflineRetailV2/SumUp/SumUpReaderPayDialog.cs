using System;
using System.Windows;
using System.Windows.Controls;

namespace OfflineRetailV2.SumUp
{
    /// <summary>The "waiting for the card" window while a SumUp Solo reader takes the payment.</summary>
    public static class SumUpReaderPayDialog
    {
        // Stays open until the result is known (or SumUp cannot give one), then closes by itself.
        public static SumUpResult Pay(Window owner, SumUpPaymentFlow flow, SumUpAttempt attempt, string currency,
            string appId, string affiliateKey, Action<SumUpAttempt> onAccepted)
        {
            string amountText = attempt.Amount.ToString("f2") + " " + currency;
            SumUpResult result = SumUpResult.Unknown("SumUp has not confirmed the result yet.");
            bool running = true;
            bool cancelRequested = false;

            TextBlock head = new TextBlock
            {
                Text = amountText,
                FontSize = 28,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(20, 20, 20, 6)
            };
            TextBlock status = new TextBlock
            {
                Text = "Sending the payment to the card reader...",
                FontSize = 18,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(20, 6, 20, 16)
            };
            Button btnCancel = new Button { Content = "Cancel payment", Width = 180, Height = 42, Margin = new Thickness(0, 0, 0, 20), HorizontalAlignment = HorizontalAlignment.Center };
            StackPanel sp = new StackPanel();
            sp.Children.Add(head);
            sp.Children.Add(status);
            sp.Children.Add(btnCancel);

            Window w = new Window
            {
                Title = "SumUp Card Payment",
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
            w.Closing += (s, e) => { if (running) e.Cancel = true; };
            w.Loaded += async (s, e) =>
            {
                try
                {
                    result = await flow.PayOnReaderAsync(attempt, currency, "Sale " + attempt.Reference, appId, affiliateKey,
                        onAccepted, text => status.Text = text, () => cancelRequested);
                }
                catch (Exception ex)
                {
                    result = SumUpResult.Unknown("SumUp has not confirmed the result yet. " + ex.Message);
                }
                running = false;
                w.Close();
            };

            w.ShowDialog();
            return result;
        }
    }
}
