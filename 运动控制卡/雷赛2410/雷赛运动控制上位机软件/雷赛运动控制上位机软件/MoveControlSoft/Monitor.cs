using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoveControlSoft
{
    /// <summary>
    /// 监控板卡的IO 坐标 速度的类
    /// </summary>
   
    public class Monitor
    {
        private Main_Frm main_Frm = null;
        private Move moveInstance = null;
  
        public Monitor(Main_Frm main_frm ,Move move)
        { 
            main_Frm= main_frm;
            moveInstance = move;
        }

        //监控IO 坐标 速度 的方法
        public void RunMonitor(object obj)
        {
            //监控 X Y Z 的坐标
            main_Frm.x_point.Text = moveInstance.GetCurPos("X0").ToString() ;
            main_Frm.y_point.Text = moveInstance.GetCurPos("Y1").ToString();
            main_Frm.z_point.Text = moveInstance.GetCurPos("Z2").ToString();

            //监控 X Y Z 的速度
            main_Frm.x_speed.Text = moveInstance.GetCurSpeed("X0").ToString();
            main_Frm.y_speed.Text = moveInstance.GetCurSpeed("Y1").ToString();
            main_Frm.z_speed.Text = moveInstance.GetCurSpeed("Z2").ToString();

            //监控X轴的原点 负限位 正限位
            main_Frm.x_org.State = moveInstance.IsAtHome("X0") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.x_nel.State = moveInstance.IsAtNel("X0") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.x_pel.State = moveInstance.IsAtPel("X0") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;

            //监控Y轴的原点 负限位 正限位
            main_Frm.y_org.State = moveInstance.IsAtHome("Y1") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.y_nel.State = moveInstance.IsAtNel("Y1") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.y_pel.State = moveInstance.IsAtPel("Y1") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;

            //监控Z轴的原点 负限位 正限位
            main_Frm.z_org.State = moveInstance.IsAtHome("Z2") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.z_nel.State = moveInstance.IsAtNel("Z2") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;
            main_Frm.z_pel.State = moveInstance.IsAtPel("Z2") ? Sunny.UI.UILightState.On : Sunny.UI.UILightState.Off;

            //状态显示
            main_Frm.light.State = main_Frm.light.State == Sunny.UI.UILightState.On ? Sunny.UI.UILightState.Off : Sunny.UI.UILightState.On;
        }
    }
}
