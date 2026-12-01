using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 命令
{
    /// <summary>
    /// CustCmdNotBusin.xaml 的交互逻辑
    /// </summary>
    public partial class CustCmdNotBusin : Window
    {
        public CustCmdNotBusin()
        {
            InitializeComponent();
        }
        public int testcmd(string str)
        {
            MessageBox.Show($"测试成功,参数{str}");
            return 1;
        }
    }
}
