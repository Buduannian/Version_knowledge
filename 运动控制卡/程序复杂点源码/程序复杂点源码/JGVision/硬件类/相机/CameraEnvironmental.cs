using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.硬件类.相机
{
    /// <summary>
    /// 相机环境类
    /// </summary>
    public class CameraEnvironmental
    {
        //封装所有相机实例
        private static List<Camera>listCamera=new List<Camera>();
        public CameraEnvironmental(List<CameraParamet>list)
        {
            if(list == null) { return; }
            foreach (var item in list)
            {
               switch(item.cameraBrand)
                {
                    case CameraBrand.海康:
                         if(item.cameraDriver==(CameraDriver.MVision|CameraDriver.GigEvision2|CameraDriver.GenICamTL))
                         {
                            listCamera.Add(  new HikCamera_ETH(item)); 
                            break;
                         }
                        break;
                        //可继续添加
                }
            }

        }
        /// <summary>
        /// 通相相机编号获取相机实例
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Camera GetCameraInstance(int index)
        {
           return listCamera.Find(t => t.cameraPara.cameraNum == index);

        }
    }
}
