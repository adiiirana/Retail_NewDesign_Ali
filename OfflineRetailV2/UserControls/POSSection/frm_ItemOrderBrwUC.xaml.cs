using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OfflineRetailV2.UserControls.POSSection
{
    /// <summary>
    /// Interaction logic for frm_ItemOrderBrwUC.xaml
    /// </summary>
    public partial class frm_ItemOrderBrwUC : UserControl
    {
        public frm_ItemOrderBrwUC()
        {
            InitializeComponent();
            // first / last item: the button that cannot be used is faded
            foreach (Button b in new[] { btnUP, btnDown })
                b.IsEnabledChanged += (s, e) => ((Button)s).Opacity = (bool)e.NewValue ? 1 : 0.4;
        }

        private void BtnUP_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
