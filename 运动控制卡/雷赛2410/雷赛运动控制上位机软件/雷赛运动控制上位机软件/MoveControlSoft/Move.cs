using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;//正则表达式用到的命名空间 Regex
using csDmc2410;
using System.Xml.Linq;
using System.Threading;

namespace MoveControlSoft
{
    /// <summary>
    /// 此类专门用来封装运动函数
    /// </summary>
    public class Move
    {
        //jog运动   点到点运动  回原运动   直线插补  圆弧插补
        //定义了一个轴数组名称
        string[] axisName = new string[3] {"X0","Y1","Z2"};
        Parameter paramter = null;
        double axisPosition = 900.009d;
        uint err = 0;
        public bool isConnect = false;
        public Move(PF pf) 
        {
            //把运动参数注入到paramter这个对象实例里面来
            paramter = pf.Parameter;
            InitizeAllParamter();
        }
        //连接板卡
        public bool Connect()
        {
            ushort card= Dmc2410.d2410_board_init();
            if (card <= 0)
            {
                isConnect = false;
                return false;
            }
            else
            {
                isConnect = true;
                return true;
            }
        }
        //关闭板卡
        public void Close()
        {
            Dmc2410.d2410_board_close();
        }
        private void InitizeAllParamter()
        {
            //初始化所有参数
            foreach (var item in axisName)
            {
                ushort index=FindIndexByName(item);
                //初始化脉冲模式
                Dmc2410.d2410_set_pulse_outmode(index, paramter.PulseMode[index]);
                //初始化回原点逻辑电平
                Dmc2410.d2410_set_HOME_pin_logic(index, (ushort)paramter.HomeLogicLevels[index], 1);
                //初始化回原点模式
                Dmc2410.d2410_config_home_mode(index, (ushort)paramter.HomeModes[index],0);
                //初始化限位电平与制动模式
                Dmc2410.d2410_config_EL_MODE(index, (ushort)paramter.ElLevel[index]);
                //初始化单轴运动速度曲线
                Dmc2410.d2410_set_st_profile(index, paramter.JogLowSpeed[index], paramter.JogHighSpeed[index], paramter.AddTime[index], 
                    paramter.SubTime[index], paramter.STime[index], 0);
                //初始化插补运动速度曲线
                Dmc2410.d2410_set_vector_profile(paramter.InterLowSpeed, paramter.InterHighSpeed, paramter.InterAddTime, paramter.InterSubTime);
            }    
        }
        //把毫米转换成脉冲
        public int MmConvertPulse(string axisname,double mm)
        {
            ushort index = FindIndexByName(axisname);
            double eque = Math.Round(paramter.Pitch[index] / paramter.PulsePer[index], 5);
            return (int)Math.Round(mm / eque, 5);
        }
        //脉冲转换成毫米
        public double PulseConvertMm(string axisname,int pulse)
        {
            ushort index = FindIndexByName(axisname);
            double equivalent = Math.Round((paramter.Pitch[index]) / paramter.PulsePer[index], 5);
            double distance = Math.Round((pulse * equivalent), 5);
            return distance;
        }
        /// <summary>
        /// 毫米每秒转换成脉冲每毫秒_mm速度转换成pulse
        /// <returns></returns>
        public double MmSecConvertPulSec(string axisname,double mm,SpeedUnit su)
        {
            if(su.Equals(SpeedUnit.pulse_s))
            {
                ushort index = FindIndexByName(axisname);
                double equivalent = Math.Round((paramter.Pitch[index]) / paramter.PulsePer[index], 5);
                return Convert.ToDouble(Math.Round((mm) / equivalent, 5));
            }
            else
            {
                ushort index = FindIndexByName(axisname);
                double equivalent = Math.Round((paramter.Pitch[index]) / paramter.PulsePer[index], 5);
                double Rate = Math.Pow(10, 3);
                return Convert.ToDouble(Math.Round((mm) / equivalent/Rate, 5));
            }
        }
        /// <summary>
        /// 脉冲每毫秒转换成毫米每秒_速度转换
        /// <returns></returns>
        public double PulMsecConvertMmSec(string axisname,int pulse,SpeedUnit su)
        {
            if(su.Equals(SpeedUnit.pulse_s))
            {
                ushort index = FindIndexByName(axisname);
                double equivalent = Math.Round((paramter.Pitch[index]) / paramter.PulsePer[index], 5);
                double distance = Math.Round((pulse * equivalent), 5);
                return distance;
            }
            else
            {
                ushort index = FindIndexByName(axisname);
                double equivalent = Math.Round((paramter.Pitch[index]) / paramter.PulsePer[index], 5);
                double Rate = Math.Pow(10, 3);
                double distance = Math.Round((pulse * equivalent*Rate), 5);
                return distance;
            }

        }
        private ushort FindIndexByName(string name)
        {
            //会用到一个正则表达式
            string result=Regex.Match(name, @"\d+").Value;
            if(!string.IsNullOrEmpty(result))//判断某个字符串是否为空
            {
                return ushort.Parse(result);
            }
            else { return 1000; }
        }
        //JOG运动
        public bool JogMove(string axis_name,MoveDir dir)
        {
            ushort index=FindIndexByName(axis_name.ToUpper());//如果是字符小写的，我就转换成大写字符
            err= Dmc2410.d2410_s_vmove(index, (ushort)dir);
            if(err != 0) { return false; }  
            else
            return true;
        }
        //JOG停止
        public bool JogStop(string axis_name,StopMode mode)
        {
            ushort index = FindIndexByName(axis_name.ToUpper());//如果是字符小写的，我就转换成大写字符
            if(mode.Equals(StopMode.立即停止))
            {
               err= Dmc2410.d2410_imd_stop(index);
            }
            else
            {
               err= Dmc2410.d2410_decel_stop(index, 0.01);//停止时间 单位是 S
            }
            if (err != 0) { return false; }
            else
                return true;
        }
        //点到点的运动 也就是说点位运动 有相对定位与绝对定位
        public bool PtoP(string axis_name,double dist, PotionMode pm)
        {
            ushort index = FindIndexByName(axis_name.ToUpper());//如果是字符小写的，我就转换成大写字符
            int pulse=MmConvertPulse(axis_name,dist);
            err=Dmc2410.d2410_s_pmove(index, pulse, (ushort)pm);
            if (err != 0) { return false; }
            else
                return true;
        }
        //3轴直线插补运动
        public void Line3ChaBu(double[]pos,params string[]axis_name)
        {
            //初始化插补运动速度曲线
            Dmc2410.d2410_set_vector_profile(paramter.InterLowSpeed, paramter.InterHighSpeed, paramter.InterAddTime, paramter.InterSubTime);
            int[] temp = new int[pos.Length];
            int loop = 0;
            foreach (var item in pos)
            {
                int pulse = MmConvertPulse(axis_name[loop],item);
                temp[loop] = pulse;
                loop++;
            }
            //接着去调用插补函数
            ushort[] _axis_index=new ushort[axis_name.Length];
            for(int i = 0; i < axis_name.Length; i++)
            {
                _axis_index[i] = FindIndexByName(axis_name[i].ToUpper());
            }
            Dmc2410.d2410_t_line3(_axis_index, temp[0], temp[1], temp[2], (ushort)PotionMode.绝对定位);
            //还需要等待这个函数执行完成
            foreach (var axis in axis_name)
            {

                WaitAxisRunFish(axis);
            }
  
        }

        //急停 需要停止所有轴
        public void EmgSTop()
        {
            Dmc2410.d2410_emg_stop();
        }
        //等待轴运行完成
        public void WaitAxisRunFish(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            ushort fish=(ushort)AxisStatu.停止;
            do
            {
                fish = Dmc2410.d2410_check_done(index);
            }
            while (fish ==(ushort) AxisStatu.运行);
      
        }
        //是否在原点
        public bool IsAtHome(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            ushort sign= Dmc2410.d2410_axis_io_status(index);
            return ((1<<14)&sign)>0?true:false;
        }
        //是否在正限位
        public bool IsAtPel(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            ushort sign = Dmc2410.d2410_axis_io_status(index);
            return ((1 << 12) & sign) > 0 ? true : false;
        }
        //是否在负限位
        public bool IsAtNel(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            ushort sign = Dmc2410.d2410_axis_io_status(index);
            return ((1 << 13) & sign) > 0 ? true : false;
        }
        //是否在报警
        public bool IsAtAlarm(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            ushort sign = Dmc2410.d2410_axis_io_status(index);
            return ((1 << 11) & sign) > 0 ? true : false;
        }
        //获取当前指令坐标 需要将脉冲转换成毫米
        public double GetCurPos(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            int pulse=Dmc2410.d2410_get_position(index);//25000
            return PulseConvertMm(axisname, pulse);//25mm
        }
        //返回当前速度
        public double GetCurSpeed(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToUpper());//如果是字符小写的，我就转换成大写字符
            double speed=  Dmc2410.d2410_read_current_speed(index);

            return PulMsecConvertMmSec(axisname, (int)speed, SpeedUnit.pulse_s);
        }

        public bool Home(string axisname)
        {
            ushort index = FindIndexByName(axisname.ToLower());
            HomeDir hd =(HomeDir) paramter.HomeModes[index];
            if(hd==HomeDir.负方向回原点)
            {            
                if(IsAtHome(axisname))//如果在原点位置
                {
                    PtoP(axisname, 10, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if(IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else if(IsAtPel(axisname))//是否在正限位
                {
                    PtoP(axisname, -10, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else if (IsAtNel(axisname))//是否在负限位
                {
                    PtoP(axisname, 100, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else
                {
                    //有两种情况 
                    //在原点和正限位之间  原点和负限位之间
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if(IsAtNel(axisname))//如果在负限位
                    {
                        PtoP(axisname, 100, PotionMode.相对定位);
                        WaitAxisRunFish(axisname);//等待轴的完成
                        Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                        WaitAxisRunFish(axisname);//等待轴的完成
                        if (IsAtHome(axisname))
                        {
                            goto home;
                        }
                    }
                    else 
                    {
                        goto home;
                    }
                }
            }
            else//正方向回原
            {
                if (IsAtHome(axisname))//如果在原点位置
                {
                    PtoP(axisname, -10, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else if (IsAtPel(axisname))//是否在正限位
                {
                    PtoP(axisname, -100, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else if (IsAtNel(axisname))//是否在负限位
                {
                    PtoP(axisname, 100, PotionMode.相对定位);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtHome(axisname))
                    {
                        goto home;
                    }
                }
                else
                {
                    //有两种情况 
                    //在原点和正限位之间  原点和负限位之间
                    Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                    WaitAxisRunFish(axisname);//等待轴的完成
                    if (IsAtPel(axisname))//如果在负限位
                    {
                        PtoP(axisname, -100, PotionMode.相对定位);
                        WaitAxisRunFish(axisname);//等待轴的完成
                        Dmc2410.d2410_home_move(index, (ushort)paramter.HomeModes[index], (ushort)paramter.Mode[index]);
                        WaitAxisRunFish(axisname);//等待轴的完成
                        if (IsAtHome(axisname))
                        {
                            goto home;
                        }
                    }
                    else
                    {
                        goto home;
                    }
                }

            }

        home:
            Thread.Sleep(100);
            Dmc2410.d2410_set_position(index, 0);
            return true;
        }
    }
}
