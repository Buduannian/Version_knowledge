using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using H = HalconDotNet.HOperatorSet;
namespace JGVision.自定义控件类.自定义图像显示控件
{
    public partial class HDraw : UserControl
    {
        public HDraw()
        {
            InitializeComponent();
        }
        HTuple hwind = null;
        HTuple fatherWindow;
        HTuple disp_x_y_pos;
        HObject image;

        private void HDraw_Load(object sender, EventArgs e)
        {
            fatherWindow = this.Handle;
            H.OpenWindow(0, 0, this.Width, this.Height, fatherWindow, "visible", "", out hwind);
            this.MouseDown += HDraw_MouseDown;
            this.MouseMove += HDraw_MouseMove;
            this.MouseWheel += HDraw_MouseWheel;
        }

        private void HDraw_MouseWheel(object sender, MouseEventArgs e)
        {
            
        }

        private void HDraw_MouseMove(object sender, MouseEventArgs e)
        {
          
        }

        private void HDraw_MouseDown(object sender, MouseEventArgs e)
        {
          
        }
    }
    public enum CoordSystemDir
    {
        机台坐标系在左上角,
        机台坐标系在左下角,
        机台坐标系在右上角,
        机台坐标系在右下角,
    }
}
