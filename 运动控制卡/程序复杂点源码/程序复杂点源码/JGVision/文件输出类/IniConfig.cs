using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace JGVision
{
    public class IniConfig
    {
        //一般API函数都是静态的
        [DllImport("kernel32.dll")]//返回值=0 表示写入失败  !=0表示写入成功
        private static extern int WritePrivateProfileString(string node, string name, string value, string file);

        [DllImport("kernel32.dll")]//返回值是读取到的字符串的长度 返回值=0 表示读取失败 !=0表示读取成功
        private static extern int GetPrivateProfileString(string node, string name, string defaultvalue, StringBuilder context, int size, string file);

        [DllImport("kernel32.dll")]//返回值是读取到的字符串的长度 返回值=0 表示读取失败 !=0表示读取成功 获取指定的节点下的所有项名以及项对应的值的列表
        private static extern int GetPrivateProfileSection(string section, byte[]retval,int size,string filepath);

        [DllImport("kernel32.dll")]
        private static extern bool Beep(int equ, int mils);

        public void Play(int equ)
        {
            Beep(equ, 1000);//1000表示播放声音持续的时间 单位为毫秒 1000毫秒=1秒  equ表示音乐的频率 不同的频率表现出来是不同的声音
        }
        //向配置文件里面写入数据
        public bool WriteConfig(string node, string name, string value, string file)
        {
            if (WritePrivateProfileString(node, name, value, file) > 0)
            {
                return true;
            }
            else { return false; }
        }
        //读取配置文件数据
        public string ReadConfig(string node, string name, string file)
        {
            int size = 1024;
            StringBuilder build = new StringBuilder(size);
            GetPrivateProfileString(node, name, "", build, size, file);
            return build.ToString();
        }
        //读取指定节点下面所有的项以及项对应的值
        public Dictionary<string,string> GetChildNodes(string section,string filepath)
        {
            byte[] buffer = new byte[65536];//64KB 缓冲区
            int bytesread=GetPrivateProfileSection(section,buffer,buffer.Length,filepath);
            Dictionary<string,string>childnodes=new Dictionary<string, string>();
            if(bytesread>0)
            {
                string[]keyvaluepairs=Encoding.GetEncoding("GB2312").GetString(buffer,0,bytesread).Split('\0').Where(s=>!string.IsNullOrEmpty(s)).ToArray();
                foreach(string pair in keyvaluepairs)
                {
                   string[] keyvalue= pair.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                   if(keyvalue.Length==2)
                   {
                        childnodes.Add(keyvalue[0], keyvalue[1]);
                   }
                   else if(keyvalue.Length==1)
                    {
                        childnodes.Add(keyvalue[0], "专用口");
                    }
                }
            }
            return childnodes;
        }
    }
}
