using JGVision.自定义控件类.Combox添加Treeview;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision.自定义控件类
{
    public partial class Test_Frm : Form
    {
        public Test_Frm()
        {
            InitializeComponent();
        }

        private void Test_Frm_Load(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            treeComBox1.AddTreeNode();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            treeComBox1.treeCombo.Text = "1234";
        }
    }
}
