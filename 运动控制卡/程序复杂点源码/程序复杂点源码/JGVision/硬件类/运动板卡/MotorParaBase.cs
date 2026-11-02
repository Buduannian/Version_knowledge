using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JGVision.硬件类.运动板卡
{
    /// <summary>
    /// IO节点类型
    /// </summary>
    public enum IOType
    {
        
        IO专用输入=0,
        IO通用输入,
        IO通用输出,
    }
    /// <summary>
    /// 轨迹类型
    /// </summary>
    public enum TrajectoryType
    {
        直线,
        圆弧,
    }
    /// <summary>
    /// 运动控制轴参数基类
    /// </summary>
    [XmlRoot("MotorParaBase")]
    [Serializable]
    public abstract class MotorParaBase
    {


    }
}
