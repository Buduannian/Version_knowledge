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

namespace 进度条控件
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += LessProgessBar_Loaded;
        }

        private void LessProgessBar_Loaded(object sender, RoutedEventArgs e)
        {
            int max = 100;
            progressbar.Minimum = 0;
            progressbar.Maximum=max;

            Task.Run(async () => {
                for (int i = 0; i < max; i++)
                {
                    Dispatcher.Invoke(() => { progressbar.Value = i; });
                    
                    await Task.Delay(200);
                }
            });
2
        }
    }
}