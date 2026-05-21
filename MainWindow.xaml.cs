using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace multipleWindows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            filess.Visibility = Visibility.Hidden;
            gamess.Visibility = Visibility.Hidden;
        }

        private void btnFile_Click(object sender, RoutedEventArgs e)
        {
            filess.Visibility = Visibility.Hidden;
            gamess.Visibility = Visibility.Visible;
        }

        private void btnGScreen_Click(object sender, RoutedEventArgs e)
        {
            filess.Visibility = Visibility.Visible;
            gamess.Visibility = Visibility.Hidden;
        }
    }
}