using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace OfflineRetailV2.Controls
{
    /// <summary>
    /// Popups are drawn at fixed sizes (up to 1024 x 800). On a small screen, or with Windows display scaling
    /// (125% on 1024 x 768 leaves only 819 x 614), the part past the edge could not be seen or tapped.
    /// Every popup larger than the screen is scaled down as a whole to fit; popups that fit are left alone.
    /// </summary>
    public static class NdWindowFit
    {
        private static bool _registered;

        public static void Register()
        {
            if (_registered) return;
            _registered = true;
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler(Window_Loaded));
        }

        private static void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Window w = sender as Window;
            if (w == null || e.OriginalSource != w || w is MainWindow) return;
            Fit(w);
            // some forms change their height after opening (extra fields shown)
            w.SizeChanged -= Window_SizeChanged;
            w.SizeChanged += Window_SizeChanged;
        }

        private static void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Window w = (Window)sender;
            w.Dispatcher.BeginInvoke(new Action(() => Fit(w)), DispatcherPriority.Loaded);
        }

        /// <summary>The full screen while the till runs full screen, otherwise the area above the taskbar.</summary>
        private static Rect Available()
        {
            Window main = Application.Current != null ? Application.Current.MainWindow : null;
            if (main is MainWindow && main.WindowStyle == WindowStyle.None)
                return new Rect(0, 0, SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight);
            return SystemParameters.WorkArea;
        }

        private static void Fit(Window w)
        {
            try { Fit(w, Available()); } catch { }
        }

        private static Size DesignSize(DependencyObject o)
        {
            ModalWindow m = o as ModalWindow;
            if (m != null) return m.DesignSize;
            foreach (object c in LogicalTreeHelper.GetChildren(o))
            {
                DependencyObject d = c as DependencyObject;
                Size s = d != null && (d is System.Windows.Controls.Panel || d is ModalWindow) ? DesignSize(d) : Size.Empty;
                if (!s.IsEmpty) return s;
            }
            return Size.Empty;
        }

        internal static void Fit(Window w, Rect area)
        {
            FrameworkElement body = w.Content as FrameworkElement;
            if (body == null || w.WindowState != WindowState.Normal || w.ActualWidth < 1 || w.ActualHeight < 1) return;
            // the size the popup asks for: Windows cuts a window off at the screen size, so ActualHeight can be too small
            double fullW = w.ActualWidth, fullH = w.ActualHeight;
            if (w.SizeToContent == SizeToContent.Manual)
            {
                if (w.Width > fullW) fullW = w.Width;
                if (w.Height > fullH) fullH = w.Height;
                // only while the window really is as tall / wide as Windows allows, and only for the first fit
                Size design = body.LayoutTransform is ScaleTransform ? Size.Empty : DesignSize(body);
                if (!design.IsEmpty)
                {
                    if (fullH >= SystemParameters.PrimaryScreenHeight && design.Height > fullH) fullH = design.Height;
                    if (fullW >= SystemParameters.PrimaryScreenWidth && design.Width > fullW) fullW = design.Width;
                }
            }
            else
            {
                body.Measure(new Size(w.SizeToContent == SizeToContent.Height ? w.ActualWidth : double.PositiveInfinity,
                                      w.SizeToContent == SizeToContent.Width ? w.ActualHeight : double.PositiveInfinity));
                fullW = Math.Max(fullW, body.DesiredSize.Width);
                fullH = Math.Max(fullH, body.DesiredSize.Height);
                w.InvalidateMeasure();
            }
            double k = Math.Min(area.Width / fullW, area.Height / fullH);
            if (k > 0.998) return;

            ScaleTransform old = body.LayoutTransform as ScaleTransform;
            double s = k * (old != null ? old.ScaleX : 1);
            double width = fullW * k, height = fullH * k;
            w.MinWidth = 0;
            w.MinHeight = 0;
            body.LayoutTransform = new ScaleTransform(s, s);
            if (w.SizeToContent == SizeToContent.Manual || w.SizeToContent == SizeToContent.Height) w.Width = width;
            if (w.SizeToContent == SizeToContent.Manual || w.SizeToContent == SizeToContent.Width) w.Height = height;
            w.Left = area.Left + (area.Width - width) / 2;
            w.Top = area.Top + (area.Height - height) / 2;
        }
    }
}
