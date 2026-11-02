using HalconDotNet;
using Sunny.UI;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using H=HalconDotNet.HOperatorSet;//类的别名


namespace JGVision.硬件类.相机
{
    /// <summary>
    /// 相机基类
    /// </summary>
    [XmlRoot("Camera")]
    [Serializable]
    public abstract class Camera//相机类的基类
    {
        /*//用halcon的采集图像的回调案例
         * 绑定回调函数
          delegateCallback = new HalconDotNet.HFramegrabberCallback(MyCallback);
          IntPtr callbackPtr = HalconDotNet.HalconAPI.PinCallback(delegateCallback);
          HOperatorSet.SetFramegrabberCallback(hv_AcqHandle, "TriggerSoftware", callbackPtr, IntPtr.Zero);
          回调函数实现
          private int MyCallback(IntPtr handle, IntPtr context, IntPtr user_context)
          {
            HObject image;
            HOperatorSet.GrabImage(out image, hv_AcqHandle);  // 采集图像
          }
         */
        /// <summary>
        /// 相机采集图片回调事件
        /// </summary>
        public event Action<HObject, int> CallBackImageEvent = null;
        /// <summary>
        /// 此类封装相机参数信息
        /// </summary>
        public CameraParamet cameraPara;
        /// <summary>
        /// 相机句柄
        /// </summary>
        protected HTuple cameraHandle;

        /// <summary>
        /// 当前相机是否打开的标志
        /// </summary>
        protected volatile bool isOpen = false;

        public Camera(CameraParamet camerapara)
        {
            cameraPara = camerapara;
        }

        /// <summary>
        /// 根据驱动搜索相机型号
        /// </summary>
        /// <param name="devicename"></param>
        /// <returns></returns>
        public virtual string[] SearchCameraType(string device_name)
        {
            try
            {
                HTuple info, infoValue = new HTuple();
                //根据接口名 来获取设备信息
                H.InfoFramegrabber(new HTuple(device_name), new HTuple("device"), out info, out infoValue);
                if (infoValue.ToString() == "\"device:default\"" || infoValue.Length == 0) //表示没有搜索到采集设备
                    return null;
                else
                {
                    string[] temp = infoValue.ToString().Split(new String[] { @"|", @"\", @"""","," }, StringSplitOptions.RemoveEmptyEntries);
                    List<string> list = new List<string>();

                    CameraDriver driver = (CameraDriver)Enum.Parse(typeof(CameraDriver), device_name);
                    switch(driver)
                    {
                        case CameraDriver.DirectShow:

                            temp=temp.Where(t => (t.Length > 3)&&t!= @"unique_name").ToArray();
                            list.AddRange(temp);
                            break;
                        case CameraDriver.MVision:
                            //待添加
                            break;
                        case CameraDriver.HMV3rdParty:
                            //待添加
                            break;
                        case CameraDriver.GigEvision2:
                        case CameraDriver.GenICamTL:
                            //待添加
                            break;
                        //后续依此可以再添加
                    }
                    return list.ToArray();
                }
            }
            catch { return default(string[]); }
        }
        /// <summary>
        ///  打开相机
        /// </summary>
        /// <param name="dvice">相机驱动</param>
        /// <param name="camera_type">相机型号</param>
        /// <returns></returns>
        public virtual bool OpenCamera(string dvice, HTuple camera_type)
        {
            try
            {
                H.OpenFramegrabber(new HTuple(dvice),
                                              new HTuple(0),
                                              new HTuple(0),
                                              new HTuple(0),
                                              new HTuple(0),
                                              new HTuple(0),
                                              new HTuple(0),
                                              new HTuple("progressive"),
                                              new HTuple(-1),
                                              new HTuple("rgb"),
                                              new HTuple(-1),
                                              new HTuple("false"),
                                              new HTuple("default"),
                                              new HTuple(camera_type),
                                              new HTuple(0),
                                              new HTuple(-1),
                                              out cameraHandle
                                              );

                H.GrabImageStart(cameraHandle, -1);
                int length = cameraHandle.TupleLength();
                if (length != 0) { isOpen = true; return true; }
                else  { isOpen = false; return false; }

              
            }
            catch { return false; }
        }
        /// <summary>
        /// 根据相机句柄来关闭相机
        /// </summary>
        /// <param name="camerahandle">相机句柄</param>
        /// <returns></returns>
        public virtual bool CloseCamera()
        {
            try
            {
                isOpen = false;
                Thread.Sleep(10);
                if (cameraHandle == null) return false;
                H.CloseFramegrabber(cameraHandle);
                cameraHandle = null;
                return true;
            }
            catch { return false; }
        }

        /// <summary>
        /// 关闭所有相机
        /// </summary>
        public virtual bool CloseAllCamera()
        {
            try
            {
                isOpen = false;
                H.CloseAllFramegrabbers();
                return true;
            }
            catch { return false; }
        }
        /// <summary>
        /// 实时采集图片
        /// </summary>
        /// <param name="iswhile">是否循环</param>
        public virtual  void RealAcquisitionImage(bool iswhile)
        {
            do
            {
                try
                {
                    if (cameraHandle == null) return;
                    H.GrabImageAsync(out HObject image, cameraHandle, -1);
                    CallBackImageEvent?.Invoke(image, cameraPara is null ? 0 : cameraPara.cameraNum);
                }
                catch { return; }
            }
            while (iswhile && isOpen);
        }
        public virtual void HardAcquisitionImage()
        {
            if (isOpen == true)
            {
                do
                {
                    H.GrabImageAsync(out HObject image, cameraHandle, -1);
                    CallBackImageEvent?.Invoke(image, cameraPara is null ? 0 : cameraPara.cameraNum);

                }
                while (isOpen);
            }
        }
        /// <summary>
        /// 软触发采集图片
        /// </summary>
        Object lock1=new Object();

        public virtual HObject SoftAcquisitionImage(bool call=true,string para="1")
        {
            try
            {
                lock (lock1)
                {
                    if (isOpen == true)
                    {
                        if(call)
                        {
                            H.SetFramegrabberParam(cameraHandle, "TriggerSoftware", para);
                        }
                        //相机异步抓图
                        H.GrabImageAsync(out HObject image, cameraHandle,-1);
                        CallBackImageEvent?.Invoke(image, cameraPara is null ? 0 : cameraPara.cameraNum);
               
                        return image;

                    }
                    else return null;
                }
            }
            catch { return new HObject(); }
        }

        public abstract void SetCameraParameter(CameraParameter camera_parameter, double value);

        public abstract double[] GetCamerParameterRange(CameraParameter camera_parameter_range);

        public abstract void SetCameraAcquisitionMode(AcquisitionMode acq_mode);

        public abstract double GetCameraParameterValue(CameraParameter camera_parameter);
    }
}
    