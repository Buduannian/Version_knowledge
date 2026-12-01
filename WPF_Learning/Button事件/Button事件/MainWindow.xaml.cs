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

namespace Button事件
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

        string result = " ";
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            foreach(var item in spCountry.Children)
            {
                if(item is RadioButton rb)
                {
                    if(rb.IsChecked == true)
                    {
                        result += (string)rb.Content;
                    }

                }
            }

            foreach (var item in spSex.Children)
            {
                if (item is RadioButton rb)
                {
                    if (rb.IsChecked == true)
                    {
                        result += (string)rb.Content;
                    }

                }
            }

            MessageBox.Show(result);
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb) 
            {
                if( rb.IsChecked == true)
                    MessageBox.Show($"我选中了{rb.Content}");
            }

        }

        private void spSex_Checked(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is RadioButton rb)
            {
                MessageBox.Show($"我选中了{rb.Content}");
            }
        }
    }
}