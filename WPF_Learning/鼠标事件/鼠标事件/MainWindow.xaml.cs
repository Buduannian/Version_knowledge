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

namespace 鼠标事件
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
        bool IsShowPoint = false;
        //private void Grid_MouseMove(object sender, MouseEventArgs e)
        //{
        //    Point pt = e.GetPosition(this);
        //    txtPoint.Text = $"现在的坐标是:{pt.X} {pt.Y}";
        //}

        private void Grid_MouseMove_1(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if(IsShowPoint) 
            {

                System.Windows.Point pt = e.GetPosition(this);
                txtPoint.Text = $"现在的坐标是:{pt.X} {pt.Y}";
            }
            
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            IsShowPoint = true;
        }

        private void Grid_MouseUp(object sender, MouseButtonEventArgs e)
        {
            IsShowPoint = false;

        }
    }
}