using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using csDmc2410;
using System.Xml.Linq;

namespace MoveControlSoft
{
    public partial class Main_Frm : UIForm
    {
        /* 值类型 sbyte byte ushort short uint int long ulong float double decimal货币类型
         * 
         * 引用类型 类类型  接口 委托 字符串 
         * 内存 : 栈   堆   
         */
        //控制类的对象实例
        Move move = null;
        //配方名称 包含路径      表示在程序目录下面
        string pfFile = AppDomain.CurrentDomain.BaseDirectory + "paramter.pf";
        PF pf = null;//声明一个配方实例
       
        //产生快捷菜单
        ContextMenuStrip menuStrip = new ContextMenuStrip();
        public Main_Frm()//构造方法
        {
            InitializeComponent();
            //不检查跨线程调用 UI线程与多线程之间 但是这种是不安全的 正式项目不建议采用
            Control.CheckForIllegalCrossThreadCalls = false;
        }
        private static Main_Frm instance = null;
        public static Main_Frm Instance
        {
            get
            {
                if (instance == null || instance.IsDisposed)
                {
                    return instance = new Main_Frm();
                }
                else
                {
                    return instance;
                }
            }     
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            menuStrip.Items.Add("保存");
            //注册快捷菜单事件
            menuStrip.ItemClicked += MenuStrip_ItemClicked;
            pgd.ContextMenuStrip=menuStrip;
            LoadParamter();
            dgv.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            if(pf!=null)
            {
                move = new Move(pf);
            }
            else
            {
                pf=new PF();
                pf.Parameter = pgd.SelectedObject as Parameter;
                if(pf.Parameter!=null)
                {
                    move = new Move(pf);
                    if(move.Connect())
                    {
                        var v=  new Monitor(this, move);
                        //把此方法放到线程池
                        //定义了一个委托 wait 
                        WaitCallback wait =new WaitCallback( v.RunMonitor);
                        //启动线程池
                        ThreadPool.QueueUserWorkItem(wait);                       
                    }
                    else
                    {
                        IsEnabled(false);
                    }
                }
                else
                {
                    //把控件变成使能=false Enabled=false
                    IsEnabled(false);
                }                  
            }
        }
        //监控IO点 包括正负限位 原点 报警点
        private void MonitorIO(object obj)
        {
            if (!move.isConnect) return;
            while(move.isConnect)
            {
                x_pel.State=  move.IsAtPel("X0")?UILightState.On:UILightState.Off;
                x_nel.State = move.IsAtNel("X0") ? UILightState.On : UILightState.Off;
                x_org.State = move.IsAtHome("X0") ? UILightState.On : UILightState.Off;
                y_pel.State = move.IsAtPel("Y1") ? UILightState.On : UILightState.Off;
                y_nel.State = move.IsAtNel("Y1") ? UILightState.On : UILightState.Off;
                y_org.State = move.IsAtHome("Y1") ? UILightState.On : UILightState.Off;
                z_pel.State = move.IsAtPel("Z2") ? UILightState.On : UILightState.Off;
                z_nel.State = move.IsAtNel("Z2") ? UILightState.On : UILightState.Off;
                z_org.State = move.IsAtHome("Z2") ? UILightState.On : UILightState.Off;

                //监控当前坐标与当前速度
                x_point.Text = move.GetCurPos("X0").ToString();
                y_point.Text= move.GetCurPos("Y1").ToString();
                z_point.Text = move.GetCurPos("Z2").ToString();

                x_speed.Text = move.GetCurSpeed("X0").ToString();
                y_speed.Text = move.GetCurSpeed("Y1").ToString();
                z_speed.Text = move.GetCurSpeed("Z2").ToString();
            }
        }
        private void IsEnabled(bool enabled)//改变控件的使能状态
        {
            bt_left.Enabled = bt_right.Enabled = bt_down.Enabled = bt_top.Enabled = bt_z_down.Enabled
                = bt_z_top.Enabled = bt_stop.Enabled = bt_run.Enabled = bt_pause.Enabled = enabled;
        }
        private void MenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if(e.ClickedItem.Text.Equals("保存"))
            {
                SaveParameter();
            }
        }
        //保存参数
        private void SaveParameter()
        {
            if(pf == null)
            {
                pf = new PF();      
            }
            pf.Parameter = pgd.SelectedObject as Parameter;
            bool b = new SaveAndLoad().Save(pfFile, pf);
            if (b)
            {
                MessageBox.Show(this, "参数保存成功", "提示");
            }
            else
            {
                MessageBox.Show(this, "参数保存失败", "提示");
            }
        }
        //加载运动参数
        private void LoadParamter()
        {
            if(File.Exists(pfFile))
            {
                //如果存在就加载配方
                var obj= new SaveAndLoad().Load(pfFile);
                if(obj!=null)
                {
                    pgd.SelectedObject = (obj as PF).Parameter;
                    pf = (obj as PF);
                    MessageBox.Show(this, "加载数据成功", "提示");
                }
                else
                {
                    MessageBox.Show(this, "加载数据失败", "提示");
                }

            }
            else//如果不存在
            {
                Parameter para= new Parameter();    
                pgd.SelectedObject = para;//把参数对象赋值给这个控件的属性
            }
        }
        private void JogMove(object sender, MouseEventArgs e)
        {
            if (!move.isConnect) return;
            if(sender.Equals(bt_left))
            {
                move.JogMove("X0", MoveDir.负方向);
            }
            else if(sender.Equals(bt_right))
            {
                move.JogMove("X0", MoveDir.正方向);
            }
            else if(sender.Equals(bt_top))
            {
                move.JogMove("Y1", MoveDir.正方向);
            }
            else if (sender.Equals(bt_down))
            {
                move.JogMove("Y1", MoveDir.负方向);
            }
            else if (sender.Equals(bt_z_top))
            {
                move.JogMove("Z2", MoveDir.正方向);
            }
            else if (sender.Equals(bt_z_down))
            {
                move.JogMove("Z2", MoveDir.负方向);
            }
        }
        //JOG 停止
        private void JogStop(object sender, MouseEventArgs e)
        {
            if (!move.isConnect) return;
            if (sender.Equals(bt_left)||sender.Equals(bt_right))
            {
                move.JogStop("X0", StopMode.减速停止);
            }
            if (sender.Equals(bt_top) || sender.Equals(bt_down))
            {
                move.JogStop("Y1", StopMode.减速停止);
            }
            if (sender.Equals(bt_z_top) || sender.Equals(bt_z_down))
            {
                move.JogStop("Z2", StopMode.减速停止);
            }
        }
        //向表格中添加X Y Z 的坐标数据
        private void bt_add_Click(object sender, EventArgs e)
        {          
            int rows = dgv.RowCount;
            dgv.Rows.Add(1);
            dgv.Rows[rows].Cells[0].Value = rows + 1;
            dgv.Rows[rows].Cells[1].Value = x_point.Text;
            dgv.Rows[rows].Cells[2].Value = y_point.Text;
            dgv.Rows[rows].Cells[3].Value = z_point.Text;
        }
            /// <summary>
            /// 删除坐标数据
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="e"></param>
        private void bt_del_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            dgv.Rows.Remove(dgv.SelectedRows[0]);
            for(int i = 0; i < dgv.Rows.Count; i++)
            {
                dgv.Rows[i].Cells[0].Value = i + 1;
            }
        }
        /// <summary>
        /// 急停事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_estop_Click(object sender, EventArgs e)
        {
            if (move == null) return;
            if (!move.isConnect) return;
            move.EmgSTop();//调用急停这个方法
        }

        Task task = null;//运行程序
        ManualResetEvent pause= new ManualResetEvent(true);//用来暂停
        CancellationTokenSource stop = new CancellationTokenSource();//停止信号
        //启动自动运行程序
        private void bt_run_Click(object sender, EventArgs e)
        {
            if (!move.isConnect) return;
            bt_run.Enabled = false;
            stop= new CancellationTokenSource();
            task = new Task(Run);
            task.Start();
        }
        //停止运行
        private void bt_stop_Click(object sender, EventArgs e)
        {
            if (!move.isConnect) return;
            stop.Cancel();//停止任务线程
            bt_run.Enabled = true;
        }
        //暂停运行
        private void bt_pause_Click(object sender, EventArgs e)
        {
            if (!move.isConnect) return;
            if(task.Status == TaskStatus.Running)
            {
                pause.Reset();//暂停任务线程 使线程挂起
                bt_pause.Text = "复位";
            }
            else
            {
                bt_pause.Text = "暂停";
                pause.Set();//恢复任务线程 使线程继续
            }
            
        }
        //打算用task任务来做
        private void Run()
        {
            foreach (DataGridViewRow item in dgv.Rows)
            {
                double x = double.Parse(item.Cells[1].Value.ToString());
                double y = double.Parse(item.Cells[2].Value.ToString());
                double z = double.Parse(item.Cells[3].Value.ToString());
                if(item.Index==0)
                {
                    dgv.Rows[item.Index].DefaultCellStyle.BackColor = System.Drawing.Color.Red;

                }
                else
                {
                    dgv.Rows[item.Index - 1].DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    dgv.Rows[item.Index].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                }
                pause.WaitOne();
                if (stop.IsCancellationRequested) return;
                move.Line3ChaBu(new double[] {x,y,z},"X0","Y1","Z2");
                if (stop.IsCancellationRequested) return;
                pause.WaitOne();
            }
        }




        Thread homeThread = null;
        private void bt_home_Click(object sender, EventArgs e)
        {
            if(!move.isConnect) return;
            string name = comboBox1.Text;
            
            if (bt_home.Text=="单轴回原")
            {
                homeThread = new Thread(() => ExcuteHome(name)) { IsBackground=true};
                homeThread.Start(name);
            }
            else
            {
                homeThread.Abort();
                move.EmgSTop();
            }
            bt_home.Text = bt_home.Text == "单轴回原" ? "回原中..." : "单轴回原";
        }
        private void ExcuteHome(params string[]axisname)
        {
            foreach(string axis in axisname)
            {
               Task.Run(()=>move.Home(axis)) ;//lambda表达式
            }
        
        }
        private void bt_all_home_Click(object sender, EventArgs e)
        {
            if (bt_all_home.Text == "三轴回原")
            {
                homeThread = new Thread(() => ExcuteHome()) { IsBackground=true};
                homeThread.Start(new string[] {"X0","Y1","Z2"});
            }
            else
            {
                homeThread.Abort();
                move.EmgSTop();
            }
            bt_all_home.Text = bt_all_home.Text == "三轴回原" ? "回原中..." : "三轴回原";
        }
    }
}
