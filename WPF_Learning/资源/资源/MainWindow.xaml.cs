using System.Security.Policy;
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

namespace 资源
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();//逻辑树完成
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            //显示图片
            //绝对路径
            //img.Source = new BitmapImage(new Uri("C:\\Users\\20765\\Desktop\\buduan.png"));

            //相对路径 必须是资源
            //img.Source = new BitmapImage(new Uri(@"\buduan.png",UriKind.Relative));

            //通过包的方式 pack uri 进行引用资源
            img.Source = new BitmapImage(new Uri("pack://application:,,,/buduan.png"));
        }
    }
}