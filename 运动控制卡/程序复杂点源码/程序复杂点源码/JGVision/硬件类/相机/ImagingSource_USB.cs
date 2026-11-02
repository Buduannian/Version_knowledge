using HalconDotNet;
using netDxf.Blocks;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Serialization;
using H = HalconDotNet.HOperatorSet;
namespace JGVision.硬件类.相机
{
    /// <summary>
    /// 映美精相机
    /// </summary>
    [XmlRoot("ImagingSourceCamera_USB")]
    [Serializable]
    public class ImagingSourceCamera_USB:Camera
    {
        public ImagingSourceCamera_USB(CameraParamet cp) : base(cp)
        {

        }
        public override void SetCameraParameter(CameraParameter camera_parameter, double value)
        {
            if (camera_parameter.Equals(CameraParameter.Exposure))
            {
                //设置相机曝光时间
                //H.SetFramegrabberParam(cameraHandle, "ExposureAuto", "Off");
                H.SetFramegrabberParam(cameraHandle, "exposure", (int)value);

            }
            else if (camera_parameter.Equals(CameraParameter.Gain))
            {
                //设置相机增益
                //H.SetFramegrabberParam(cameraHandle, "GainAuto", "Off");
                H.SetFramegrabberParam(cameraHandle, "brightness", (int)value);
            }
        }
        /// <summary>
        /// 获取相机的
        /// </summary>
        /// <param name="camera_parameter_range"></param>
        /// <returns></returns>
        public override double[] GetCamerParameterRange(CameraParameter camera_parameter_range)
        {
            if (camera_parameter_range.Equals(CameraParameter.Exposure))
            {
                H.GetFramegrabberParam(cameraHandle,new HTuple("exposure_range"), out HTuple value);
                if (value.TupleLength() != 0)
                {
                    string[] v = value.ToSArr().Select(s => Regex.Replace(s, @"[^0-9\.eE-]", "")) // 移除非数字
                                          .Where(s => !string.IsNullOrEmpty(s)) // 移除非数字后为空的结果
                                          .ToArray();
                    double []d=Array.ConvertAll(v,t=>double.Parse(t));
                    double min = d.Take(2).Min();
                    double max = d.Take(2).Max();
                    return new double[] { min, max };
                }
            }
            else if (camera_parameter_range.Equals(CameraParameter.Gain))
            {
              
                H.GetFramegrabberParam(cameraHandle, new HTuple("brightness_range"), out HTuple value);
                if (value.TupleLength() != 0)
                {
                    string[] v = value.ToSArr().Select(s => Regex.Replace(s, @"[^0-9\.eE-]", "")) // 移除非数字
                                     .Where(s => !string.IsNullOrEmpty(s)) // 移除非数字后为空的结果
                                     .ToArray();
                    double[] d = Array.ConvertAll(v, t => double.Parse(t));
                    double min = d.Take(2).Min();
                    double max = d.Take(2).Max();
                    return new double[] { min, max };
                }
            }
            return null;
        }
        /// <summary>
        /// 设置相机的采集模式
        /// </summary>
        /// <param name="acq_mode"></param>
        public override void SetCameraAcquisitionMode(AcquisitionMode acq_mode)
        {
            try
            {
                if (acq_mode.Equals(AcquisitionMode.Continue))
                {
                    H.SetFramegrabberParam(cameraHandle, "grab_timeout", -1);//永不超时
                    H.SetFramegrabberParam(cameraHandle, "external_trigger", "false");
                }
                else if (acq_mode.Equals(AcquisitionMode.SoftTrigger))
                {
                    H.SetFramegrabberParam(cameraHandle, "grab_timeout", -1);//永不超时
                    //设置相机外触发模式要关闭
                    H.SetFramegrabberParam(cameraHandle, "external_trigger", "false");
                }
                else if (acq_mode.Equals(AcquisitionMode.HardTrigger))
                {
                    //USB相机暂不支持
    
                }
            }
            catch { return; }
        }

        public override double GetCameraParameterValue(CameraParameter camera_parameter)
        {
            try
            {
                HTuple value = null;
                if (camera_parameter.Equals(CameraParameter.Exposure))
                {
                    H.GetFramegrabberParam(cameraHandle, "exposure", out value);
                }
                else if (camera_parameter.Equals(CameraParameter.Gain))
                {
                    H.GetFramegrabberParam(cameraHandle, "brightness", out value);

                }
                return value;
            }
            catch { return 0; }
        }

    }
}
