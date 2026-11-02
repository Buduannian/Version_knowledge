using HslCommunication;
using HslCommunication.Profinet.Melsec;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;//文件的命名空间
using System.IO.Ports; //串口通信的命名空间
using System.Linq;
using System.Text;
using System.Threading;//引用三菱PLC通信命名空间
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
namespace WindowsFormsApp3
{


    public partial class Form1 : Form
    {
        SerialPort ligh_Posrt = new SerialPort();//控制光源的串
        //存储串口通信的参数的地址
        string file_path = AppDomain.CurrentDomain.BaseDirectory + "config.ini";
        //实例化一个ini存储方法的对象
        IniConfig config = new IniConfig();
        //声明三菱PLC通信类的对象
        MelsecFxSerial serial = new MelsecFxSerial();
        //声明一个定时器
        System.Windows.Forms. Timer time = new System.Windows.Forms.Timer();
        public Form1()
        {
            InitializeComponent();
            //允许跨线程调用
            Control.CheckForIllegalCrossThreadCalls = false;//不检查跨线程之间的调用
            time.Interval = 100;//声明定时器轮询周期 为100ms
            time.Tick += Time_Tick;//用+=注册事件
        }
        int c = 0;
        bool resever = false;
        //轮询周期事件
        private void Time_Tick(object sender, EventArgs e)
        {
            if (serial.IsOpen())
            {
                lbl_client_statu.BackColor = lbl_client_statu.BackColor == Color.FromArgb(0, 196, 0) ? Color.Red : Color.FromArgb(0, 196, 0);
            }
            else
            {
                lbl_client_statu.BackColor = Color.FromArgb(0, 196, 0);
            }
            //if (loop) //启用循环点亮
            //{
            //    if (checkBox1.Checked)
            //    {
            //        逻辑1();
            //    }
            //    else if (checkBox2.Checked)
            //    {
            //        逻辑2();
            //    }
            //}
            逻辑3();
        }
        double value = 0;
        
        void 逻辑3()
        {
            //1号灯亮，1号马达右移，2秒后停止，灯不灭
            //紧接着2号灯亮，2号马达左移，2秒后，所有的灯和马达停止
            Jog_Stop(bt_1_right, null);
            Jog_Stop(bt_2_left, null);
            //调整定时器周期 2秒
            time.Interval = 2000;
            value += Math.Pow(2, c);
 
            if ((int)value==1)
            {
                
                serial.Write("D0", (int)value);
                ChangeSaveColor((c + 1).ToString());
                //调用1号马达 右移
                Jog_Move(bt_1_right, null);
                c++;
            }
            else if((int)value == 3)
            {    //调用二号马达 左移
                
                serial.Write("D0", (int)value);
                ChangeSaveColor((c + 1).ToString());
                Jog_Move(bt_2_left, null);
                c++;
            }
            else
            {
                c++;
                value = 0;
                serial.Write("D0", (int)value);
                ResetColor();
            }
            

        }
        bool fishing1 = false;
        
        int count = 1;//记录流程步号
        void 逻辑2()
        {
            //1.先亮2，4，6，8，10，12 全部亮完以后 延时1秒 再熄灭 2 4 8 16
            //2.再亮1，3，5，7，9，11  全部亮完以后 延时1秒 再熄灭 
            //3.再亮1，2，3，4，5，6，7，8，9，10，11，12 全部亮完以后 延时1秒 再熄灭
            //4.把所有变量初始化
            switch (count)
            {
                case 1:
                    if (c % 2 != 0)
                    {
                        //1 3 5 7 9 11
                        time.Interval = 500;
                        if (c == 0) c++;
                        value += Math.Pow(2, c);
                        serial.Write("D0", (int)value);
                        ChangeSaveColor((c + 1).ToString());
                    }

                    c++;
                    if (c > 12)
                    {
                        time.Interval = 1000;
                        serial.Write("D0", 0);
                        ResetColor();
                        count = 2; c = 0; value = 0;
                    }
                    break;
                case 2:
                    if (c % 2 == 0)
                    {
                        if (c == 1) { c++; break; }
                        time.Interval = 500;
                        value += Math.Pow(2, c);
                        serial.Write("D0", (int)value);
                        ChangeSaveColor((c + 1).ToString());
                    }
                    c++;
                    if (c > 12)
                    {
                        time.Interval = 1000;
                        serial.Write("D0", 0);
                        ResetColor(); count = 3; c = 0; value = 0;
                    }
                    break;
                case 3:

                    time.Interval = 500;
                    value += Math.Pow(2, c);
                    serial.Write("D0", (int)value);
                    ChangeSaveColor((c + 1).ToString());

                    c++;
                    if (c > 12)
                    {
                        time.Interval = 1000;
                        serial.Write("D0", 0);
                        count = 4; c = 0; value = 0;
                    }
                    break;
                case 4:

                    c++;
                    ResetColor();
                    if (c == 2)
                    {
                        c = 0;
                        count = 1;

                        time.Interval = 100;
                    }

                    break;
            }

        }
        
        private void ChangeSaveColor(string text)
        {
            foreach (Control c in panel1.Controls)
            {
                if (c is Label)
                {
                    if (c.Name.Split('_')[1].Equals(text))
                    {
                        c.BackColor = Color.Red;
                    }

                }
            }
        }

        void 逻辑1()
        {
            if (serial.IsOpen())
            {
                double c1 = Math.Pow(2, c);
                if (!resever)
                {
                    c++;
                }
                else
                {
                    c--;
                }
                if (c1 > 2048d)
                {
                    c1 = Math.Pow(2, c);
                    resever = true;
                }
                if (c <= 0)
                {
                    resever = false;
                }
                serial.Write("D0", (int)c1);
                ChangeColor(c.ToString());
            }
        }
       
        // 1 个引用
        private void ChangeColor(string text)
        {
            foreach (Control c in panel1.Controls)
            {
                if (c is Label)
                {
                    if (c.Name.Split('_')[1].Equals(text))
                    {
                        c.BackColor = Color.Red;
                    }
                    else
                    {
                        c.BackColor = Color.FromArgb(0, 192, 0);
                    }
                }
            }
        }




        //窗体加载事件
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] posts = SerialPort.GetPortNames();
            //波特率
            cmb_baud.Items.AddRange(new object[] { 9600,19200, 12800, 31400, 51200 });
            cmb_baud.SelectedIndex = 0;
            //数据位
            cmb_data_bit.Items.AddRange(new object[] { 7, 8 });
            cmb_data_bit.SelectedIndex = 0;
            //校验位
            cmb_parity.Items.AddRange(new object[] { Parity.None, Parity.Odd, Parity.Even });
            cmb_parity.SelectedIndex = 0;
            //停止位
            cmb_stop_bit.Items.AddRange(new object[] { StopBits.One, StopBits.Two });
            cmb_stop_bit.SelectedIndex = 0;
            if (posts.Length > 0)
            {
                if (File.Exists(file_path))
                {
                    cmb_port_name.Text = config.ReadIniConfig("串口参数", "串口名", file_path);
                    cmb_baud.Text = config.ReadIniConfig("串口参数", "波特率", file_path);
                    cmb_data_bit.Text = config.ReadIniConfig("串口参数", "数据位", file_path);
                    cmb_parity.Text = config.ReadIniConfig("串口参数", "校验位", file_path);
                    cmb_stop_bit.Text = config.ReadIniConfig("串口参数", "停止位", file_path);
                }
                else
                {
                    cmb_port_name.Items.AddRange(SerialPort.GetPortNames());
                    cmb_port_name.SelectedIndex = 0;
                }
                //初始化三菱串口通信对象参数
                serial.SerialPortInni(cmb_port_name.Text, int.Parse(cmb_baud.Text),
                                      int.Parse(cmb_data_bit.Text),
                                      (StopBits)Enum.Parse(typeof(StopBits), cmb_stop_bit.Text),
                                      (Parity)Enum.Parse(typeof(Parity), cmb_parity.Text));
                //实例化本地串口
                ligh_Posrt = new SerialPort(cmb_port_name.Text, int.Parse(cmb_baud.Text), 
                                             (Parity)Enum.Parse(typeof(Parity), cmb_parity.Text), 
                                             int.Parse(cmb_data_bit.Text), 
                                             (StopBits)Enum.Parse(typeof(StopBits), cmb_stop_bit.Text));
            }
            else
            {
                //本机没有可用的串口
                MessageBox.Show(this,"本机没有串口","提示");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        //保存参数 ——Click单击事件
        private void bt_save_para_Click(object sender, EventArgs e)
        {
            bool b1 = config.WriteIniConfig("串口参数", "串口名", cmb_port_name.Text, file_path);
            bool b2 = config.WriteIniConfig("串口参数", "波特率", cmb_baud.Text, file_path);
            bool b3 = config.WriteIniConfig("串口参数", "数据位", cmb_data_bit.Text, file_path);
            bool b4 = config.WriteIniConfig("串口参数", "校验位", cmb_parity.Text, file_path);
            bool b5 = config.WriteIniConfig("串口参数", "停止位", cmb_stop_bit.Text, file_path);

            if (b1 && b2 && b3 && b4 && b5)
            {
                MessageBox.Show(this, "串口参数保存成功", "提示");
            }
            else
            {
                MessageBox.Show(this, "串口参数保存失败", "提示");
            }
        }
        //打开串口
        bool isopen = false;//声明一个连接状态的变量
        private void bt_open_Click(object sender, EventArgs e)
        {
            if (!serial.IsOpen())
            {
                //打开串口
                serial.Open();
                if (serial.IsOpen())
                {
                    time.Start();
                }
                  
            }
        }
        //关闭窗口
        private void bt_close_Click(object sender, EventArgs e)
        {
            if (serial.IsOpen())
            {
                //关闭串口
                serial.Close();
                do
                {
                    serial.Close();
                } while (serial.IsOpen());
                Thread.Sleep(400);
                time.Stop();


            }
        }
        //12个按钮控制12个指示灯【手动模式】
        private void ChuFa(object sender, EventArgs e)
        {
            if (serial.IsOpen())
            {
                short result = serial.ReadInt16("D0").Content;
                string text = (sender as System.Windows.Forms.Button).Name;
                int dig = int.Parse(text.Split('_')[1]);
                short value = (short)Math.Pow(2, dig - 1);
                short value1 = (short)(result & value);
                if ((value1 & value) > 0)
                {
                    value1 = (short)(result - value);
                    FindLbl_Control(dig.ToString()).BackColor = Color.FromArgb(0, 192, 0);
                }
                else
                {
                    value1 = (short)(result | value);
                    FindLbl_Control(dig.ToString()).BackColor = Color.Red;
                }
                serial.Write("D0", value1);
            }
        }
        Label FindLbl_Control(string text)
        {
            foreach (Control c in panel1.Controls)
            {
                if (c is Label)
                {
                    if (c.Name.Split('_')[1].Equals(text))
                    {
                        return (Label)c;
                    }
                }
            }
            return null;
        }

        private void bt_reset_Click(object sender, EventArgs e)
        {
            //复位按钮  --》D0=0
            if (serial.IsOpen())//串口是否连接上
            {
                OperateResult result = serial.Write("D0", 0);

                if (result.IsSuccess)//判断是否写入成功
                {
                    //再复位Label1的背景色 变成 (0, 192, 0)
                    ResetColor();

                    MessageBox.Show(this, "复位成功", "提示");
                }
            }
        }

        /// <summary>
        /// 复位Label控件颜色
        /// </summary>
        private void ResetColor()
        {
            foreach (Control c in panel1.Controls)
            {
                if (c is Label)
                {
                    (c as Label).BackColor = Color.FromArgb(0, 192, 0);
                }
            }
        }
        //鼠标按下事件手动,控制马达的移动
        private void Jog_Move(object sender, MouseEventArgs e)
        {
            if (serial.IsOpen())
            {
                
                if ((sender as System.Windows.Forms.Button).Name == "bt_1_left")
                {
                    serial.Write("S1", true);
                }
                if ((sender as System.Windows.Forms.Button).Name == "bt_1_right")
                {
                    serial.Write("S0", true);
                }
                if ((sender as System.Windows.Forms.Button).Name == "bt_2_right")
                {
                    serial.Write("S2", true);
                }
                if ((sender as System.Windows.Forms.Button).Name == "bt_2_left")
                {
                    serial.Write("S3", true);
                }
            }
        }
        //鼠标弹起事件
        private void Jog_Stop(object sender, MouseEventArgs e)
        {
            if (serial.IsOpen())
            {
                if ((sender as System.Windows.Forms.Button).Name == "bt_1_left" || (sender as System.Windows.Forms.Button).Name == "bt_1_right")
                {
                    serial.Write("S0", false);
                    serial.Write("S1", false);
                }
                if ((sender as System.Windows.Forms.Button).Name == "bt_2_left" || (sender as System.Windows.Forms.Button).Name == "bt_2_right")
                {
                    serial.Write("S2", false);
                    serial.Write("S3", false);
                }
            }
        }
        bool loop = false;
        private void bt_loop_Click(object sender, EventArgs e)
        {
            loop = (loop == false) ? true : false;
            if(loop!=false)
            {
                bt_reset_Click(null, null);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lbl_1_Click(object sender, EventArgs e)
        {

        }

        private void bt_open_light_Click(object sender, EventArgs e)
        {
            if (!ligh_Posrt.IsOpen)
            {
                ligh_Posrt.Open();
            }
           
        }

        private void bt_close_light_Click(object sender, EventArgs e)
        {
            if (!ligh_Posrt.IsOpen)
            {
                ligh_Posrt.Open();
            }
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            if (ligh_Posrt.IsOpen)
            {
                label8.Text = trackBar3.Value.ToString();
                string start = "SA";
                string end = "#";
                string light = trackBar3.Value.ToString().PadLeft(4, '0');
                ligh_Posrt.Write(start + light + end);
            }
            
        }





    }

}
