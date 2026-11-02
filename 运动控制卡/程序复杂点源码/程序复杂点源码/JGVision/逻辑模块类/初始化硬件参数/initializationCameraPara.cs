using JGVision.硬件类.相机;
using JGVision.硬件类.运动板卡;
using JGVision.逻辑模块类.保存硬件参数;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.逻辑模块类.初始化硬件参数
{
    /// <summary>
    /// 初始化相机参数
    /// </summary>
    public class initializationCameraPara:SaveCameraPara
    {
        public initializationCameraPara() 
        {
        
                 
        
        }
        /// <summary>
        /// 初始化相机
        /// </summary>
        /// <returns></returns>
        public List<CameraParamet> InitialCameraPara()
        {
            string path = GetFolds(DeviceStorageClass.HardWare_Camera);
            if (!Directory.Exists(path)) return default(List<CameraParamet>);
            List<CameraParamet> list_para = new List<CameraParamet>();
            Directory.GetFiles(path).ForEach(t =>
            {
                list_para.Add(SerialFile.Deserialize_FileOrObject(t) as CameraParamet);
            });
            //移除为空的对象
            list_para = list_para.FindAll(t => t != null);

            //向相机环境类注入所有相机实例
            new CameraEnvironmental(list_para);

            return list_para;
           
        }
    }
}
