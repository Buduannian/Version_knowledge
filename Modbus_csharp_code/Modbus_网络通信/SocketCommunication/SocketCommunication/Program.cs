using Modbus.Device;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace SocketCommunication
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ModbusTCP_Test();
            //TcpServerTest();
            //TcpClientTest();
            //SockertServerTest();
            //SocketUdpTest();
            Console.ReadLine(); 
        }
        //ModbusTcp测试
        static void ModbusTCP_Test()
        {
            TcpClient tcpClient = new TcpClient();
            tcpClient.Connect("127.0.0.1", 502);
            //创建ModbusRTU通信协议对象
            IModbusMaster master = ModbusIpMaster.CreateIp(tcpClient);

            master.Transport.ReadTimeout = 2000; //读取超时时间
            master.Transport.Retries = 3;       //重试次数

            //读取从站1的保持型寄存器0~9
            ushort[] register = master.ReadHoldingRegisters(
                slaveAddress: 1,    //从站地址（1-247）
                startAddress: 0,     //寄存器的起始地址
                numberOfPoints: 10   //读取寄存器数量
                );

            //读取保持型寄存器数据
            Console.WriteLine($"寄存器值：{string.Join(",", register)}");

            //读取从站1的输入寄存器0-4
            ushort[] inputRegisters = master.ReadInputRegisters(1, 0, 8);//从站编号，起始地址，截至地址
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

        //TCPServer测试
        static void TcpServerTest()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 8888);
            server.Start();
            Console.WriteLine("服务器已启动，等待连接...");

            while(true)
            {
                //1.接收客户端
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine($"客户端已连接：{((IPEndPoint)client.Client.RemoteEndPoint).Address}");
                //2.获取网络流
                NetworkStream stream = client.GetStream();
                Task.Factory.StartNew(() => { 
                    while(true)
                    {

                        //3.接收数据
                        byte[] buffer = new byte[1024];
                        int byteread = stream.Read(buffer, 0, buffer.Length);
                        string message = Encoding.UTF8.GetString(buffer, 0, byteread);
                        Console.WriteLine($"收到消息：{message}");

                        //4.发送响应
                        string response = "hello Cilent";
                        byte[] sendData = Encoding.UTF8.GetBytes(response);
                        stream.Write(sendData, 0, sendData.Length);

                        
                    }
                
                });
            }
        }

        //TCPclient测试
        static void TcpClientTest()
        {
            //1.创建Tcpclient并且连接服务器
            TcpClient client = new TcpClient();

            //连接服务器
            client.Connect("127.0.0.1", 12345);
            Console.WriteLine("已连接服务器");

            //2.获取网络流
            NetworkStream stream = client.GetStream();

            //3.发送数据
            string message = "hello Server";
            byte[] sendData = Encoding.UTF8.GetBytes(message);
            stream.Write(sendData, 0, sendData.Length);
            Console.WriteLine($"发送：{message}");

            //4.接收响应数据
            byte[] buffer= new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer,0,bytesRead);
            Console.WriteLine($"收到响应：{response}");

        }

        //UDP通信
        static void SocketUdpTest()
        {
            //UDP服务器端
            Socket udp = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Dgram,//豹纹
                ProtocolType.Udp
                );

            //绑定ip端口
            udp.Bind(new IPEndPoint(IPAddress.Any, 9999));  //接收信息端口

            //1.指定地址发送数据
            EndPoint endPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8888);
            udp.SendTo(Encoding.UTF8.GetBytes("Hello UDP"), endPoint);

            //接收数据来源信息
            byte[] buffer = new  byte[1024];
            endPoint = new IPEndPoint(IPAddress.Any, 0);
            //参数接收数据来源
            int bytesRead=udp.ReceiveFrom(buffer,ref endPoint);
            //将数据转成UTF8
            string message = Encoding.UTF8.GetString(buffer,0,bytesRead );
            Console.WriteLine(message);

            //2.广播模式
            //启动广播开关
            udp.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, true);
            endPoint = new IPEndPoint(IPAddress.Parse("255.255.255.255"), 8888);
            udp.SendTo(Encoding.UTF8.GetBytes("Hello UDP!-Broadcast"), endPoint);
        }
        
        //TCP服务端
        static void SockertServerTest()
        {
            //1.创建socket对象
            Socket server = new Socket(
                AddressFamily.InterNetwork,//可选，IPV4
                SocketType.Stream,//基于数据流
                ProtocolType.Tcp //tcp模式
                );

            //2.绑定到本地IP和端口
            IPEndPoint LocalEndPoint = new IPEndPoint(IPAddress.Any, 8888);
            server.Bind(LocalEndPoint);

            //3.开始监听
            server.Listen(10);
            Console.WriteLine("服务器启动，等待连接....");

            //4.循环接收客户端连接
            while(true)
            {
                Socket client = server.Accept();
                Console.WriteLine($"客户端已连接:{client.RemoteEndPoint}");

                //5.为了接收数据不阻塞监听等待连接,利用多线程来接收数据
                byte[] buffer = new byte[1024];//缓存区
                Task.Factory.StartNew(() =>
                {
                    while(true)
                    {
                        int bytesRead = client.Receive(buffer);  //从当前连接的客户端接收消息
                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"接收到的信息:{message}");

                        //6.从当前客户端发送消息给他  发送响应
                        string response = " hello Buduan";
                        client.Send(Encoding.UTF8.GetBytes(response));
                    }

                });
            }
            //7.关闭连接
            //clientSocker.Close();
            //serverSocker.Close()

        }

        //TCP客户端
        static void SocketClientTest()
        {
            //1.创建Socket对象
            Socket clientSocket = new Socket(
                AddressFamily.InterNetwork,
                SocketType.Stream,
                ProtocolType.Tcp
                );

            //2.连接到服务器
            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234);
            //tcp连接的三次握手
            clientSocket.Connect(serverEndPoint);
            Console.WriteLine("已连接到的服务器");

            //3.发送数据
            string message = "hello server";
            byte[] mes_byte = Encoding.UTF8.GetBytes(message);
            clientSocket.Send(mes_byte);

            //4.接收响应
            byte[] buffer = new byte[1024];
            int bytesRead = clientSocket.Receive(buffer);
            string response = Encoding.UTF8.GetString(buffer,0, bytesRead);
            Console.WriteLine($"服务器响应：{response}");



        }
    }
}
