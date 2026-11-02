using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JGVision.硬件类.相机
{
    //相机采集模式
    public enum AcquisitionMode : byte
    {
        [Description("连续采集")]
        Continue = 0,
        [Description("软触发")]
        SoftTrigger = 1,
        [Description("硬触发")]
        HardTrigger = 2,
    }
    //所有相机驱动
    public enum CameraDriver : byte
    {
        [Description("通用型USB接口相机驱动")]
        DirectShow = 0,
        [Description("通用型以太网接口相机驱动")]
        GigEvision2 = 1,
        [Description("通用型以太网接口相机驱动")]
        GenICamTL = 2,
        [Description("海康专用以太网相机驱动")]
        MVision = 3,
        [Description("大华专用以太网相机驱动")]
        HMV3rdParty = 4,

    }
    /// <summary>
    /// 相机品牌
    /// </summary>
    public enum CameraBrand : byte
    {
        海康,
        迈德威视,
        大华,
        大恒,
        IDS,
        映美精,
        巴士勒,
        笔记本电脑,
    }
    /// <summary>
    /// 相机参数类型
    /// </summary>
    public enum CameraParameter : byte
    {
        [Description("相机曝光")]
        Exposure,
        [Description("相机增益")]
        Gain,

    }

    /// <summary>
    /// 相机参数
    /// </summary>
    [XmlRoot("CameraParamet")]
    [Serializable]
    public class CameraParamet
    {
        public string cameraName;//相机名称

        public int cameraNum;//相机编号 

        public CameraBrand cameraBrand;//相机品牌

        public CameraDriver cameraDriver;//相机驱动

        public string cameraType;//相机型号

        public AcquisitionMode acquisitionMode;//相机采集模式

        public string gainRange;//增益值范围

        public string exposeRange;//曝光值范围
      

    }
}
