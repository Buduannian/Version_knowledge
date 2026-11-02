using JGVision.硬件类.运动板卡;
using JGVision.逻辑模块类.保存硬件参数;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Sunny.UI;

namespace JGVision.逻辑模块类.初始化硬件参数
{
    /// <summary>
    /// 初始化板卡参数类
    /// </summary>
    public class InitializationMotorCardPara:SaveMotorCardPara
    {

        /// <summary>
        ///  初始化板卡参数
        /// </summary>
        /// <returns>返回参数类、文件名</returns>
        public (List<MotorParaBase>,List<string>) InitialMotorPara()
        {
            string path = GetFolds(DeviceStorageClass.HardWare_Card);
            if (!Directory.Exists(path)) return default((List<MotorParaBase>, List<string>));

            List<string> list_files = new List<string>();
            List<MotorParaBase> list_para = new List<MotorParaBase>();
            Directory.GetFiles(path).Select(t=> Path.GetFileNameWithoutExtension(t)).ForEach(m =>
            {
                list_files.Add(m.ToString());
            });
            Directory.GetFiles(path).ForEach(t =>
            {
               list_para.Add(  SerialFile.Deserialize_FileOrObject(t) as MotorParaBase);
            });
            //移除为空的对象
            list_para= list_para.FindAll(t => t != null);

            //向运动控制基类注入所有板卡型号运动参数实例
            MotorBase.InjectionParameters(list_para.ToArray());

            //向运动控制环境类注入所有板卡型号运动实例
            new CardEnvironmental(list_files.ToArray());


            return (list_para,list_files);
        }
    }
}
