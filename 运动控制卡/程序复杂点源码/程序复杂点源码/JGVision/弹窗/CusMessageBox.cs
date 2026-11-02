using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.弹窗
{
    /// <summary>
    /// C#预定义弹窗 无法控制窗体大小 只能控制关闭时机
    /// </summary>
    public class CusMessageBox
    {
        #region 灵活的关闭MessageBox的弹框
        [DllImport("user32.dll")] //kerl32.dll
        private extern static IntPtr FindWindow(string s, string s1);
        [DllImport("user32.dll")]
        private extern static int PostMessage(IntPtr p, int msg, IntPtr n, IntPtr n2);
        private const int intColse = 0x10;

        /// <summary>
        /// 关闭预定义的MessageBox弹框 [formname 窗体类名 titlename:弹框标题名]
        /// </summary>
        public static void CloseMessageBox(string formname=null, string titlename = null)
        {
            //根据情况是选择窗体所在的类名 还是选择该窗体的标题名
            IntPtr ptr;
          
            ptr = FindWindow(formname, titlename);
            
        
            if (ptr != IntPtr.Zero)
            {
                PostMessage(ptr, intColse, IntPtr.Zero, IntPtr.Zero);
            }
        }
        #endregion
    }
}
