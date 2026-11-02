using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Xml.Serialization;

namespace JGVision.硬件类.运动板卡.博派
{
    #region 博派ETH_NEC_NLM系列

    public enum ErrorType:sbyte
    {
        [Description("指令执行成功")]
        执行成功=0,
        [Description("检测命令执行条件是否满足")]
        执行失败=1,
        [Description("如有需要，联系厂家")]
        版本不支持该API=2,
        [Description("检测参数是否合理")]
        参数错误=7,
        [Description("接线是否牢靠，更换板卡")]
        通讯失败=-1,
        [Description("是否输入正确串口名，是否调用 2 次 MC_Open")]
        打开控制器失败=-6,
        [Description("检测运动控制器是否连接，是否打开。更换板卡")]
        运动控制器无响应=-7
    }
    /// <summary>
    /// 回原模式
    /// </summary>
    public enum HomeMode
    {
        [Description("直接回原")]
        HOME=1,
        [Description("home+index回原")]
        HOME_INDEX=2,
    }
    /// <summary>
    /// 回原方向
    /// </summary>
    public enum HomeDir
    {
        [Description("回原负方向")]
        Negative = 0,
        [Description("回原正方向")]
        Positive = 1,
      
    }

    /// <summary>
    /// 博派板卡单轴参数类
    /// </summary>
    [XmlRoot("ETH_NEC_NLM_AxisParameter")]
    [Serializable]
    public class ETH_NEC_NLM_AxisParameter: MotorParaBase
    {
        #region 单轴通用参数设置
        [Category("通用参数设置")]
        [DisplayName("轴名称与轴编号")]
        [Description("轴名称与轴编号")]
        public string AxisName { set; get; }

        [Category("通用参数设置")]
        [DisplayName("轴对应的卡的编号")]
        [Description("轴对应的卡的编号")]
        public int AxisToCardIndex { set;get; } 

        [Category("通用参数设置")]
        [DisplayName("丝杆螺距")]
        [Description("丝杆螺距 单位:mm")]
        public double ScrewPitch { get; set; } = 4;

        [Category("通用参数设置")]
        [DisplayName("电机每转发出的脉冲数量")]
        [Description("电机每转发出的脉冲数量 单位:pulse")]
        public double MotorRevolutionPulses { get; set; } = 10000;

        [Category("通用参数设置")]
        [DisplayName("负软限位位置")]
        [Description("负软限位 单位:mm")]
        public double SoftNegtiveLimit { get; set; } = 0;
        [Category("通用参数设置")]
        [DisplayName("正软限位位置")]
        [Description("正软限位 单位:mm")]
        public double SoftPositiveLimit { get; set; } = 0;

        [Category("通用参数设置")]
        [DisplayName("正软限位是否激活")]
        [Description("正软限位是否激活 激活设为true 激活设为false")]
        public bool SoftPositiveActivate { get; set; } = false;
   
        [Category("通用参数设置")]
        [DisplayName("负软限位是否激活")]
        [Description("负软限位是否激活 激活设为true 不激活设为false")]
        public bool SoftNegativeActivate { get; set; } = false;

        [Category("通用参数设置")]
        [DisplayName("正限位有效电平")]
        [Description("正限位有效电平,低电平触发=1 高电平触发=0")]
        public Level PelLevel { get; set; } = Level.Low_active;

        [Category("通用参数设置")]
        [DisplayName("正限位是否激活")]
        [Description("正限位是否激活 激活设为true 不激活设为false")]
        public bool PelLimitActivate { get; set; } = true;

        [Category("通用参数设置")]
        [DisplayName("负限位是否激活")]
        [Description("负限位是否激活 激活设为true 不激活设为false")]
        public bool NelLimitActivate { get; set; } = true;

        [Category("通用参数设置")]
        [DisplayName("负限位有效电平")]
        [Description("负限位有效电平,低电平触发=1 高电平触发=0")]
        public Level NelLevel { get; set; } = Level.Low_active;


        [Category("通用参数设置")]
        [DisplayName("驱动器报警是否激活")]
        [Description("驱动器报警是否激活 激活设为true 不激活设为false")]
        public bool DriverAlarmActivate { get; set; } = true;

        [Category("通用参数设置")]
        [DisplayName("驱动器报警有效电平")]
        [Description("驱动器报警有效电平,低电平触发还是高电平触发")]
        public Level DriverAlmLevel { get; set; } =Level.Low_active;

        [Category("通用参数设置")]
        [DisplayName("脉冲方向是否反向")]
        [Description("脉冲方向是否反向 0不反向 1反向")]
        public byte PulseReversed { get; set ; } = 0;

        [Category("通用参数设置")]
        [DisplayName("编码器方向是否反向")]
        [Description("编码器方向是否反向 0不反向 1反向")]
        public byte EncReversed { get; set; } = 0;

        [Category("通用参数设置")]
        [DisplayName("负限位映射输入端口编号")]
        [Description("负限位映射输入端口编号 X0 X1 X2 X3 X4 X5 ")]
        public short NelMapInputNum { get; set; } = -1;

        [Category("通用参数设置")]
        [DisplayName("正限位映射输入端口编号")]
        [Description("正限位映射输入端口编号 X0 X1 X2 X3 X4 X5 ")]
        public short PelMapInputputNum { get;set; } = -1;
        #endregion

        #region 单轴回原点参数设置
        [Category("回原点参数设置")]
        [DisplayName("原点有效电平")]
        [Description("原点有效电平,低电平触发还是高电平触发 默认出厂低电平原点=0 0=电平不取反 1=电平取反")]
        public Level OriginLevel { get; set; } = Level.Low_active;//ok
        [Category("回原点参数设置")]
        [DisplayName("回原点快移速度")]
        [Description("回原点快移速度 单位:mm/s")]
        public double HomeFastSpeed { set; get; } = 1; 


        [Category("回原点参数设置")]
        [DisplayName("回原点定位速度")]
        [Description("回原点定位速度 单位:mm/s")]
        public double HomePositionSpeed { set; get; } = 0.5;

        [Category("回原点参数设置")]
        [DisplayName("回原点寻找index速度")]
        [Description("回原点寻找index速度 单位:mm/s")]
        public double HomeIndexSpeed { set; get; } = 1;

        [Category("回原点参数设置")]
        [DisplayName("回原点加速度")]
        [Description("回原点加速度 单位:mm/s^2")]
        public double HomeAddSpeed { set; get; } = 1;

        [Category("回原点参数设置")]
        [DisplayName("回原点方向")]
        [Description("回原点方向：HomeNegative负方向回原,HomePositive正方向回原")]
        public HomeDir HomeDIR { set; get; } = HomeDir.Positive;


        [Category("回原点参数设置")]
        [DisplayName("回原点偏移")]
        [Description("回原点偏移量 单位:mm")]
        public double HomeOffset { set; get; } = 0d;

        [Category("回原点参数设置")]
        [DisplayName("回原点时在原点位置时的回退距离")]
        [Description("回原点时在原点位置时的回退距离 单位:mm")]
        public double StopOrgBackDistance { set; get; } = 20;


        [Category("回原点参数设置")]
        [DisplayName("回原点时在原点位置时的回退距离")]
        [Description("回原点时在原点位置时的回退距离 单位:mm")]
        public double StopLimitBackDistance { set; get; } = 20;

        [Category("回原点参数设置")]
        [DisplayName("回原点时最大的搜索距离")]
        [Description("回原点时最大的搜索距离 单位:mm")]
        public double HomeMaxSearchDis { set; get; } = 30;

        [Category("回原点参数设置")]
        [DisplayName("回原点模式")]
        [Description("回原点模式：home为home回零，home_index为home加index回零，index为index回零")]
        public HomeMode HomeMode { set; get; } = HomeMode.HOME;


        #endregion

        #region 单轴JOG运行参数

        [Category("JOG运行参数设置")]
        [DisplayName("JOG速度")]
        [Description("JOG速度 单位:mm/s")]
        public double JogSpeed { get; set; } = 1;//OK


        [Category("JOG运行参数设置")]
        [DisplayName("JOG加速度")]
        [Description("JOG加速度 单位:mm/s^2")]
        public double JogAddSpeed { get; set; } = 1;//OK

        [Category("JOG运行参数设置")]
        [DisplayName("JOG减速度")]
        [Description("JOG减速度 单位:mm/s^2")]
        public double JogSubSpeed { get; set; } = 1; //OK
        //平滑时间(需要设置为0)
        [Category("JOG运行参数设置")]
        [DisplayName("平滑时间")]
        [Description("平滑时间 单位:ms 范围:0-32767")]
        public double JogSmoothTime { get; set; } = 0;


        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动运动时的起始速度")]
        [Description("点位运动运动时的起始速度 单位:mm/s")]
        public double PtPStartSpeed { get; set; } = 1;
        #endregion

        #region 单轴点位运行参数
        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动加速度")]
        [Description("点位运动加速度 单位:mm/s^2")]
        public double PtPAddSpeed { get; set; } = 1;

        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动减速度")]
        [Description("点位运动减速度 单位:mm/s^2")]
        public double PtPSubSpeed { get; set; } = 1; 
        //平滑时间(需要设置为0)
        [Category("点位运动运行参数设置")]
        [DisplayName("平滑时间")]
        [Description("平滑时间 单位:ms 范围:0-32767")]
        public double PtPSmoothTime { get; set; } = 0;

        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动速度")]
        [Description("点位运动速度 单位:mm/s")]
        public double PtPSpeed { get; set; } = 1;

        #endregion

    }

    /// <summary>
    /// 公共参数类
    /// </summary>
    [XmlRoot("ETH_NEC_NLM_CommonParameter")]
    [Serializable]
    public class ETH_NEC_NLM_CommonParameter: MotorParaBase
    {
        #region 公共参数设置
        [Category("公共参数设置")]
        [DisplayName("卡品牌")]
        [Description("卡品牌")]
        public CardBrand CardBrandName { get; set; }


        [Category("公共参数设置")]
        [DisplayName("卡型号")]
        [Description("卡型号")]
        public CardModel CardModelName { get; set; }

        [Category("公共参数设置")]
        [DisplayName("卡分配编号")]
        [Description("卡分配编号")]
        public ushort CardIndex { get; set; }

        [Category("公共参数设置")]
        [DisplayName("卡运动编号")]
        [Description("卡运动编号 可以当做坐标系号")]
        public short CardMotorNum { get; set; } = 1;

        [Category("公共参数设置")]
        [DisplayName("多轴插补")]
        [Description("多轴插补")]
        public string Name { set; get; } = "多轴插补";

        [Category("公共参数设置")]
        [DisplayName("卡的IP")]
        [Description("卡的IP 出厂=192.168.0.1")]
        public string CardIp { get; set; } = "192.168.0.1";

        [Category("公共参数设置")]
        [DisplayName("卡的IP端口")]
        [Description("卡的IP端口 出厂=60000")]
        public int CardPort { get; set; } = 60000;

        [Category("公共参数设置")]
        [DisplayName("本机电脑IP")]
        [Description("本机电脑IP ")]
        public string PcIp { get; set; } = "192.168.0.200";

        [Category("公共参数设置")]
        [DisplayName("本机电脑端口")]
        [Description("本机电脑端口 出厂=60000")]
        public int PcPort { get; set; } = 60000;

        [Category("公共参数设置")]
        [DisplayName("急停电平")]
        [Description("急停电平 常闭或常开 低电平表示常闭 高电平表示常开")]
        public Level EmergencyLevel { get; set; } = Level.High_active;

    

        #endregion

        #region 插补参数设置
        [Category("插补执行参数设置")]
        [DisplayName("插补坐标系维数")]
        [Description("插补坐标系维数")]
        public double Dimension { get; } = 3;

        [Category("插补执行参数设置")]
        [DisplayName("插补最大合成速度")]
        [Description("插补最大合成速度 单位:mm/s")]
        public double InterpllateVel { set; get; } = 1;

        [Category("插补执行参数设置")]
        [DisplayName("插补最大合成加速度")]
        [Description("插补最大合成加速度 单位:mm/s^2")]
        public double InterpolateAccVel { get; set; } = 1;

        [Category("插补执行参数设置")]
        [DisplayName("插补最小匀速段时间")]
        [Description("插补最小匀速段时间 范围0-32767ms")]
        public double EvenTime { get; set; } = 1;

        [Category("插补执行参数设置")]
        [DisplayName("坐标系最大速度")]
        [Description("坐标系最大速度 mm/s")]
        public double CoordSysMaxSpeed { set; get; } = 1;

        [Category("插补执行参数设置")]
        [DisplayName("坐标系最大加速度")]
        [Description("坐标系最大加速度 mm/s^2")]
        public double CoordSysMaxAddSpeed { set; get; } = 1;


        [Category("插补执行参数设置")]
        [DisplayName("插补终点速度")]
        [Description("插补终点速度 mm/s")]
        public double InterpolateEndSpeed { get; set; } = 0;

        #endregion

    }
    #endregion
}
