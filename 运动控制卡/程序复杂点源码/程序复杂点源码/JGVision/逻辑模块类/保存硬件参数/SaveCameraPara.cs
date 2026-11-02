using JGVision.硬件类.相机;
using JGVision.硬件类.运动板卡;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.逻辑模块类.保存硬件参数
{
    /// <summary>
    /// 保存相机参数
    /// </summary>
    public class SaveCameraPara:Fold,IDisposable
    {
        public void Dispose()
        {
            GC.Collect();
        }
        //相机文件后缀名
        protected readonly string suffixName = ".camara";
        public bool SavePara(SaveMode mode, List<CameraParamet> para)
        {
            string path = GetFolds(DeviceStorageClass.HardWare_Camera);
            if (!path.EndsWith("\\")) { path = path + @"\"; }
            string file_name = string.Empty;
            int ret=0;
            foreach (var item in para)
            {
                switch(mode)
                {
                    case SaveMode.Binary_Serializa:
                        //存储是以相机品牌与相机编号来命名的
                        bool ret1=SerialFile.Serialize_FileOrObject(item, path + item.cameraBrand + "_" + item.cameraNum + suffixName);
                        if (ret1 == false) ret++;
                        break;
                }
            }
            if(ret == 0) { return true; }
            else
            return false;

        }
    }
}
