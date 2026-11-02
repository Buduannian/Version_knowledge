using DogLock;
using JGVision.硬件类.运动板卡;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Threading.Tasks;
using System.Windows.Forms;
using SurPlusTime;
using JGVision.硬件类.相机;
using System.Threading;
using JGVision.自定义控件类;
using HalconDotNet;


namespace JGVision
{
    internal static class Program
    {
        readonly static string loadName = "欢迎使用本公司软件";
   
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
  

            Application.Run(Camera_Frm.Instance);
   
        }



    }
}
