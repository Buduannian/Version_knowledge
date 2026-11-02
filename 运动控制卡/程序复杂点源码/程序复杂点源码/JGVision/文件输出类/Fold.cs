using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision
{
    /// <summary>
    /// 设备存储信息类别
    /// </summary>
    public enum DeviceStorageClass
    {
        HardWare_Card,//硬件板卡信息
        HardWare_Camera,//硬件相机信息
        HardWare_Light,//硬件光源信息
        HardWare_Plc,//硬件Plc信息
        History,//设备历史记录
        Alarm,//设备报警
        Para,//设备参数
        Amount,//产量
        Formula,//档案/配方
        Image,//图片
    }
    /// <summary>
    /// 项目名称
    /// </summary>
    public enum ProgramName
    {

      通用视觉框架,
      点胶机,
      螺丝机,
      视觉柔性上料摆盘机,
      简易视觉框架,
    }
    /// <summary>
    /// 保存方式
    /// </summary>
    public enum SaveMode
    {
        [Description("Csv表格存储")]
        Csv,
        [Description("Sqllite数据库存储")]
        Sqllite,
        [Description("Excel表格存储")]
        Excel,
        [Description("二进制序列化存储")]
        Binary_Serializa,
        [Description("Xml序列化存储")]
        Xml_Serializa,
        [Description("XML存储")]
        Xml,
        [Description("Ini文本文件存储")]
        Ini,
    }
    public class Fold
    {

        #region 设备生产 监控 故障 产量 信息存储目录

        static string programFoldPath = AppDomain.CurrentDomain.BaseDirectory;//程序目录
        static string programName=ProgramName.简易视觉框架.ToString()+@"\";//项目名称

        private  string GetProgramName 
        {
            get
            {
                return programFoldPath + programName;
            }
            
        }//方便子类来拿取所有数据以及图片存储的路径
        //存储程序目录下所创建的文件夹名称
        protected readonly string[] storage_Folder =
        {
            programFoldPath+programName+ @"HardWare_Card",
            programFoldPath+programName+@"HardWare_Camera",
            programFoldPath+programName+@"HardWare_Light",
            programFoldPath + programName+@"HardWare_Plc",
            programFoldPath + programName+@"Alarm",
            programFoldPath+programName+@"Para",
            programFoldPath+programName+@"Amount",
            programFoldPath+programName+@"History",
            programFoldPath+programName+@"Formula",
            programFoldPath+programName+ @"Image"
        };
  
        #endregion
        protected string GetFolds(DeviceStorageClass dsc)
        {
            switch(dsc)
            {     
                case DeviceStorageClass.HardWare_Card:
                    return storage_Folder[0];
                case DeviceStorageClass.HardWare_Camera:
                    return storage_Folder[1];
                case DeviceStorageClass.HardWare_Light:
                    return storage_Folder[2];
                case DeviceStorageClass.HardWare_Plc:
                    return storage_Folder[3];
                case DeviceStorageClass.Alarm: 
                    return storage_Folder[4];
                case DeviceStorageClass.Para: 
                    return storage_Folder[5];
                case DeviceStorageClass.Amount: 
                    return storage_Folder[6];
                case DeviceStorageClass.History: 
                    return storage_Folder[7];
                case DeviceStorageClass.Formula:
                    return storage_Folder[8];
                case DeviceStorageClass.Image:
                    return storage_Folder[9];
                default: return string.Empty;
            }
        }

        public Fold(string program_name) { 
        
            //没有文件目录则创建文件目录
            if(!program_name.EndsWith(@"\"))
            {
                programName = program_name+"\\";
            }
            else
            {
                programName = program_name;
            }
            if(!Directory.Exists( GetProgramName))
            {
                Directory.CreateDirectory(GetProgramName);
            }
            if(!Directory.Exists(programFoldPath+"语言切换"))
            {
                Directory.CreateDirectory(programFoldPath + "语言切换");
            }
            foreach (var item in storage_Folder)
            {
                if (!Directory.Exists(item))
                {
                    Directory.CreateDirectory(item);
                }
            }
      
        }
        public Fold() { }
    }
}
