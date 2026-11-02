using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Text;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Xml.Schema;
using System.Xml.Serialization;
using System.Xml;
using System.Xml.Linq;
using System.Management;
using System.Reflection.Emit;

using Sunny.UI.Win32;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using Sunny.UI;
using JGVision.硬件类.运动板卡;


namespace JGVision
{
    public class PublicMethod
    {
        #region 获取本机内存占用率和CPU使用率
        /// <summary>
        /// 获取程序在本机的内存占用率
        /// </summary>
        /// <returns></returns>
        static ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
        static ManagementClass mos = new ManagementClass("Win32_OperatingSystem");
        public static string GetLocalMemoryUsage()
        {
            //获得物理总内存 
            long m_PhysicalMemory = 0;

            ManagementObjectCollection moc = mc.GetInstances();
            foreach (ManagementObject mo in moc)
            {
                if (mo["TotalPhysicalMemory"] != null)
                {
                    m_PhysicalMemory = long.Parse(mo["TotalPhysicalMemory"].ToString());
                }
            }
            //获得可用内存
            long availablebytes = 0;

            foreach (ManagementObject mo in mos.GetInstances())
            {
                if (mo["FreePhysicalMemory"] != null)
                {
                    availablebytes = 1024 * long.Parse(mo["FreePhysicalMemory"].ToString());
                }
            }

            double memory = Math.Round((((double)m_PhysicalMemory - (double)availablebytes) / (double)m_PhysicalMemory) * 100d, 1);

            return memory.ToString();
        }
        /// <summary>
        /// 获取当前进程使用内存
        /// </summary>
        /// <returns></returns>
        static Process currentProcess = Process.GetCurrentProcess();
        public static string GetCurrentUsageMemory()
        {
            // 获取当前进程
            // 获取当前进程的工作集(物理内存)
            long workingSet = currentProcess.WorkingSet64;

            double merory = Math.Round(workingSet / 1024d / 1024d, 1);
            return merory.ToString();
        }
        /// <summary>
        /// 获取本机的CPU占用率
        /// </summary>
        /// <returns></returns>
        static PerformanceCounter cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        public static string GetLocalCpuUsage()
        {


            double cpuUsage = Math.Round(cpuCounter.NextValue(), 1);


            return cpuUsage.ToString();
        }
        #endregion

        #region 通过类名返回类的实例
        /// <summary>
        /// 通过类名字符串返回类的类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="className">包含命名空间名</param>
        /// <returns></returns>
        /// <summary>
        public static T StringConvertType<T>(string className) where T : class
        {
            Type type = Type.GetType(className);
           
            object obj = type.CreateInstance();
            return (T)obj;
        }
        #endregion

        #region 获取枚举常量的描述性信息
        /// <summary>
        /// 获取枚举类中成员的描述性文字
        /// </summary>
        /// <param name="enum1"></param>
        /// <returns></returns>
        public static string[] GetEnumDescriptionString<T>(params string[] names) where T : struct
        {
            List<string> list = new List<string>();
            foreach (var v in names)
            {
                string value = v.ToString();
                Type type = typeof(T);
                var fied = type.GetField(value);
                object[] obj = fied.GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (obj is null || obj.Length == 0)  //当描述属性特性没有时，继续循环
                    continue;
                DescriptionAttribute descriptionAttribute = (DescriptionAttribute)obj[0];
                list.Add(descriptionAttribute.Description);
            }
            return list.ToArray();
        }
        /// <summary>
        /// 通过枚举项的描述文字来获取枚举项的名称
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="description"></param>
        /// <returns></returns>
        public static string GetEnumNameByDescription<T>(string description)
        {
            FieldInfo[] fields = typeof(T).GetFields();
            foreach (var field in fields)
            {
                if (Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attribute)
                {
                    if (attribute.Description == description)
                        return field.Name;
                }
                else
                {
                    // 如果没有DescriptionAttribute，则检查字段名是否与描述相同
                    if (field.Name == description)
                        return field.Name;
                }
            }
            return null;
        }
        #endregion

        #region 获取系统时间
        /// <summary>
        /// 获取系统时间
        /// </summary>
        /// <returns></returns>
        public static string GetSystemTime()
        {
            return DateTime.Now.ToString("yyyy:MM:dd HH:mm:ss");
        }
        #endregion

        #region 获取动态密码
        /// <summary>
        /// 获取动态密码 此 T 只能是值类型
        /// </summary>
        /// <returns></returns>
        public static T GetDynmicPassWord<T>() where T : struct
        {
            dynamic t = default(T);
            int year = DateTime.Now.Year;
            int mm = DateTime.Now.Month;
            int dd = DateTime.Now.Day;
            int hh = DateTime.Now.Hour;

            if (t is int || t is double)
            {
                t = 0d;
                t = (dd) * 100;
            }
            return t;
        }
        #endregion

        #region 获取当前电脑所支持的所有字体
        /// <summary>
        /// 获得当前电脑所支持的所有字体
        /// </summary>
        /// <returns></returns>
        public static List<string> GetSystemAllFont()
        {
            InstalledFontCollection fonts = new InstalledFontCollection();
            List<string> list = new List<string>();
            foreach (var font in fonts.Families)
            {
                list.Add(font.Name);

            }
            return list;
        }
        #endregion

        #region 毫米转显示器分辨率
        /// <summary>
        /// 毫米转显示器分辨率的像素
        /// </summary>
        /// <param name="mm"></param>
        /// <returns></returns>
        public static double MMtoPix(double mm, double DPI)
        {

            return (mm / 25.4) * DPI;
        }
        /// <summary>
        /// 显示器分辨率的像素转换成毫米
        /// </summary>
        ///<param name="pix"></param>
        /// <returns></returns>
        public static double PixtoMM(int pix, double DPI)
        {

            return (pix / DPI) * 25.4;
        }
        public static double[] GetScreenDPI()
        {
            Graphics currentGraphics = Graphics.FromHwnd(IntPtr.Zero);
            double dpiXRatio = currentGraphics.DpiX / 96;
            double dpiYRatio = currentGraphics.DpiY / 96;
            var width = Screen.PrimaryScreen.Bounds.Width / dpiXRatio;
            var height = Screen.PrimaryScreen.Bounds.Height / dpiYRatio;
            return new double[] { width, height };
        }
        #endregion

        #region 将文件另存另外一个磁盘位置
        /// <summary>
        /// 文件另存为另外一个磁盘位置
        /// </summary>
        /// <param name="filename"></param>
        public static void SaveFileAs(string filename)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                string path = string.Empty;
                sfd.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(filename, sfd.FileName);
                }
            }
        }
        #endregion

        #region 获取程序版本及开发者信息
        public static string GetAssembelVersion()
        {
            string version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            return version;
        }
        public static string GetAssembelCompany()
        {
            string company = System.Reflection.Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCompanyAttribute>()?.Company;
            return company;
        }
        //获取程序集产品
        public static string GetAssembelProduct()
        {
            string company = System.Reflection.Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>()?.Product;
            return company;
        }
        //获取描述信息
        public static string GetAssembelDescrip()
        {
            string company = System.Reflection.Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description;
            return company;
        }
        #endregion

        #region 获取错误所发生的在哪一行
        /// <summary>
        /// 获取错误代码所在的行号与错误内容
        /// </summary>
        /// <param name="form"></param>
        /// <param name="er"></param>
        /// <returns></returns>
        public string GetErrorLine_ErrorData(object form, Exception er)
        {
            string s = er.StackTrace.Substring(er.StackTrace.IndexOfAny(new char[] { '行', 'l' }),
                er.StackTrace.Length - er.StackTrace.IndexOfAny(new char[] { '行', 'l' }));
            return "错误代码发生在" + form.ToString() + ":" + " " + s + " 位置" + " " + "错误内容: " + er.Message;
        }
        #endregion

        #region 多种计时方法
        //创建或打开一个可等待的计时器对象
        [DllImport("kernel32.dll")]
        private static extern int CreateWaitableTimer(int lpTimerAttributes, bool bManualReset, string lpTimerName);
        // 激活指定的等待计时器
        [DllImport("kernel32.dll")]
        static extern bool SetWaitableTimer(int hTimer, [In] ref long pDueTime, int lPeriod, int pfnCompletionRoutine, int pArgToCompletionRoutine, bool fResume);
        //等待直到一个或所有指定对象处于信号状态或超时间隔过去
        [DllImport("user32.dll")]
        private static extern int MsgWaitForMultipleObjects(int nCount, ref int pHandles, bool fWaitAll, int dwMilliseconds, int dwWakeMask);
        // 关闭打开的对象句柄。
        [DllImport("kernel32.dll")]
        private static extern int CloseHandle(int hObject);
        /// <summary>
        /// 高精度延时,窗口程序不卡死延时 调用API函数
        /// </summary>
        /// <param name="time">1000微秒 = 1毫秒 ； 1000毫秒 = 1秒</param>
        /// <param name="type">可空:毫秒  0：毫秒  1：微秒  2：秒  3：分  4：小时  5：天</param>
        public static void SuperSleep(int time, int type = 0)
        {
            if (time < 1)
            {
                return;
            }

            int hTimer = 0;
            long Interval = 0;
            int i = 0;

            int INFINITE = -1;
            int QS_ALLINPUT = 255;
            int WAIT_OBJECT_0 = 0;

            if (type == 1)
            {
                Interval = -10 * time;
                hTimer = CreateWaitableTimer(0, true, "WaitableTimer");
                SetWaitableTimer(hTimer, ref Interval, 0, 0, 0, false);

                while (MsgWaitForMultipleObjects(1, ref hTimer, false, INFINITE, QS_ALLINPUT) != WAIT_OBJECT_0)
                {
                    System.Windows.Forms.Application.DoEvents();
                }

                CloseHandle(hTimer);
                return;
            }
            if (type == 0)
            {
                type = 1;
            }
            if (type == 2)
            {
                type = 1000;
            }
            if (type == 3)
            {
                type = 1000 * 60;
            }
            if (type == 4)
            {
                type = 1000 * 60 * 60;
            }
            if (type == 5)
            {
                type = 1000 * 60 * 60 * 24;
            }

            Interval = -10 * time * 1000 * type;
            hTimer = CreateWaitableTimer(0, true, "WaitableTimer");
            SetWaitableTimer(hTimer, ref Interval, 0, 0, 0, false);
            while (MsgWaitForMultipleObjects(1, ref hTimer, false, INFINITE, QS_ALLINPUT) != WAIT_OBJECT_0)
            {
                System.Windows.Forms.Application.DoEvents();
            }
            CloseHandle(hTimer);
        }

        static PublicMethod()
        {
            if (QueryPerformanceFrequency(out freq) == false)
            {
                // 不支持高性能计数器 
                //throw new Win32Exception();
            }
        }

        /// <summary>
        /// 计算两个区间段的时间 精度为毫秒计时器
        /// </summary>
        /// <param name="sw">毫秒计时器 StopWatch</param>
        public static long CalculateIntervalTime(Stopwatch sw)
        {
            return sw.ElapsedMilliseconds;
        }
        /// <summary>
        /// 计算两个区间段的时间 精度为纳秒计时器
        /// </summary>
        /// <returns></returns>
        [DllImport("Kernel32.dll")]
        private static extern bool QueryPerformanceCounter(out long lpPerformanceCount);

        [DllImport("Kernel32.dll")]
        private static extern bool QueryPerformanceFrequency(out long lpFrequency);

        private static long startTime, stopTime;//计时开始与计时结束时间
        private static long freq;//系统计时器频率
        /// <summary>
        /// 高精度计时器启动(纳秒级别)
        /// </summary>
        public void StartTime()
        {

            QueryPerformanceCounter(out startTime);

        }
        /// <summary>
        /// 高精度计时器停止(纳秒级别)
        /// </summary>
        public void StopTime()
        {
            QueryPerformanceCounter(out stopTime);
        }
        /// <summary>
        /// 高精度统计的最终时间(纳秒级别) 
        /// 返回值是秒 type=0返回毫秒  type=1返回微秒  type=2返回纳秒
        /// </summary>
        /// <returns></returns>
        public double CalculteTime(int type = 0)
        {
            if (type == 0)
                return ((stopTime - startTime) / (double)freq) * 1000;
            else if (type == 1)
            {
                return ((stopTime - startTime) / (double)freq) * 1000000;
            }
            else if (type == 2)
            {
                return ((stopTime - startTime) / (double)freq) * 1000000000;
            }
            return 0;
        }

        //验证输入密码是否合法 密码一般为数字或字母的组合
        public bool PasswordIsLegal(string password)
        {
            bool @bool = true;
            foreach (char c in password)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    @bool = false;
                    break;
                }
            }
            return @bool;
        }
        #endregion

        #region 深克隆一个对象
        /// <summary>
        /// 深克隆一个对象
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        public T Clone<T>(T obj)
        {
            T ret = default(T);
            if (obj != null)
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (MemoryStream stream = new MemoryStream())
                {
                    formatter.Serialize(stream, obj);

                    stream.Position = 0;
                    return (T)formatter.Deserialize(stream);
                }
            }
            return ret;
        }
        #endregion

        #region 通过属性名来获取propertygrid网格里面指定某项的值
        /// <summary>
        /// 通过属性名来获取propertygrid网格里面指定某项的值
        /// </summary>
        /// <param name="propertyGrid"></param>
        /// <param name="proepertyname"></param>
        /// <returns></returns>
        public static object GetPropertyGridValue(PropertyGrid propertyGrid, string proepertyname)
        {
            object value = null;
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(propertyGrid.SelectedObject); // 获取选定对象的属性集合
            foreach (PropertyDescriptor prop in properties)
            {
                if (prop.DisplayName == proepertyname)
                {
                    value = prop.GetValue(propertyGrid.SelectedObject); // 获取指定属性的值


                }

            }
            return value;
        }
        #endregion

        #region 当控件的enabled设为false时不改变其背景颜色
        [System.Runtime.InteropServices.DllImport("user32.dll ")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int wndproc);
        [System.Runtime.InteropServices.DllImport("user32.dll ")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        const int GWL_STYLE = -16;
        const int WS_DISABLED = 0x8000000;

        public static void SetControlEnabled(Control c, bool enabled)
        {
            if (enabled)
            {
                SetWindowLong(c.Handle, GWL_STYLE, (~WS_DISABLED) & GetWindowLong(c.Handle, GWL_STYLE));
            }
            else
            {
                SetWindowLong(c.Handle, GWL_STYLE, WS_DISABLED + GetWindowLong(c.Handle, GWL_STYLE));
            }
        }
        #endregion

        #region  动态的创建全局变量 把全局全变存放到字典里面 其键存储的是变量名称 其值是存储的变量的值
        /// <summary>
        /// 动态的创建全局变量 把全局全变存放到字典里面 其键存储的是变量名称 其值是存储的变量的值
        /// </summary>
        /// <param name="variable_name">声明的全局变量名称</param>
        /// <param name="variable_value">声明的全局变量的值</param>
        /// <returns></returns>
        public static Dictionary<string, GolbalVariableObj> DynamicCreationVariable(List<GolbalVariableObj> list)
        {

            SerializableDictionary<string, GolbalVariableObj> dic = new SerializableDictionary<string, GolbalVariableObj>();

            foreach (var item in list)
            {
                GolbalVariableObj gol = new GolbalVariableObj();
                if (item.value is int)
                {
                    gol.value = (int)item.value;
                    gol.descriptor = item.descriptor;
                    gol.inputSource = item.inputSource;
                    gol.listoutputTarget = item.listoutputTarget;
                    dic.Add(item.name, gol);
                }

                else if (item.value is float)
                {
                    gol.value = (float)item.value;
                    gol.descriptor = item.descriptor;
                    gol.inputSource = item.inputSource;
                    gol.listoutputTarget = item.listoutputTarget;
                    dic.Add(item.name, gol);
                }
                else if (item.value is string)
                {
                    gol.value = item.value.ToString();
                    gol.descriptor = item.descriptor;
                    gol.inputSource = item.inputSource;
                    gol.listoutputTarget = item.listoutputTarget;
                    dic.Add(item.name, gol);
                }
            }

            return dic;
        }
        #endregion

        #region 把字节数组转换成图像
        /// <summary>
        /// 把字节数组转换成图像
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static Image ByteToImage(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            {
                Image image = Image.FromStream(ms);
                return image;
            }
        }
        #endregion

        #region 动态的创建枚举
        public static Enum CreateEnum(Dictionary<string, int> enumlist, string enumname = "DefalutEnum")
        {
            if (enumlist == null || enumlist.Count == 0)
            {
                return null;
            }
            AppDomain currentDomain = AppDomain.CurrentDomain;//获取当前应用程序域
            AssemblyName assemblyName = new AssemblyName("TempAssembly");
            AssemblyBuilder ab = currentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
            ModuleBuilder mb = ab.DefineDynamicModule(assemblyName.Name);
            if (string.IsNullOrEmpty(enumname))
            {
                enumname = "DefalutEnum";
            }
            EnumBuilder eb = mb.DefineEnum(enumname, TypeAttributes.Public, typeof(int));
            foreach (var item in enumlist)
            {
                eb.DefineLiteral(item.Key, item.Value);
            }
            Type type = eb.CreateType();
            Enum enum1 = Activator.CreateInstance(type) as Enum;
            return enum1;

        }
        #endregion

        #region 截取某个控件区域内的图片
        /// <summary>
        /// 截取某个控件区域内的图片
        /// </summary>
        /// <param name="father_control">父控件</param>
        /// <param name="sub_control">子控件</param>
        /// <param name="width">截取的宽度</param>
        /// <param name="height">截取的高度</param>
        /// <param name="imagepath">截取的图片保存的路径包含图片名称但不包含后缀名称</param>
        /// <param name="format">保存的图片的格式</param>
        public static void CutControlArea(Control father_control, Control sub_control, string imagepath, ImageFormat format)
        {
            Point point = father_control.PointToScreen(sub_control.Location);
            Bitmap bmp = new Bitmap(sub_control.Width, sub_control.Height, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(point, new Point(0, 0), bmp.Size, CopyPixelOperation.SourceCopy);
            }
            string expand = string.Empty;
            if (format == ImageFormat.Jpeg)
            {
                expand = ".jpeg";
            }
            else if (format == ImageFormat.Png)
            {
                expand = ".Png";
            }
            if (format == ImageFormat.Bmp)
            {
                expand = ".Bmp";
            }
            if (format == ImageFormat.Gif)
            {
                expand = ".Gif";
            }
            if (format == ImageFormat.Tiff)
            {
                expand = ".Tiff";
            }
            if (format == ImageFormat.Icon)
            {
                expand = ".Icon";
            }
            bmp.Save(imagepath + expand, format);
        }
        #endregion

        #region 累计软件运行时间
        private static TimeSpan totalRuntime = TimeSpan.Zero;
        private static DateTime startTime1;
        private static bool isTracking = false;
        public static void StartTracking()
        {
            if (!isTracking)
            {
                startTime1 = DateTime.Now;
                isTracking = true;
            }
        }

        public static TimeSpan GetTotalRunTime
        {

            get
            {
                if (isTracking)
                {
                    return totalRuntime += DateTime.Now - startTime1;
                }
                else return totalRuntime;

            }

        }

        public static void StopTracking()
        {
            if (isTracking)
            {
                totalRuntime += DateTime.Now - startTime1;
                isTracking = false;

            }
        }
        #endregion

        #region 通过路径来获取这个路径下面的所有文件名
        /// <summary>
        /// 通过路径来获取这个路径下面的所有文件名
        /// </summary>
        /// <param name="path">路径</param>
        /// <param name="select">是否需要弹框</param>
        /// <returns></returns>
        public static List<string>GetPathAllFiles(string path="",bool select=true)
        {
            if(select)
            {
                using (FolderBrowserDialog fold = new FolderBrowserDialog())
                {
                    if (fold.ShowDialog() == DialogResult.OK)
                    {
                        fold.RootFolder = Environment.SpecialFolder.Programs;
                        string path1 = fold.SelectedPath;
                        return Directory.GetFiles(path1).ToList();
                    }
                    else return new List<string>();
                }
            }
            else
            {
                if (Directory.Exists(path))
                {
                    return Directory.GetFiles(path).ToList();

                }
                else return new List<string>();
            }
        }
        #endregion

        #region 将某一文件保存到指定的目录路径
        /// <summary>
        /// 将某一文件保存到指定的路径
        /// </summary>
        /// <param name="pathfilename">文件名 可能包含路径</param>
        public static bool SaveFileToPath(string pathfilename)
        {
            using (FolderBrowserDialog fold= new FolderBrowserDialog())
            {
                if(fold.ShowDialog()==DialogResult.OK)
                {
                    string targdirec = fold.SelectedPath;
                    // 3. 构建目标路径（保留原文件名）
                    string destFilePath = Path.Combine(targdirec, Path.GetFileName(pathfilename));
                    File.Copy(pathfilename,destFilePath, true);
                    
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 将多个文件一起保存到指定的目录中
        public static bool SaveMultiFileToPath(List<string> pathfilename)
        {
            using (FolderBrowserDialog fold = new FolderBrowserDialog())
            {
                if (fold.ShowDialog() == DialogResult.OK)
                {
                    string targdirec = fold.SelectedPath;
                    pathfilename.ForEach(item =>
                    {
                        // 3. 构建目标路径（保留原文件名）
                        string destFilePath = Path.Combine(targdirec, Path.GetFileName(item));
                        File.Copy(item, destFilePath, true);
                    });
            
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region 通过控件的Tag内容找到具体控件
        public static T GetControlByTag<T>(Control parant,string name) where T : Control
        {
            T b = null;
            Control[]controls= parant.Controls.Find(parant.Name, true);
            if(controls.Length == 0)return b;

            for(int i=0;i<controls.Length;i++)
            {
                foreach (Control t in controls[i].Controls)
                {
                    foreach (Control item in t.Controls)
                    {
                        foreach (Control item1 in item.Controls)
                        {
                            foreach (Control item2 in item1.Controls)
                            {
                                foreach (Control item3 in item2.Controls)
                                {
                                    if (item3.Tag.Equals(name))
                                    {
                                        b = (T)item3;
                                        return b;
                                    }
                                }
         
                            }

                        }

                    }      
                
                }
            }
            return b;
        }
        #endregion

        #region 在指定的窗体中搜索指定类型的控件 如Label控件 Button控件 
        public static void FindControlsOfType<T>(Control parent, List<T> resultList) where T : Control
        {
            foreach (Control child in parent.Controls)
            {
                // 如果找到目标控件则添加到结果
                if (child is T target)
                    resultList.Add(target);

                // 递归搜索子容器
                if (child.HasChildren)
                    FindControlsOfType(child, resultList);
            }
        }
        #endregion


    }

}

    #region 某些不能xml序列化的字典 进行处理 变得可以序列化
    [Serializable]
    public class GolbalVariableObj//存储变量的值与描述信息
    {
        public string name;//变量名称
        public object value;//值
        public string descriptor;//描述信息
        public object inputSource;//输入来源
        public List<object> listoutputTarget;//目标输出
    }
    /// <summary>
    /// 自定义一个可以被XML序列化的字典
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, IXmlSerializable
    {
        public SerializableDictionary() { }
        public void WriteXml(XmlWriter write)       // Serializer
        {
            XmlSerializer KeySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer ValueSerializer = new XmlSerializer(typeof(TValue));

            foreach (KeyValuePair<TKey, TValue> kv in this)
            {
                write.WriteStartElement("SerializableDictionary");
                write.WriteStartElement("key");
                KeySerializer.Serialize(write, kv.Key);
                write.WriteEndElement();
                write.WriteStartElement("value");
                ValueSerializer.Serialize(write, kv.Value);
                write.WriteEndElement();
                write.WriteEndElement();
            }
        }
        public void ReadXml(XmlReader reader)       // Deserializer
        {
            reader.Read();
            XmlSerializer KeySerializer = new XmlSerializer(typeof(TKey));
            XmlSerializer ValueSerializer = new XmlSerializer(typeof(TValue));

            while (reader.NodeType != XmlNodeType.EndElement)
            {
                reader.ReadStartElement("SerializableDictionary");
                reader.ReadStartElement("key");
                TKey tk = (TKey)KeySerializer.Deserialize(reader);
                reader.ReadEndElement();
                reader.ReadStartElement("value");
                TValue vl = (TValue)ValueSerializer.Deserialize(reader);
                reader.ReadEndElement();
                reader.ReadEndElement();
                this.Add(tk, vl);
                reader.MoveToContent();
            }
            reader.ReadEndElement();

        }
        public XmlSchema GetSchema()
        {
            return null;
        }
        #endregion

  
    }



