using Modbus.Device;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HslCommunication;

namespace Serial_Port
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //HslCommunication.ModBus.ModbusTcpNet tcpNet = new HslCommunication.ModBus.ModbusTcpNet();

            //tcpNet.IpAddress = "127.0.0.1";
            //tcpNet.Port = 502;
            //tcpNet.ConnectServer();

            //NModbus4_RTU_Test();

            NModbus4_ASCII_Test();
        }

        private static void NModbus4_ASCII_Test()
        {
            //创建串口通信对象
            SerialPort serialport = new SerialPort(
                "COM1",
                9600,
                Parity.None,
                8,
                StopBits.One
                );

            //打开串口通信
            serialport.Open();

            //创建ModbusRTU通信协议对象
            IModbusSerialMaster master = ModbusSerialMaster.CreateAscii(serialport);


            master.Transport.ReadTimeout = 2000;    //读取超时的时间
            master.Transport.Retries = 0;           //重试的次数

            //读取从站1的保持型寄存器0~9
            ushort[] register = master.ReadHoldingRegisters(
                slaveAddress: 1,    //从站地址（1-247）
                startAddress: 0,     //寄存器的起始地址
                numberOfPoints: 10   //读取寄存器数量
                );

            //ushort[] result = await master.ReadHoldingRegistersAsync(1, 0, 10);


            //读取保持型寄存器数据
            Console.WriteLine($"寄存器值：{string.Join(",", register)}");

            //读取从站1的输入寄存器0-4
            ushort[] inputRegisters = master.ReadInputRegisters(1, 0, 5);//从站编号，起始地址，截至地址
            //inputRegisters = await master.ReadInputRegistersAsync(1, 0, 5); //异步方法
            Console.WriteLine($"输入寄存器值：{string.Join(",", inputRegisters)}");

            //读取从站1的线圈状态0-7
            bool[] coils = master.ReadCoils(1, 0, 8);
            //coils = await master.ReadCoilsAsync(1, 0, 5);//异步方法
            Console.WriteLine($"线圈状态：{string.Join(",", coils)}");

            //读取从站1的输入线圈0-7
            bool[] inputs = master.ReadInputs(1, 0, 8);
            //inputs = await master.ReadInputsAsync(1, 0, 8);//异步方法
            Console.WriteLine($"输入线圈：{string.Join(",", inputs)}");



            //向从站1的寄存器1中写入2076559755  写单个
            master.WriteSingleRegister(1, 5, 123);

            //向从站地址1中寄存器0号地址，1号地址，2号地址一次写入三个数据
            ushort[] values = { 100, 200, 300 };
            master.WriteMultipleRegisters(1, 0, values);

            //将浮点数存入寄存器 ,一个地址2byte
            float v7 = 4.5f;//byte[4]
            ushort[] datas = new ushort[2];//将浮点数叉开放入数组
            //获取浮点数字对应的字节信息  BitConverter默认小端
            byte[] v7_bytes = BitConverter.GetBytes(v7);
            //按照modbus协议基本要求，字节序调成成大端
            Array.Reverse(v7_bytes);
            //怎么将数据放入datas数组中去？？？
            ushort s1 = BitConverter.ToUInt16(new byte[] { v7_bytes[1], v7_bytes[0] }, 0);
            ushort s2 = BitConverter.ToUInt16(new byte[] { v7_bytes[3], v7_bytes[2] }, 0);

            datas[0] = s1;
            datas[1] = s2;

            //将浮点数写进寄存器
            master.WriteMultipleRegisters(1, 8, datas);

            //将浮点数从寄存器中读取出来
            ushort[] fs = master.ReadHoldingRegisters(1, 8, 2);
            byte[] us_bytes1 = BitConverter.GetBytes(fs[0]);
            byte[] us_bytes2 = BitConverter.GetBytes(fs[1]);

            byte[] f_bytes = new byte[4]
            {
                us_bytes1[1],
                us_bytes1[0],
                us_bytes2[1],
                us_bytes2[0]

            };

            Array.Reverse(f_bytes);
            float f2 = BitConverter.ToSingle(f_bytes, 0);

        }
        private static void NModbus4_RTU_Test()
        {
            //创建串口通信对象
            SerialPort serialport = new SerialPort(
                "COM1",
                9600,
                Parity.None,
                8,
                StopBits.One
                );

            //打开串口通信
            serialport.Open();

            //创建ModbusRTU通信协议对象
            IModbusSerialMaster master = ModbusSerialMaster.CreateRtu(serialport);


            master.Transport.ReadTimeout = 2000;    //读取超时的时间
            master.Transport.Retries = 0;           //重试的次数

            //读取从站1的保持型寄存器0~9
            ushort[] register = master.ReadHoldingRegisters(
                slaveAddress: 1,    //从站地址（1-247）
                startAddress: 0,     //寄存器的起始地址
                numberOfPoints: 10   //读取寄存器数量
                );

            Task< ushort[]> result = master.ReadHoldingRegistersAsync(1, 0, 10);


            //读取保持型寄存器数据
            Console.WriteLine($"寄存器值：{string.Join(",", register)}");

            //读取从站1的输入寄存器0-4
            ushort[] inputRegisters = master.ReadInputRegisters(1, 0, 5);//从站编号，起始地址，截至地址
            //inputRegisters = await master.ReadInputRegistersAsync(1, 0, 5); //异步方法
            Console.WriteLine($"输入寄存器值：{string.Join(",", inputRegisters)}");

            //读取从站1的线圈状态0-7
            bool[] coils = master.ReadCoils(1, 0, 8);
            //coils = await master.ReadCoilsAsync(1, 0, 5);//异步方法
            Console.WriteLine($"线圈状态：{string.Join(",", coils)}");

            //读取从站1的输入线圈0-7
            bool[] inputs = master.ReadInputs(1, 0, 8);
            //inputs = await master.ReadInputsAsync(1, 0, 8);//异步方法
            Console.WriteLine($"输入线圈：{string.Join(",", inputs)}");



            //向从站1的寄存器1中写入2076559755  写单个
            master.WriteSingleRegister(1, 5, 123);

            //向从站地址1中寄存器0号地址，1号地址，2号地址一次写入三个数据
            ushort[] values = { 100, 200, 300 };
            master.WriteMultipleRegisters(1, 0, values);

            //将浮点数存入寄存器 ,一个地址2byte
            float v7 = 4.5f;//byte[4]
            ushort[] datas = new ushort[2];//将浮点数叉开放入数组
            //获取浮点数字对应的字节信息  BitConverter默认小端
            byte[] v7_bytes = BitConverter.GetBytes(v7);
            //按照modbus协议基本要求，字节序调成成大端
            Array.Reverse(v7_bytes);
            //怎么将数据放入datas数组中去？？？
            ushort  s1 = BitConverter.ToUInt16(new byte[] { v7_bytes[1],v7_bytes[0]},0) ;
            ushort s2 = BitConverter.ToUInt16(new byte[] { v7_bytes[3], v7_bytes[2] }, 0);

            datas[0] = s1;
            datas[1] = s2;

            //将浮点数写进寄存器
            master.WriteMultipleRegisters(1, 8, datas);

            //将浮点数从寄存器中读取出来
            ushort[] fs = master.ReadHoldingRegisters(1, 8, 2);
            byte[] us_bytes1 = BitConverter.GetBytes(fs[0]);
            byte[] us_bytes2 = BitConverter.GetBytes(fs[1]);

            byte[] f_bytes = new byte[4]
            {
                us_bytes1[1],
                us_bytes1[0],
                us_bytes2[1],
                us_bytes2[0]

            };

            Array.Reverse(f_bytes);
            float f2  = BitConverter.ToSingle(f_bytes, 0);

        }

        static void datasend(SerialPort serialport)
        {
            //serialport.Write("abcd123456");
            //serialport.Write("abcd中文");
            string str = "abcd中文";
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            serialport.Write(bytes, 0, bytes.Length);

            //读取接收缓存区  不卡线程
            string rec_str = serialport.ReadExisting();
        }

        public void fun()
        {
            //创建串口通信对象
            SerialPort serialport = new SerialPort();
            string[] str = SerialPort.GetPortNames();
            serialport.PortName = "COM1";
            //波特率
            serialport.BaudRate = 9600;
            //数据位
            serialport.DataBits = 8;
            //校验位
            serialport.Parity = Parity.None;
            //停止位
            serialport.StopBits = StopBits.One;

            //设置读取时间
            serialport.ReadTimeout = 1000;
            //设置发送时间
            serialport.WriteTimeout = 1000;

            //设置接收缓存区的大小
            serialport.ReadBufferSize = 4800;
            //设置发送缓存区大小
            serialport.WriteBufferSize = 2048;

            //打开串口（对象独占串口）
            serialport.Open();

            //数据的发送与接收
            datasend(serialport);

            //关闭当前使用的串口
            serialport.Close();



            //当前串口的使用状态
            bool state = serialport.IsOpen;
        }
    }


}

