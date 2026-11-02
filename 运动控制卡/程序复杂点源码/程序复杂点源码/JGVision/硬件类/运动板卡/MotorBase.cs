
using JGVision.硬件类.运动板卡.博派;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace JGVision.硬件类.运动板卡
{
    /// <summary>
    /// 运动板卡基类
    /// </summary>
    public abstract class MotorBase
    {
        #region 基类成员
        protected int cardIndex;//卡识别编号

        protected bool stop = default(bool);//停止信号
        /// <summary>
        /// 板卡是否连接
        /// </summary>
        protected bool IsConnected { get;  set; } = default(bool);

        /// <summary>
        /// 板卡运动时的错误信息
        /// </summary>
        protected string ErrorLog { get; set; }=default(string);

        protected MotorBase(int cardindex) { cardIndex = cardindex; }
        /// <summary>
        /// 连接板卡
        /// </summary>
        /// <param name="cardNo"></param>
        /// <param name="pcIP"></param>
        /// <param name="pcPort"></param>
        /// <param name="cardIP"></param>
        /// <param name="cardPort"></param>
        /// <returns></returns>
        public abstract bool ConnectCard();
        /// <summary>
        /// 断开板卡
        /// </summary>
        /// <returns></returns>
        public abstract bool DisconnectCard();

        /// <summary>
        /// 复位板卡
        /// </summary>
        /// <returns></returns>
        public abstract bool ResetCard();

        /// <summary>
        /// 板卡是否连接上
        /// </summary>
        /// <returns></returns>
        public abstract bool IsConnect();
        /// <summary>
        /// 存放所有板卡参数实例
        /// </summary>
        private static  List<MotorParaBase> motorParaBaseList=new List<MotorParaBase>();
        /// <summary>
        /// jog运动
        /// </summary>
        /// <param name="axis_name">轴名称</param>
        /// <param name="dir">运动方向</param>
        /// <param name="speedper">速度比率</param>
        /// <returns></returns>
        public abstract bool JogMotion(string axis_name,MotionDir dir,double speedper);

        /// <summary>
        /// jog运动停止
        /// </summary>
        /// <param name="axis_name"></param>
        /// <param name="bm"></param>
        /// <returns></returns>
        public abstract bool JogStopMotion(string axis_name, BrakeMode bm=BrakeMode.Decelstop);

        /// <summary>
        /// 清除控制器所有报警
        /// </summary>
        /// <returns></returns>
        public abstract bool ResetAllAlarm();
        /// <summary>
        /// 点位运动
        /// </summary>
        /// <param name="axis_name"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public abstract bool PtPMotion(string axis_name, double distance, PositionMode pm, double speedper=1 );

        /// <summary>
        /// 所有轴急停
        /// </summary>
        public abstract void EmergencyStop();

        /// <summary>
        /// 轴回原位
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool Home(string axis_name);

        /// <summary>
        /// 停止回原
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool HomeStop(string axis_name);

        /// <summary>
        /// 获取当前指令脉冲位置
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract double GetCurrentInsPos(string axis_name);
        /// <summary>
        /// 获取当前编码器位置 
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract double GetCurrentEncPos(string axis_name);

        /// <summary>
        /// 设置轴的当前指令脉冲位置
        /// </summary>
        /// <param name="axis_name"></param>
        public abstract void SetCurrentInsPos(string axis_name);

        /// <summary>
        /// 设置当前轴编码器的位置
        /// </summary>
        /// <param name="axis_name"></param>
        public abstract void SetCurrentEncPos(string axis_name);

        /// <summary>
        /// 获取当前脉冲速度
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract double GetCurrentInsSpeed(string axis_name);
        /// <summary>
        /// 是否在原点
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool IsHome(string axis_name);
        /// <summary>
        /// 是否在负限位
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool IsNel(string axis_name);

        /// <summary>
        /// 直线插补(包知2，3，4，5轴直线插补)
        /// </summary>
        /// <param name="axis_name"></param>
        /// <param name="points"></param>
        /// <returns></returns>
        public abstract bool LineInterpolation( string[] axis_name, List<Point5D>points,bool iswait=false);

        /// <summary>
        /// 3点圆弧插补
        /// </summary>
        /// <param name="axis_name"></param>
        /// <param name="points"></param>
        /// <returns></returns>
        public abstract bool ArcInterpolation(string[] axis_name, List<Point5D> points, ArcDiretion arc_dir, bool iswait = false);
        /// <summary>
        /// 是否在正限位
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool IsPel(string axis_name);

        /// <summary>
        /// 电机驱动器是否有报警
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        public abstract bool IsAlarm(string axis_name);

        /// <summary>
        /// 将指定轴位置清零或所有轴位置清零
        /// </summary>
        /// <param name="stat"></param>
        /// <param name="count"></param>
        public abstract void ZeroInsPos(params string[]axis);

        /// <summary>
        /// 电机是否真实运行到位...可等待
        /// </summary>
        /// <param name="axis_name">轴名称</param>
        /// <param name="is_wait">是否等待</param>
        ///  <param name="set_pos">规划位置</param>
        /// <param name="is_wait">是否等待</param>
        /// <param name="outtime">超时时间</param>
        /// <returns></returns>
        public abstract bool MotorIsRealFish(string axis_name,double prf_pos,bool is_wait=false, int outtime = 10);

        /// <summary>
        /// 初始化参数
        /// </summary>
        public abstract void InitializeAxisParas();
        /// <summary>
        /// 通过轴名称找到轴索引
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        protected int FindIndexByAxisName(string axis_name)
        {
           string _ret_index= RegularExpression.RegexDigit(axis_name);
           return int.Parse(_ret_index);
        }

        /// <summary>
        /// 注入所有板卡的轴参数以及多轴插补参数
        /// </summary>
        /// <param name="motor_para">卡参数实例</param>
        public static void InjectionParameters(params MotorParaBase[] motor_para)
        {
            motorParaBaseList.Clear();
            motorParaBaseList=motor_para.ToList();         
        }
        /// <summary>
        /// 通过类型拿到轴类型的实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T GetMotorParaInstance<T>(int cardindex, string axisname="") where T:MotorParaBase
        {
            T axis = null;
            List<MotorParaBase> axiss = motorParaBaseList.FindAll(t => (t is T));
            foreach (MotorParaBase item in axiss)
            {
                if(item is ETH_NEC_NLM_AxisParameter)
                {
                    ETH_NEC_NLM_AxisParameter axis1 = (item as ETH_NEC_NLM_AxisParameter);
                    if (axis1.AxisName == axisname&&axis1.AxisToCardIndex==cardindex)
                    {
                        
                        axis = axis1 as T;
                        break;
                    }
                }
                if (item is ETH_NEC_NLM_CommonParameter&&axisname=="")
                {
                    ETH_NEC_NLM_CommonParameter axis1 = (item as ETH_NEC_NLM_CommonParameter);    
                    if(axis1.CardIndex== cardindex)
                    {
                        axis = axis1 as T;
                        
                        break;
                    }
          
                    
                }
            }
            return axis;
        }
        /// <summary>
        /// 获取轴的数量
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cardindex"></param>
        /// <returns></returns>
        protected string[] GetAxisNames<T>(int cardindex) where T : MotorParaBase
        {
            List<MotorParaBase> axiss = motorParaBaseList.FindAll(t => (t is T));
            List<string> axis = new List<string>();
            foreach (var item in axiss)
            {
                if (item is ETH_NEC_NLM_AxisParameter)
                {
                    ETH_NEC_NLM_AxisParameter axis1 = (item as ETH_NEC_NLM_AxisParameter);
                    if ( axis1.AxisToCardIndex == cardindex)
                    {
                        axis.Add(axis1.AxisName);
                    }
                }
            }
            return axis.ToArray();
        }
        /// <summary>
        /// 通过轴名称来找到索引号(博派用,如1X代表1轴X名称)
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public ushort FindAxisNumberByName(string name)
        {

            string index = RegularExpression.RegexDigit(name);
            return (ushort)int.Parse(index);
        }
        #endregion

        #region 距离单位转换
        /// <summary>
        /// 毫米转换成脉冲_纯单位换算
        /// </summary>
        /// <param name="mm"></param>
        /// <param name="daocheng"></param>
        /// <param name="perpulse"></param>
        /// <returns></returns>
        protected int MmConvertPulse(double mm, double daocheng, double perpulse)
        {
            double equivalent = Math.Round((daocheng) / perpulse, 5);
            return Convert.ToInt32(Math.Round((mm) / equivalent));
        }

        /// <summary>
        /// 脉冲转换成毫米_纯单位换算
        /// </summary>
        /// <param name="pulse"></param>
        /// <param name="daocheng"></param>
        /// <param name="perpulse"></param>
        /// <returns></returns>
        protected double PulseConvertMm(double pulse, double daocheng, double perpulse)
        {
            double equivalent = Math.Round((daocheng) / perpulse, 5);
            double distance = Math.Round((pulse * equivalent), 5);
            return distance;
        }
        #endregion

        #region 速度单位转换
        /// <summary>
        /// 脉冲/毫秒---> 转换成--->  脉冲/秒
        /// </summary>
        /// <param name="pulse"></param>
        /// <param name="daocheng"></param>
        /// <param name="perpulse"></param>
        /// <returns></returns>
        protected double PulsePerMSConvertMmPerS(double pulse, double daocheng, double perpulse)
        {
            double equivalent = Math.Round((daocheng) / perpulse, 5);
            double Rate = Math.Pow(10, 3);
            double distance = Math.Round((pulse * equivalent * Rate), 5);
            return distance;

        }

        /// <summary>
        ///  毫米/秒---> 转换成--->  脉冲/秒--->    脉冲/毫秒
        /// </summary>
        /// <param name="mm"></param>
        /// <param name="daocheng"></param>
        /// <param name="perpulse"></param>
        /// <returns></returns>
        protected double MmPerSConvertPulsePerMS(double mm, double daocheng, double perpulse)
        {
            double equivalent = Math.Round((daocheng) / perpulse, 5);
            double Rate = Math.Pow(10, 3);
            return Convert.ToDouble(Math.Round(mm / equivalent / Rate, 5));
        }
        /// <summary>
        /// 毫米/秒--->  转换成--->  脉冲/秒--->    脉冲/毫秒(含脉冲当量参数输入)
        /// </summary>
        /// <param name="mm"></param>
        /// <param name="pulseEquiv"></param>
        /// <returns></returns>
        protected double MmPerSConvertPulsePerMS_Equiv(double mm, double pulseEquiv)
        {
            double equivalent = pulseEquiv;
            double Rate = Math.Pow(10, 3);
            return Convert.ToDouble(Math.Round(mm / equivalent / Rate, 5));
        }
        #endregion

        #region 加速度与减速度单位转换
        /// <summary>
        /// 毫米每2次方秒转换成脉冲每2次方毫秒_加速度转换
        /// </summary>
        /// <param name="addsubspeed">加速度或减速度</param>
        /// <param name="daocheng">丝杆导程</param>
        /// <param name="perpulse">电机每转脉冲数</param>
        /// <returns></returns>
        protected double MmPer2PowerSConvertPulsePer2PowerMS(double addsubspeed, double daocheng, double perpulse)//毫米转换成脉冲
        {
            double equivalent = Math.Round(daocheng / perpulse, 5);
            double Rate = Math.Pow(10, 6);
            return Convert.ToDouble(Math.Round((addsubspeed) / equivalent / Rate, 5));
        }
        /// <summary>
        /// 毫米每2次方秒转换成脉冲每2次方毫秒_加速度转换(含脉冲当量参数输入)
        /// </summary>
        /// <param name="addspeed">加速度或减速度</param>
        /// <param name="pulseEquiv">脉冲当量</param>
        /// <returns></returns>
        protected double MmPer2PowerSCvtPulsePer2PowerMS_Equiv(double addsubspeed, double pulseEquiv)//毫米转换成脉冲
        {
            double equivalent = pulseEquiv;
            double Rate = Math.Pow(10, 6);
            return Convert.ToDouble(Math.Round((addsubspeed) / equivalent / Rate, 5));
        }
        #endregion
    }
}
