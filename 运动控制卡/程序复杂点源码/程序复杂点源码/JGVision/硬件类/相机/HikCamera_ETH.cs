using HalconDotNet;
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
    /// 海康相机类
    /// </summary>
    [XmlRoot("HikCamera_ETH")]
    [Serializable]
    public class HikCamera_ETH:Camera
    {

        public HikCamera_ETH(CameraParamet cp) :base(cp)
        {

        }
    
        public override void SetCameraParameter(CameraParameter camera_parameter, double value)
        {
            if (camera_parameter.Equals(CameraParameter.Exposure))
            {
                //设置相机曝光时间
                H.SetFramegrabberParam(cameraHandle, "ExposureAuto", "Off");
                H.SetFramegrabberParam(cameraHandle, "ExposureTime", value);

            }
            else if (camera_parameter.Equals(CameraParameter.Gain))
            {
                H.SetFramegrabberParam(cameraHandle, "GainAuto", "Off");
                //设置相机增益
                H.SetFramegrabberParam(cameraHandle, "Gain", (int)value);
            }
        }
        /// <summary>
        /// 获取相机的
        /// </summary>
        /// <param name="camera_parameter_range"></param>
        /// <returns></returns>
        public override  double[] GetCamerParameterRange(CameraParameter camera_parameter_range)
        {
            if (camera_parameter_range.Equals(CameraParameter.Exposure))
            {
                H.GetFramegrabberParam(cameraHandle, "ExposureTime_range", out HTuple value);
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
            else if (camera_parameter_range.Equals(CameraParameter.Gain))
            {

                H.GetFramegrabberParam(cameraHandle, "Gain_range", out HTuple value);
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
        public override  void SetCameraAcquisitionMode(AcquisitionMode acq_mode)
        {
            try
            {
                if (acq_mode.Equals(AcquisitionMode.Continue))
                {
                    // HOperatorSet.SetFramegrabberParam(cameraHandle, "HeartBeatTimeout", 1000);//不要用海康的第三方接口MVsion 因为不支持回调
                    H.SetFramegrabberParam(cameraHandle, "grab_timeout", -1);//永不超时
                    H.SetFramegrabberParam(cameraHandle, "TriggerMode", "Off");
                    // HOperatorSet.SetFramegrabberParam(cameraHandle, "AcquisitionMode", "Continuous");
                }
                else if (acq_mode.Equals(AcquisitionMode.SoftTrigger))
                {
           
                    //HOperatorSet.GetFramegrabberParam(cameraHandle, "param_names", out HTuple para); 
                    //HOperatorSet.SetFramegrabberParam(cameraHandle, "HeartbeatTimeout", 3000);

                    H.SetFramegrabberParam(cameraHandle, "grab_timeout", -1);//永不超时
                                                                             //设置相机触发模式要打开
                    H.SetFramegrabberParam(cameraHandle, "TriggerMode", "On");
                    //设置相机为软触发模式 'SingleFrame'
                    H.SetFramegrabberParam(cameraHandle, "TriggerSource", "Software");
                }
                else if (acq_mode.Equals(AcquisitionMode.HardTrigger))
                {
                    H.SetFramegrabberParam(cameraHandle, "grab_timeout", -1);//永不超时
                    H.SetFramegrabberParam(cameraHandle, "TriggerMode", "On");
                    H.SetFramegrabberParam(cameraHandle, "TriggerSource", "Line0");//外部触发线路要接到Line0触发线上
                    H.SetFramegrabberParam(cameraHandle, "ExposureAuto", "Off");//自动曝光要关掉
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
                    H.GetFramegrabberParam(cameraHandle, "ExposureTime", out value);
                }
                else if (camera_parameter.Equals(CameraParameter.Gain))
                {
                    H.GetFramegrabberParam(cameraHandle, "Gain", out value);

                }
                return value;
            }
            catch { return 0; }
        }

    }
}
