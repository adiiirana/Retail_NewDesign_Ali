// Sam Park @ Mental Code Master 2019
//-----------------------------------------------------------
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OfflineRetailV2.Controls
{
    public class ModalWindow : ContentControl
    {
        private Button CloseButton;

        static ModalWindow()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ModalWindow), new FrameworkPropertyMetadata(typeof(ModalWindow)));
        }

        public ModalWindow() : base()
        {
        }

        /// <summary>New design: the X sits in the top right corner of the card instead of beside it.</summary>
        public static readonly DependencyProperty CloseInsideProperty = DependencyProperty.Register("CloseInside", typeof(bool), typeof(ModalWindow), new PropertyMetadata(false));
        public bool CloseInside { get { return (bool)GetValue(CloseInsideProperty); } set { SetValue(CloseInsideProperty, value); } }

        public CommandBase CloseCommand { get; set; }

        /// <summary>Size the popup was designed at, read before the window is shown: Windows trims a window to
        /// the screen and overwrites its Width/Height, so NdWindowFit could not tell how much was cut off.</summary>
        internal Size DesignSize = Size.Empty;

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (!DesignSize.IsEmpty) return;
            DependencyObject d = this;
            while (d != null && !(d is Window)) d = LogicalTreeHelper.GetParent(d);
            Window w = d as Window;
            if (w != null && !w.IsLoaded && w.Width > 0 && w.Height > 0) DesignSize = new Size(w.Width, w.Height);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            CloseButton = GetTemplateChild("CloseButton") as Button;
            //CloseButton.Focusable = false;
            //CloseButton.IsTabStop = false;

            CloseButton.Click -= CloseButton_Click;
            CloseButton.Click += CloseButton_Click;
            this.PreviewKeyDown += new KeyEventHandler(CustomWindow_PreviewKeyDown);
        }

        private void CustomWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            /*if (e.Key == Key.Enter && e.IsToggled == true || (sender as Button) == null)
            {
                TraversalRequest request = new TraversalRequest(FocusNavigationDirection.Next);
                UIElement keyboardFocus = Keyboard.FocusedElement as UIElement;
                if (keyboardFocus != null)
                {
                    keyboardFocus.MoveFocus(request);
                }
            }*/
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseCommand?.Execute(sender);
        }
    }
}