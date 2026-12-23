// Sam Park @ Mental Code Master 2019
//-----------------------------------------------------------
using System.Windows;
using System.Windows.Controls;

namespace OfflineRetailV2
{
    /// <summary>
    /// Interaction logic for MessageBoxWindow.xaml
    /// </summary>
    public partial class MessageBoxWindow : Window
    {
        private MessageBoxButton messageBoxButton = MessageBoxButton.OK;

        static MessageBoxWindow()
        {
            Result = MessageBoxResult.None;
        }

        public MessageBoxWindow()
        {
            InitializeComponent();
            ModalWindow.CloseCommand = new CommandBase(OnCloseCommand);
            // new design: rounded corners
            dlgBody.SizeChanged += (s, e) => dlgBody.Clip = new System.Windows.Media.RectangleGeometry(new Rect(dlgBody.RenderSize), 18, 18);
        }

        // new design: header icon + tint follow the message type
        private void ApplyIcon(MessageBoxImage image, MessageBoxButton button)
        {
            string key = "MbIconInfo", color = "#0B1F4D", tile = "#EEF2F8";
            switch (image)
            {
                case MessageBoxImage.Error: key = "MbIconError"; color = "#D32F2F"; tile = "#FDECEC"; break;          // also Hand / Stop
                case MessageBoxImage.Warning: key = "MbIconWarning"; color = "#D9822B"; tile = "#FFF4E0"; break;      // also Exclamation
                case MessageBoxImage.Question: key = "MbIconQuestion"; break;
                case MessageBoxImage.None:
                    if (button == MessageBoxButton.YesNo || button == MessageBoxButton.YesNoCancel) key = "MbIconQuestion";
                    break;
            }
            iconBadge.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(tile));
            iconPath.Data = (System.Windows.Media.Geometry)FindResource(key);
            iconPath.Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
        }

        // new design: the header X behaves like the "no / cancel" choice of the current button set
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (messageBoxButton == MessageBoxButton.YesNo) Result = MessageBoxResult.No;
            else if (messageBoxButton == MessageBoxButton.OKCancel || messageBoxButton == MessageBoxButton.YesNoCancel) Result = MessageBoxResult.Cancel;
            else Result = MessageBoxResult.OK;
            Close();
        }

        private void OnCloseCommand(object obj)
        {
            Close();
        }

        private static MessageBoxResult Result { get; set; }

        public MessageBoxResult Show(string text, string caption, MessageBoxButton button, MessageBoxImage image, Grid blur = null /*, bool? whichButtonIsDefault = null*/)
        {
            Title = caption;
            TitleTextBlock.Text = Title;
            ContentTextBlock.Text = text;


            if (ContentTextBlock.Text.Length <= 69)
            {
                ContentTextBlock.SetValue(FontSizeProperty, 17.0);
            }
            else if ((ContentTextBlock.Text.Length >= 70) && (ContentTextBlock.Text.Length <= 90))
            {
                ContentTextBlock.SetValue(FontSizeProperty, 16.0);
            }
            else if ((ContentTextBlock.Text.Length >= 91) && (ContentTextBlock.Text.Length <= 110))
            {
                ContentTextBlock.SetValue(FontSizeProperty, 15.5);
            }
            else if ((ContentTextBlock.Text.Length >= 111) && (ContentTextBlock.Text.Length <= 130))
            {
                ContentTextBlock.SetValue(FontSizeProperty, 15.0);
            }
            else if ((ContentTextBlock.Text.Length >= 131) && (ContentTextBlock.Text.Length <= 150))
            {
                ContentTextBlock.SetValue(FontSizeProperty, 14.5);
            }
            else
            {
                ContentTextBlock.SetValue(FontSizeProperty, 14.0);
            }

            LeftButton.Visibility = RightButton.Visibility = CenterButton.Visibility = Visibility.Collapsed;
            LeftButton.IsDefault = RightButton.IsDefault = false;
            Grid.SetColumn(LeftButton, 0);
            Grid.SetColumn(CenterButton, 4);
            Grid.SetColumn(RightButton, 8);
            Grid.SetColumnSpan(LeftButton, 3);
            Grid.SetColumnSpan(CenterButton, 3);
            Grid.SetColumnSpan(RightButton, 3);

            messageBoxButton = button;
            ApplyIcon(image, button);

            switch (button)
            {
                case MessageBoxButton.OK:
                    RightButton.Visibility = Visibility.Visible;
                    RightButton.Content = "OK";
                    RightButton.IsDefault = true;
                    Grid.SetColumn(RightButton, 2);
                    Grid.SetColumnSpan(RightButton, 7);
                    RightButton.Width = 176;
                    break;

                case MessageBoxButton.OKCancel:
                    RightButton.Content = "OK"; LeftButton.Content = "Cancel";
                    LeftButton.Visibility = RightButton.Visibility = Visibility.Visible;

                    RightButton.IsDefault = true;
                    Grid.SetColumn(LeftButton, 0);
                    Grid.SetColumn(RightButton, 6);
                    Grid.SetColumnSpan(LeftButton, 5);
                    Grid.SetColumnSpan(RightButton, 5);
                    //if (whichButtonIsDefault == true) LeftButton.IsDefault = true;
                    //else RightButton.IsDefault = true;
                    break;

                case MessageBoxButton.YesNo:
                    CenterButton.Content = "Cancel" ; RightButton.Content = "Confirm";
                    CenterButton.Visibility = RightButton.Visibility = Visibility.Visible;
                    RightButton.IsDefault = true;

                    if (text == "Do you want to void order and exit?")
                    {
                        CenterButton.Content = "Go Back"; RightButton.Content = "Yes";

                        //Grid.SetColumn(CenterButton, 0);
                        //Grid.SetColumn(RightButton, 6);
                        //Grid.SetColumnSpan(CenterButton, 5);
                        //Grid.SetColumnSpan(RightButton, 5);
                    }
                    //else    //  swap cancel and confirm buttons
                    //{
                    Grid.SetColumn(RightButton, 0);
                    Grid.SetColumn(CenterButton, 6);
                    Grid.SetColumnSpan(RightButton, 5);
                    Grid.SetColumnSpan(CenterButton, 5);
                    //}

                    //if (whichButtonIsDefault == true) LeftButton.IsDefault = true;
                    //else RightButton.IsDefault = true;
                    break;

                case MessageBoxButton.YesNoCancel:
                    LeftButton.Content = "Cancel"; CenterButton.Content = "No"; RightButton.Content = "Yes";
                    LeftButton.Visibility = RightButton.Visibility = CenterButton.Visibility = Visibility.Visible;

                    RightButton.IsDefault = true; //if (whichButtonIsDefault == true)
                    LeftButton.IsDefault = true; //else if (whichButtonIsDefault == false)
                    CenterButton.IsDefault = true; //else RightButton.IsDefault = true; 
                    break;
            }

            if (blur != null)
                blur.Visibility = Visibility.Visible;

            ShowDialog();

            if (blur != null)
                blur.Visibility = Visibility.Collapsed;

            return Result;
        }

        public MessageBoxResult ShowLargeScrollable(string mainText, string detailText, string caption, MessageBoxButton button, MessageBoxImage image, Grid blur = null)
        {
            this.Width = 480;
            this.Height = 340;

            if (!(ContentTextBlock.Parent is ScrollViewer))
            {
                var parent = ContentTextBlock.Parent as Panel;
                if (parent != null)
                {
                    int index = parent.Children.IndexOf(ContentTextBlock);
                    parent.Children.Remove(ContentTextBlock);

                    ScrollViewer sv = new ScrollViewer();
                    sv.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
                    sv.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
                    sv.Margin = ContentTextBlock.Margin;

                    ContentTextBlock.Margin = new Thickness(0);
                    sv.Content = ContentTextBlock;

                    if (parent is Grid)
                    {
                        Grid.SetRow(sv, Grid.GetRow(ContentTextBlock));
                        Grid.SetColumn(sv, Grid.GetColumn(ContentTextBlock));
                        Grid.SetColumnSpan(sv, Grid.GetColumnSpan(ContentTextBlock));
                        Grid.SetRowSpan(sv, Grid.GetRowSpan(ContentTextBlock));
                    }
                    parent.Children.Insert(index, sv);
                }
            }

            Title = caption;
            TitleTextBlock.Text = Title;
            ContentTextBlock.Text = string.Empty;
            ContentTextBlock.Inlines.Clear();
            ContentTextBlock.Inlines.Add(new System.Windows.Documents.Run(mainText + "\n\n") { FontSize = 16.0 });
            ContentTextBlock.Inlines.Add(new System.Windows.Documents.Run(detailText) { FontSize = 13.0 });

            LeftButton.Visibility = RightButton.Visibility = CenterButton.Visibility = Visibility.Collapsed;
            LeftButton.IsDefault = RightButton.IsDefault = false;
            Grid.SetColumn(LeftButton, 0);
            Grid.SetColumn(CenterButton, 4);
            Grid.SetColumn(RightButton, 8);
            Grid.SetColumnSpan(LeftButton, 3);
            Grid.SetColumnSpan(CenterButton, 3);
            Grid.SetColumnSpan(RightButton, 3);

            messageBoxButton = button;
            ApplyIcon(image, button);

            switch (button)
            {
                case MessageBoxButton.OK:
                    RightButton.Visibility = Visibility.Visible;
                    RightButton.Content = "OK";
                    RightButton.IsDefault = true;
                    Grid.SetColumn(RightButton, 2);
                    Grid.SetColumnSpan(RightButton, 7);
                    RightButton.Width = 176;
                    break;

                case MessageBoxButton.OKCancel:
                    RightButton.Content = "OK"; LeftButton.Content = "Cancel";
                    LeftButton.Visibility = RightButton.Visibility = Visibility.Visible;
                    RightButton.IsDefault = true;
                    Grid.SetColumn(LeftButton, 0);
                    Grid.SetColumn(RightButton, 6);
                    Grid.SetColumnSpan(LeftButton, 5);
                    Grid.SetColumnSpan(RightButton, 5);
                    break;
            }

            if (blur != null) blur.Visibility = Visibility.Visible;
            ShowDialog();
            if (blur != null) blur.Visibility = Visibility.Collapsed;

            return Result;
        }

        public MessageBoxResult Show(string text, string caption, MessageBoxButton button, Grid blur = null)
        {
            MessageBoxImage image = MessageBoxImage.Information;
            switch (button)
            {
                case MessageBoxButton.YesNo:
                case MessageBoxButton.YesNoCancel:
                    image = MessageBoxImage.Question;
                    break;
            }
            return Show(text, caption, button, image, blur);
        }

        private void CenterButton_Click(object sender, RoutedEventArgs e)
        {
            if (messageBoxButton == MessageBoxButton.YesNoCancel) Result = MessageBoxResult.No;
            if (messageBoxButton == MessageBoxButton.YesNo) Result = MessageBoxResult.No;

            Close();
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e)
        {
            if (messageBoxButton == MessageBoxButton.YesNo) Result = MessageBoxResult.No;
            else if (messageBoxButton == MessageBoxButton.OKCancel) Result = MessageBoxResult.Cancel;
            else if (messageBoxButton == MessageBoxButton.YesNoCancel) Result = MessageBoxResult.Cancel;

            Close();
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            if (messageBoxButton == MessageBoxButton.YesNo) Result = MessageBoxResult.Yes;
            else if (messageBoxButton == MessageBoxButton.OKCancel) Result = MessageBoxResult.OK;
            else if (messageBoxButton == MessageBoxButton.OK) Result = MessageBoxResult.OK;
            else if (messageBoxButton == MessageBoxButton.YesNoCancel) Result = MessageBoxResult.Yes;

            Close();
        }
    }
}