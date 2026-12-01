using System.Diagnostics;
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

namespace Popup控件
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Run_MouseEnter(object sender, MouseEventArgs e)
        {
            pop.IsOpen=true;
        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            string url = ((Hyperlink)sender).NavigateUri.ToString();
            //打卡链接
            Process.Start(new ProcessStartInfo(url) { UseShellExecute=true});
        }

        private void txtCard_GotFocus(object sender, RoutedEventArgs e)
        {
            popRemark.IsOpen=true;
        }

        private void txtCard_LostFocus(object sender, RoutedEventArgs e)
        {
            popRemark.IsOpen = false;
        }
    }
}