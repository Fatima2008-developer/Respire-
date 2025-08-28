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

namespace Respire_
{
    /// <summary>
    /// Interaction logic for Chronic_Bronchitis.xaml
    /// </summary>
    public partial class Chronic_Bronchitis : Page
    {
        public Chronic_Bronchitis()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
                if (NavigationService.CanGoBack)
                {
                NavigationService.GoBack();
                }
        }
    }
}
