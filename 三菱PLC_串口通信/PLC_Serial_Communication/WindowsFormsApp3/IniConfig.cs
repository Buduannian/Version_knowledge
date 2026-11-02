using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;
using System.IO;//允许使用特性来访问api函数
namespace WindowsFormsApp3
{
    public class IniConfig
    {
        [DllImport("kernel32.dll")]
        private extern static int WritePrivateProfileString(string title,
                                                            string keyname ,
                                                            string value,
                                                            string filepath);

        [DllImport("kernel32.dll")]
        //读取INI文件
        private extern static int GetPrivateProfileString(string title,
                                                   string keyname,
                                                   string defaultvalue,
                                                   StringBuilder value,
                                                   int size,
                                                   string filepath);

        [DllImport("kernel32.dll")]
        //控制蜂鸣器
        private extern static int Beep(int frq, int time);//频率 持续时间

        public bool WriteIniConfig(string title, string keyname, string value, string filepath)
        {
            int ret = WritePrivateProfileString(title, keyname, value, filepath);
            if (ret != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public string ReadIniConfig(string tile, string keyname, string filepath)
        {
            StringBuilder buile = new StringBuilder(2048);
            int ret = GetPrivateProfileString(tile, keyname, "", buile, 2048, filepath);
            if (ret != 0)
            {
                return buile.ToString();
            }
            else { return string.Empty; }
        }

        public bool ControlBeep(int frq, int time)
        {
            int ret = Beep(frq, time);
            if (ret != 0) { return true; }
            else return false;
        }


    }

    
}
