using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoveControlSoft
{
    public enum SpeedUnit
    {
        pulse_s,
        pulse_ms,
    }
    /// <summary>
    /// 定位模式
    /// </summary>
    public enum PotionMode
    {
        相对定位,
        绝对定位,
    }
    /// <summary>
    /// 停止模式
    /// </summary>
    public enum StopMode
    {
        立即停止,
        减速停止,
    }
    /// <summary>
    /// 回原速度模式
    /// </summary>
    public enum HomeSpeedMode
    {
        低速回原,
        高速回原,
    }
    /// <summary>
    /// 回原模式
    /// </summary>
    public enum HomeMode
    {
        一次回原,
        二次回原 = 3,
        一次回原加回找 = 4,
    }
    /// <summary>
    /// 轴运行状态
    /// </summary>
    public enum AxisStatu
    {
        运行,
        停止,
    }
    /// <summary>
    /// 限位电平模式
    /// </summary>
    public enum ElLevelMode
    {
        立即停_低有效 = 0,
        减速停_低有效 = 1,
        立即停_高有效 = 2,
        减速停_高有效 = 3
    }
    /// <summary>
    /// 回原点逻辑电平
    /// </summary>
    public enum HomeLogicLevel
    {
        低电平有效 = 0,
        高电平有效 = 1,
    }
    /// <summary>
    /// 回原点方向
    /// </summary>
    public enum HomeDir
    {
        正方向回原点 = 1,
        负方向回原点 = 2,
    }
    /// <summary>
    /// 运动方向
    /// </summary>
    public enum MoveDir
    {
        负方向 = 0,
        正方向 =1,
       
    }
    /// <summary>
    /// 此类专门用来存放运动参数
    /// </summary>
    [Serializable] //表示此类可以被序列化
    public class Parameter
    {

        [Category("单轴参数设置")]
        [DisplayName("回原模式")]
        [Description("回原模式 ")]
        public HomeMode[] HomeModes { set; get; } = new HomeMode[] { HomeMode.一次回原加回找, HomeMode.一次回原加回找, HomeMode.一次回原加回找 };

        [Category("单轴参数设置")]
        [DisplayName("回原点逻辑电平")]
        [Description("回原点逻辑电平 如果传感器是常开 选低电平有效 反正 选高电平有效")]
        public HomeLogicLevel[] HomeLogicLevels { get; set; } = new HomeLogicLevel[] { HomeLogicLevel.低电平有效, HomeLogicLevel.低电平有效, HomeLogicLevel.低电平有效 };

        [Category("单轴参数设置")]
        [DisplayName("脉冲模式")]
        [Description("脉冲模式 设置范围:[0-5]")]
        public UInt16[] PulseMode { set; get; } = new UInt16[] { 0, 0, 0 };

        [Category("单轴参数设置")]
        [DisplayName("点动低速度")]
        [Description("点动速度 单位:mm/s")]
        public double[] JogLowSpeed { get; set; } = new double[] { 5, 5, 5 };

        [Category("单轴参数设置")]
        [DisplayName("点动高速度")]
        [Description("点动速度 单位:mm/s")]
        public double[] JogHighSpeed { get; set; } = new double[] { 5, 5, 5 };

        [Category("单轴参数设置")]
        [DisplayName("回原方向")]
        [Description("回原方向 负方向或正方向回原")]
        public HomeDir[] Dir { get; set; } = new HomeDir[] { HomeDir.负方向回原点, HomeDir.负方向回原点, HomeDir.负方向回原点 };

        [Category("单轴参数设置")]
        [DisplayName("回原速度模式")]
        [Description("回原速度模式 低速回原还是高速回原")]
        public HomeSpeedMode[] Mode { get; set; } = new HomeSpeedMode[] { HomeSpeedMode.低速回原, HomeSpeedMode.低速回原, HomeSpeedMode.低速回原 };

        [Category("单轴参数设置")]
        [DisplayName("限位电平模式")]
        [Description("限位电平模式 此模式有四种")]
        public ElLevelMode[] ElLevel { get; set; } = new ElLevelMode[] { ElLevelMode.立即停_高有效, ElLevelMode.立即停_高有效, ElLevelMode.立即停_高有效 };

        [Category("单轴参数设置")]
        [DisplayName("停止模式")]
        [Description("停止模式 减速停还是立即停")]
        public StopMode[] AxisStopMode { get; set; } = new StopMode[] { StopMode.减速停止, StopMode.减速停止, StopMode.减速停止 };

        [Category("单轴参数设置")]
        [DisplayName("加速时间")]
        [Description("加速时间 ms 0-2000")]
        public double[] AddTime { get; set; } = new double[]{10,10,10};

        [Category("单轴参数设置")]
        [DisplayName("减速时间")]
        [Description("减速时间  ms 0-2000")]
        public double[] SubTime { get; set; } = new double[] {10,10,10};

        [Category("单轴参数设置")]
        [DisplayName("S段平滑时间")]
        [Description("S段平滑时间  ms 0-50")]
        public double[] STime { get; set; }= new double[] {10,10,10};

        [Category("单轴参数设置")]
        [DisplayName("丝杆导程")]
        [Description("丝杆导程 单位:mm")]
        public double[] Pitch { set; get; } = new double[] {10,10,10};

        [Category("单轴参数设置")]
        [DisplayName("电机每转脉冲数")]
        [Description("电机每转脉冲数 单位:脉冲个数")]
        public int[] PulsePer {  get; set; } = new int[] {10000,10000,10000};


        [Category("插补轴参数设置")]
        [DisplayName("插补低速")]
        [Description("插补低速 单位:mm/s")]
        public double InterLowSpeed { set; get; } = 1;

        [Category("插补轴参数设置")]
        [DisplayName("插补高速")]
        [Description("插补高速 单位:mm/s")]
        public double InterHighSpeed { set; get; } =2;

        [Category("插补轴参数设置")]
        [DisplayName("插补加速时间")]
        [Description("插补加速时间 单位:ms 0-2000")]
        public double InterAddTime { get; set; } = 10;

        [Category("插补轴参数设置")]
        [DisplayName("插补减速时间")]
        [Description("插补减速时间 单位:ms 0-2000")]
        public double InterSubTime { get; set; } = 10;

        [Category("插补轴参数设置")]
        [DisplayName("插补停止模式")]
        [Description("插补停止模式 减速停还是立即停")]
        public StopMode InterStopMode { get; set; } =StopMode.减速停止;

    }
    /// <summary>
    /// 存储参数配方
    /// </summary>
    [Serializable]//表示此类也可以被序列化
    public class PF
    {
        public Parameter Parameter { get; set; }
    }
}
