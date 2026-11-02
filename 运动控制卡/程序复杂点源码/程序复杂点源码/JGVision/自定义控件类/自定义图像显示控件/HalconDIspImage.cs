using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using JGVision.硬件类.相机;
using H = HalconDotNet.HOperatorSet;//可以将一个类另外起一个别名 

namespace JGVision.自定义控件类.自定义图像显示控件
{
    public partial class HalconDIspImage : UserControl
    {
        public HalconDIspImage()
        {
            InitializeComponent();
        }
        HTuple windowHandle = null;//窗体句柄
        public HObject image = null;//存放图像变量
        bool isScale=default(bool);//是否缩放
        double Freq { set; get; } = 0;//存放帧率 

        public event Action<double>  FreqEvent = null;//帧率回调事件

        PointF spoint;//存放鼠标左键的坐标值

        public  HObject resultXld { set; get; } = null;//存放结果轮廓
        public StringBuilder resultString {  set; get; } =null;//存放结果文本
        HObject resultXldList = new HObject();//存放结果轮廓集合
        private void HalconDIspImage_Load(object sender, EventArgs e)
        {
            //注册鼠标事件
            hwind.HMouseDown += Hwind_HMouseDown;//添加鼠标按下事件
            hwind.HMouseUp += Hwind_HMouseUp;//添加鼠标弹起事件
            hwind.HMouseMove += Hwind_HMouseMove;//添加鼠标移动事件
            hwind.HMouseWheel += Hwind_HMouseWheel;//添加鼠标滑轮事件
            windowHandle = hwind.HalconWindow;//调用属性获得窗体句柄
        }
        /// <summary>
        /// 注册相机采集图像回调事件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="camera"></param>
        public void RegisterCameraCallBackEvent<T>( T camera )where T : Camera
        {
            (camera as T).CallBackImageEvent += CallBackImageEvent;
        }

        private void CallBackImageEvent(HObject arg1, int arg2)
        {
            DispImage(arg1);
        }

        //统计帧率
        Stopwatch count=new Stopwatch();
        long frameCount = 0;
        /// <summary>
        /// 计算帧率
        /// </summary>
        void CountFreq()
        {
            if(!count.IsRunning)
            {
                count.Restart();
                frameCount = 0;
            }
            Interlocked.Increment(ref frameCount);
            double seconds = count.ElapsedMilliseconds / 1000d;
            if(seconds>=1)
            {
                Freq = frameCount / seconds;
                frameCount = 0;
                count.Restart();
            }     
            FreqEvent?.Invoke(Freq);
        }
        public void StopCount()
        {
            count.Stop();
            frameCount = 0;
         
        }
        /// <summary>
        /// 显示图片
        /// </summary>
        /// <param name="orgimage"></param>
        void DispImage(HObject orgimage=null)
        {
            if (windowHandle is null) return;
            if (image==null&&orgimage==null) return;
         
            //计算帧率 待定
            BeginInvoke(new Action(() => CountFreq()));
            if (image is null )
            {
                image = orgimage;
                H.SetWindowParam(windowHandle, "flush", "true");
            }

            image = orgimage;

            SetImageFitHwindow();
          
            H.DispObj(image, windowHandle);
            if(!TestXlsIsEmpty(resultXld))
            {
                H.SetColor(windowHandle, "red");
                H.DispObj(resultXld, windowHandle);
            }
            if(resultString!=null&&resultString.Length>0)
            {
                H.SetFont(windowHandle, "宋体-12");
                H.DispText(windowHandle,resultString.ToString(),"image","top","center","green",null,null);
            }
            H.FlushBuffer(windowHandle);
        }
        bool TestXlsIsEmpty(HObject xld)
        {
            H.GenEmptyObj(out HObject txld);
            H.TestEqualObj(xld, txld, out HTuple isequal);
            if(isequal==true)
            {
                return true;
            }
            else 
            return false;
        }
        private void Hwind_HMouseWheel(object sender, HalconDotNet.HMouseEventArgs e)
        {
            try
            {
                isScale = true;
                H.GetMposition(windowHandle, out HTuple row, out HTuple col, out HTuple button);
                H.GetPart(windowHandle, out HTuple row1, out HTuple col1, out HTuple row2, out HTuple col2);
                double rowMove1 = (row1 - row) * 0.2;
                double colMove1 = (col1 - col) * 0.2;
                double rowMove2 = (row2 - row) * 0.2;
                double colMove2 = (col2 - col) * 0.2;
                if (e.Delta > 0)
                {
                    H.SetPart(windowHandle, row1 + rowMove1, col1 + colMove1, row2 + rowMove2, col2 + colMove2);
                }
                else if (e.Delta < 0)
                {
                    H.SetPart(windowHandle, row1 - rowMove1, col1 - colMove1, row2 - rowMove2, col2 - colMove2);
                }
                H.ClearWindow(windowHandle);

                DispImage(image);
            }
            catch { return; }
        }
   
        private void Hwind_HMouseMove(object sender, HalconDotNet.HMouseEventArgs e)
        {
            try
            {
                if (spoint.X == 0 && spoint.Y == 0) return;
                if (e.Button == MouseButtons.Left)
                {
                    H.GetMposition(windowHandle, out HTuple row, out HTuple col, out HTuple button);
                    double rowMove = row - spoint.X;
                    double colMove = col - spoint.Y;
                    H.GetPart(windowHandle, out HTuple row1, out HTuple col1, out HTuple row2, out HTuple col2);
                    H.SetPart(windowHandle, row1 - rowMove, col1 - colMove, row2 - rowMove, col2 - colMove);

                    H.ClearWindow(windowHandle);

                    DispImage(image);
                }
            }
            catch { return; }
        }
        HTuple newx1, newy1, newx2, newy2;
        private void Hwind_HMouseUp(object sender, HalconDotNet.HMouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left)
                {

                    spoint = new PointF(0, 0);
                    DispImage(image);

                }
                else if (e.Button == MouseButtons.Right)
                {

                    spoint = new PointF(0, 0);

                    H.GetWindowExtents(windowHandle, out HTuple row1, out HTuple col1, out HTuple width, out HTuple height);
                    if (image is null)
                        H.SetPart(windowHandle, 0, 0, height.D, width.D);
                    else
                        H.SetPart(windowHandle, newy1, newx1, newy2, newx2);
                    H.ClearWindow(windowHandle);
                    DispImage(image);
                    isScale = false;
                }

            }
            catch { return; }
        }

        private void Hwind_HMouseDown(object sender, HalconDotNet.HMouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left)
                {

                    H.GetMposition(windowHandle, out HTuple row, out HTuple col, out HTuple button);

                    spoint = new PointF(row, col);
                   
                }
            }
            catch { return; }
        }
        /// <summary>
        /// 使图片不会变形
        /// </summary>
        private void SetImageFitHwindow()
        {
            if (!isScale)
            {
                // 设置显示大小
                H.GetImageSize(image, out HTuple imgWidth, out HTuple imgHeight);
                H.GetWindowExtents(windowHandle, out HTuple row, out HTuple col, out HTuple winWidth, out HTuple winHeight);
                double ratioWidth = (1.0) * imgWidth / winWidth;
                double ratioHeight = (1.0) * imgHeight / winHeight;

                HTuple row1, column1, row2, column2;
                if (ratioWidth >= ratioHeight)
                {
                    row1 = -(1.0) * ((winHeight * ratioWidth) - imgHeight) / 2;
                    column1 = 0;
                    row2 = row1 + winHeight * ratioWidth;
                    column2 = column1 + winWidth * ratioWidth;
                }
                else
                {
                    row1 = 0;
                    column1 = -(1.0) * ((winWidth * ratioHeight) - imgWidth) / 2;
                    row2 = row1 + winHeight * ratioHeight;
                    column2 = column1 + winWidth * ratioHeight;
                }
                newx1 = column1;
                newy1 = row1;
                newx2 = column2;
                newy2 = row2;
                H.SetPart(windowHandle, row1, column1, row2, column2);
            }
        }
    }
}
