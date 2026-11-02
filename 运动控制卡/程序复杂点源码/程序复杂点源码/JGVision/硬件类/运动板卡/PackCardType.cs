using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.硬件类.运动板卡
{
    /// <summary>
    /// 封装板卡品牌
    /// </summary>
    public enum CardBrand
    {
        [Description("雷赛板卡")]
        雷赛,
        [Description("博派板卡")]
        博派,
        [Description("固高板卡")]
        固高,
     

    }
    /// <summary>
    /// 板卡型号
    /// </summary>
    public enum CardModel
    {
        [Description("固高运动板卡型号")]
        GTS400,
        [Description("雷赛运动板卡型号")]
        DMC2410,
        [Description("雷赛运动板卡型号")]
        DMC2410B,
        [Description("雷赛运动板卡型号")]
        DMC2410C,
        [Description("博派运动板卡型号")]
        ETH_NEC_NLM,

    }
    /// <summary>
    /// 定位模式
    /// </summary>
    public enum PositionMode
    {
        [Description("相对定位")]
        Rela_Location,
        [Description("绝对定位")]
        Abs_Location,
    }
    /// <summary>
    /// 轴名称
    /// </summary>
    public struct AxisName
    {
        public string X;
        public string Y;
        public string Z;
        public string R;
        public string W;
        public string U;
        public string V;
        public string E;
        public string I;  
        public string P;
        public string A;
        public string B;
        public string C;
        public string D;
        public string F;
        public string G;
        public string H;
        public string L;
        public string M;
        public string N;
        public string K;
        public string J;
        public string S;
        public string O;
    }
    /// <summary>
    /// 运动方向
    /// </summary>
    public enum MotionDir
    {
        [Description("正方向")]
        Positive,
        [Description("负方向")]
        Negative,
    }

    /// <summary>
    /// 电平
    /// </summary>
    public enum Level
    {
        [Description("低电平有效")]
        Low_active,
        [Description("高电平有效")]
        High_active,
    }
    /// <summary>
    /// 制动模式
    /// </summary>
    public enum BrakeMode
    {
        [Description("立即停止")]
        Emergencystop,
        [Description("减速停止")]
        Decelstop,
    }
    /// <summary>
    /// 圆弧插补方向
    /// </summary>
    public enum ArcDiretion
    {
        [Description("顺时针方向")]
        CW,
        [Description("逆时针方向")]
        CCW,
    }
    /// <summary>
    /// 回零状态
    /// </summary>
    public enum HomeState
    {
        [Description("尚未回零")]
        尚未回零 =0,
        [Description("回零中")]
        回零中 =1,
        [Description("回零成功")]
        回零成功 =2,
    }
}
