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

namespace CheckBoxControls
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


        private void lst_Click(object sender, RoutedEventArgs e)
        {
            //事件是由checkbox触发的，将lisbox选项设置成checkbox
            if(e.OriginalSource is CheckBox)
            {
                lst.SelectedItem = e.OriginalSource;
            }

            //获取具体的选项
            if (lst.SelectedItem != null)
            {
                if(e.OriginalSource is CheckBox cb)
                {
                    txtInfo.Text = $"第{lst.SelectedIndex}项，选择的内容是{cb.Content}，选择的状态是{cb.IsChecked}";
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string result = "";
            foreach (var item in lst.Items)
            {
                if (item is CheckBox cb)
                {
                    if (cb.IsChecked == true)
                    {
                        result += $"{cb.Content},";
                    }
                }
            }
            result.TrimEnd(',');
            MessageBox.Show(result);
        }
    }
}