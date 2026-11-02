//using JGVision.硬件类.运动板卡.博派;
using JGVision.硬件类.运动板卡.博派;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JGVision.硬件类.运动板卡.雷赛
{
    #region 雷赛DMC2410 DMC2410B DMC2410C系列
    /// <summary>
    /// 回原模式
    /// </summary>
    public enum HomeMode
    {
        [Description("一次回原")]
        HOME,
        [Description("一次回原加回找")]
        HOME_Look_Back,
        [Description("二次回原")]
        HOME_TWO,
    }
    /// <summary>
    /// DMC2410返回的错误码
    /// </summary>
    public enum DMC_2410_ErrorCode
    {
        [Description("表示成功")]
        ERR_NOERR=0,
        [Description("未知错误")]
        ERR_UNKNOWN =1,
        [Description("参数错误")]
        ERR_PARAERR =2, 
        [Description("操作超时")]
        ERR_TIMEOUT =3,
        [Description("控制卡状态忙")] 
        ERR_CONTROLLERBUSY =4 ,
        [Description("卡号错误，可能由于函数参数中的卡号或轴号超出范围\r\n产生，" +
            "比如有两张卡分别为\r\n0 号和 1 号卡，当轴号为 8\r\n时根据计算应该为 2 号卡，\r\n此时就会产生错误")]
        MOTION_ERR_HANDLEERR =9,
        [Description("数据传输错误，请检查PCI 槽位是否松动")]
        ERR_SENDERR = 10,
        [Description("控制器返回参数错误")]
        ERR_FIRMWARE_INVALID_PARA=20,
        [Description("控制器返回当前状态不允许操作")]
        ERR_FIRMWARE_STATE_ERR =22,
        [Description("控制器不支持的功能")]
        ERR_FIRMWARE_CARD_NOT_SUPPORT=24 
    }
    [XmlRoot("DMC2410B_AxisParameter")]
    [Serializable]
    public class DMC2410B_AxisParameter : DMC2410_AxisParameter
    {

    }
    [XmlRoot("DMC2410B_CommonParameter")]
    [Serializable]
    public class DMC2410B_CommonParameter : DMC2410_CommonParameter
    {

    }
    [XmlRoot("DMC2410C_AxisParameter")]
    [Serializable]
    public class DMC2410C_AxisParameter : DMC2410_AxisParameter
    {

    }
    [XmlRoot("DMC2410C_CommonParameter")]
    [Serializable]
    public class DMC2410C_CommonParameter : DMC2410_CommonParameter
    {

    }
    /// <summary>
    /// 博派板卡单轴参数类
    /// </summary>
    [XmlRoot("DMC2410_AxisParameter")]
    [Serializable]
    public class DMC2410_AxisParameter: MotorParaBase
    {
        #region 单轴通用参数设置
        [Category("通用参数设置")]
        [DisplayName("轴名称与轴编号")]
        [Description("轴名称与轴编号")]
        public string AxisName { set; get; }

        [Category("通用参数设置")]
        [DisplayName("丝杆螺距")]
        [Description("丝杆螺距 单位:mm")]
        public double ScrewPitch { get; set; } = 5;

        [Category("通用参数设置")]
        [DisplayName("电机每转发出的脉冲数量")]
        [Description("电机每转发出的脉冲数量 单位:pulse")]
        public double MotorRevolutionPulses { get; set; } = 10000;

        [Category("通用参数设置")]
        [DisplayName("负软限位")]
        [Description("负软限位 单位:mm")]
        public double SoftNegtiveLimit { get; set; } = 0;
        [Category("通用参数设置")]
        [DisplayName("正软限位")]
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
        [Description("正限位有效电平,低电平触发还是高电平触发")]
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
        [Description("负限位有效电平,低电平触发还是高电平触发")]
        public Level NelLevel { get; set; } = Level.Low_active;

        [Category("通用参数设置")]
        [DisplayName("驱动器报警是否激活")]
        [Description("驱动器报警是否激活 激活设为true 不激活设为false")]
        public bool DriverAlarmActivate { get; set; } = true;

        [Category("通用参数设置")]
        [DisplayName("驱动器报警有效电平")]
        [Description("驱动器报警有效电平,低电平触发还是高电平触发")]
        public Level DriverAlmLevel { get; set; } = Level.Low_active;
        #endregion

        #region 单轴回原点参数设置
        [Category("回原点参数设置")]
        [DisplayName("原点有效电平")]
        [Description("原点有效电平,低电平触发还是高电平触发")]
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
        public double HomeOffset { set; get; } = 0d;//ok


        [Category("回原点参数设置")]
        [DisplayName("回原点模式")]
        [Description("回原点模式：home为home回零，home_index为home加index回零，index为index回零")]
        public HomeMode HomeMode { set; get; } = HomeMode.HOME;//ok


        #endregion

        #region 单轴JOG运行参数

        [Category("JOG运行参数设置")]
        [DisplayName("JOG高速")]
        [Description("JOG高速 单位:mm/s")]
        public double JogHighSpeed { get; set; } = 1;//OK

        [Category("JOG运行参数设置")]
        [DisplayName("JOG中速")]
        [Description("JOG中速 单位:mm/s")]
        public double JogMediumSpeed { set; get; } = 1;


        [Category("JOG运行参数设置")]
        [DisplayName("JOG低速")]
        [Description("JOG低速 单位:mm/s")]
        public double JogLowSpeed { set; get; } = 1;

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
        [Description("平滑时间 单位:ms")]
        public double JogSmoothTime { get; set; } = 0;


        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动运动时的起始速度")]
        [Description("点位运动运动时的起始速度 单位:mm/s")]
        public double JogStartSpeed { get; set; } = 1;
        #endregion

        #region 单轴点位运行参数
        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动加速度")]
        [Description("点位运动加速度 单位:mm/s^2")]
        public double PointPosAddSpeed { get; set; } = 1;

        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动减速度")]
        [Description("点位运动减速度 单位:mm/s^2")]
        public double PointPosSubSpeed { get; set; } = 1;
        //平滑时间(需要设置为0)
        [Category("点位运动运行参数设置")]
        [DisplayName("平滑时间")]
        [Description("平滑时间 单位:ms")]
        public double PointPosSmoothTime { get; set; } = 0;

        [Category("点位运动运行参数设置")]
        [DisplayName("点位运动速度")]
        [Description("点位运动速度 单位:ms")]
        public double PointPosSpeed { get; set; } = 1;

        #endregion

    }

    /// <summary>
    /// 公共参数类
    /// </summary>
    [XmlRoot("DMC2410_CommonParameter")]
    [Serializable]
    public class DMC2410_CommonParameter: MotorParaBase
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
        [DisplayName("卡编号")]
        [Description("卡编号")]
        public ushort CardIndex { get; set; }

        [Category("公共参数设置")]
        [DisplayName("多轴插补")]
        [Description("多轴插补")]
        public string Name { set; get; } = "多轴插补";





        [Category("公共参数设置")]
        [DisplayName("急停电平")]
        [Description("急停电平 常闭或常开 低电平表示常闭 高电平表示常开")]
        public Level EmergencyLevel { get; set; } = Level.High_active;


        #endregion

        #region 插补参数设置
        [Category("插补执行参数设置")]
        [DisplayName("插补坐标系维数")]
        [Description("插补坐标系维数")]
        public double Dimension { get; } = 4;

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
        [Description("插补最小匀速段时间")]
        public double EvenTime { get; set; } = 1;

        [Category("插补执行参数设置")]
        [DisplayName("插补启动速度")]
        [Description("插补启动速度")]
        public double InterpolateStartSpeed { get; set; } = 1;

        #endregion

    }
    #endregion
}
