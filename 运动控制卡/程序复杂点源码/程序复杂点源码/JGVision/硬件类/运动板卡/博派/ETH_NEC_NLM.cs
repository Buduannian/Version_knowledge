using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using MultiCardCLR;
using MultiCardCS;
using HAND = System.UInt16;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using Newtonsoft.Json.Linq;
using Microsoft.Office.Interop.Excel;
using static MultiCardCS.MultiCardCS;
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using Sunny.UI;
using System.Xml.Schema;
using Sunny.UI.Win32;
using NLog;
using HalconDotNet;
using System.Xml.Linq;


namespace JGVision.硬件类.运动板卡.博派
{
    /// <summary>
    /// 博派四轴与8轴以太网控制器
    /// </summary>
    public class ETH_NEC_NLM:MotorBase
    {
        MultiCardCLR.MultiCardCLR multiCard = new MultiCardCLR.MultiCardCLR();//这是一个辅助类 不用此类
        MultiCardCS.MultiCardCS multiCardCS= new MultiCardCS.MultiCardCS();//博派自带的c#例程是用的此类 做项目一定要用此类
        ETH_NEC_NLM_CommonParameter commPara = null;
        short cardNum;//卡运动编号
        public ETH_NEC_NLM(int cardindex):base (cardindex) 
        {
            commPara= GetMotorParaInstance<ETH_NEC_NLM_CommonParameter>(cardindex);
            cardNum = (short)commPara.CardMotorNum;
            
        }
        private ETH_NEC_NLM_AxisParameter GetAxisPara(string axis_name)
        {
         
           return GetMotorParaInstance<ETH_NEC_NLM_AxisParameter>(cardIndex,axis_name);
            
        }
        public override bool IsConnect()
        {
            if (IsConnected) return true;
            else return false;
        }
        /// <summary>
        /// 初始化轴所有参数
        /// </summary>
        public override void InitializeAxisParas()
        {
            string[]axis = GetAxisNames<ETH_NEC_NLM_AxisParameter>(cardIndex);//获取轴的数量
            short bit = 0;
            short bit1 = 0;
            short bit2 = 0;
            int loop = -1;
            int ret = 0;
            int pulse_dir = 0;
            int enc_dir = 0;
            for(int i = 0;i < axis.Length; i++)
            {
                short index = (short)FindIndexByAxisName(axis[i]);
                var axis_p = GetAxisPara(axis[i]);
             
                if(axis_p.PulseReversed==1)
                {
                    pulse_dir +=(int) Math.Pow(2, index - 1);
                }
                if (axis_p.EncReversed == 1)
                {
                    enc_dir += (int)Math.Pow(2, index - 1);
                }
                //设置轴使能
                ret += multiCardCS.GA_AxisOn(index);

                // 设置轴平滑停止减速度和急停减速度
                ret+=multiCardCS.GA_SetStopDec(index, 0.1, 1);
                            
               //正负限位是否映射到输入端口
               if (axis_p.NelMapInputNum!=-1)
                {
                    // 映射轴的硬限位输入  第3个参数为0=主板 IO扩展卡依次为1，2，3，4，5，6..
                   ret+= multiCardCS.GA_SetHardLimN(index, 1, 0, axis_p.NelMapInputNum); // 将IO[X0]映射为X轴的负硬限位
            
                }
                if (axis_p.PelMapInputputNum != -1)
                {
                    // 映射轴的硬限位输入  第3个参数为0=主板 IO扩展卡依次为1，2，3，4，5，6..
                   ret+= multiCardCS.GA_SetHardLimP(index, 1, 0, axis_p.PelMapInputputNum); // 将IO[X1]映射为X轴的正硬限位
                }
                //设置硬限位有效还是无效
                if (axis_p.PelLimitActivate)//正限位激活
                {
                   ret+= multiCardCS.GA_LmtsOn(index, 0);//0：需要将该轴的正限位有效
                    // 设置硬正负限位的逻辑电平 1:低电平触发 0:高电平触发
                    loop++;
                    bit += (short)Math.Pow(2, loop);          
                }
                else
                {
                   ret+= multiCardCS.GA_LmtsOff(index, 0);//0：需要将该轴的正限位无效
                }
                if (axis_p.NelLimitActivate)//负限位激活
                {
                   ret+= multiCardCS.GA_LmtsOn(index, 1);//1：需要将该轴的负限位有效
                    //设置硬正负限位的逻辑电平
                    loop++;
                    bit += (short)Math.Pow(2,loop);
                }
                else
                {
                   ret+= multiCardCS.GA_LmtsOff(index, 1);//1：需要将该轴的负限位无
                }

                //设置软限位有效还是无效
                int IPos = MmConvertPulse(axis_p.SoftPositiveLimit, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                int INeg = MmConvertPulse(axis_p.SoftNegtiveLimit, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                if (axis_p.SoftPositiveActivate )
                {
                   ret+= multiCardCS.GA_SetSoftLimit(index, IPos, INeg);//(单位脉冲)
                }
                else if (axis_p.SoftNegativeActivate)
                {
                   ret+= multiCardCS.GA_SetSoftLimit(index, IPos, INeg);//(单位脉冲)
                   
                }
         
                //设置是否接收驱动器报警信号
                if(axis_p.DriverAlarmActivate)
                {
                   ret+= multiCardCS.GA_AlarmOn(index);
                    if (axis_p.DriverAlmLevel ==Level.Low_active) //1低电平
                    {
                        bit1 += (short)Math.Pow(2, index - 1);
                   
                    }           
                }
                else
                {
                    multiCardCS.GA_AlarmOff(index);
                }
                //设置回原点参数
                MultiCardCS.MultiCardCS.TAxisHomePrm AxisHomePrm;
                AxisHomePrm.nHomeMode = (short)axis_p.HomeMode;
                AxisHomePrm.nHomeDir = (short)axis_p.HomeDIR;
                AxisHomePrm.lOffset = MmConvertPulse(axis_p.HomeOffset, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                AxisHomePrm.dHomeRapidVel = MmPerSConvertPulsePerMS(axis_p.HomeFastSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                AxisHomePrm.dHomeLocatVel = MmPerSConvertPulsePerMS(axis_p.HomePositionSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                AxisHomePrm.dHomeIndexVel = MmPerSConvertPulsePerMS(axis_p.HomeIndexSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                AxisHomePrm.dHomeAcc = MmPer2PowerSConvertPulsePer2PowerMS(axis_p.HomeAddSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

                AxisHomePrm.nDelayTimeBeforeZero = 0; //等待多少时间后清零 也就是等待多少时间电机停稳
                AxisHomePrm.ulHomeBackDis = MmConvertPulse(axis_p.StopOrgBackDistance,axis_p.ScrewPitch,axis_p.MotorRevolutionPulses);//回零时，第一次碰到零位后的回退距离
                AxisHomePrm.ulHomeIndexDis = 0; //找Index最大距离
                AxisHomePrm.ulHomeMaxDis = MmConvertPulse(axis_p.HomeMaxSearchDis,axis_p.ScrewPitch,axis_p.MotorRevolutionPulses);//回零最大寻找范围，单位脉冲

                ret += multiCardCS.GA_HomeSetPrm(index, ref AxisHomePrm);

                //回原点电平 --1221待测试，暂认为默认出厂低电平原点
                //sense：按位表示各数量输入的电平逻辑，从 bit0~bit7，分别对应轴1 - 8
                //0：HOME电平不取反
                //1：HOME电平取反
                if (axis_p.OriginLevel == Level.High_active)
                {
                    bit2 += (short)Math.Pow(2,index - 1);
                }

            }
            //设置限位触发电平
            ret += multiCardCS.GA_LmtSns(0);//63
            //设置驱动器报警触发电平
            //multiCardCS.GA_AlarmSns(bit1);
            //sense：按位表示各数量HOME输入的电平逻辑，0=电平不取反 1=电平取反
            ret+=multiCardCS.GA_HomeSns(bit2);
            //脉冲方向设置
            ret += multiCardCS.GA_StepSns(pulse_dir);
            //编码器方向设置
            ret += multiCardCS.GA_EncSns(enc_dir);
            //创建3维坐标系
            Create3CoordSys();


        }
        public override bool HomeStop(string axis_name)
        {
            int ret = 0;
            short nstatus = 0;
            short index = (short)FindIndexByAxisName(axis_name);
            ret=multiCardCS.GA_HomeStop(index);
            stop = true;
            ret+=multiCardCS.GA_HomeGetSts(index, ref nstatus);
            if (nstatus == 2) return true;
            else return false;

        }
        //创建3维坐标系
        void Create3CoordSys()
        {
            string[] axis = GetAxisNames<ETH_NEC_NLM_AxisParameter>(cardIndex);//获取轴的数量
            int ret = 0;
            //设置插补坐标系      
            //-------建立坐标系1--三维-----------------

            //坐标系参数初始化
            MultiCardCS.MultiCardCS.TCrdPrm crdPrm;

            //设置坐标系最小匀速时间为0
            crdPrm.evenTime = (short)commPara.EvenTime;

            //设置坐标系维数为3
            crdPrm.dimension = 3;

            //设置坐标系规划对应轴通道，X对应轴1，Y对应轴2，Z对应轴3
            crdPrm.profile = new short[32];
            crdPrm.originPos = new int[32];
            //设置坐标系原点
            //设置原点坐标值标志,0:默认当前规划位置为原点位置;1:用户指定原点位置
            crdPrm.setOriginFlag = 1;
            for (int i = 0; i < axis.Length; i++)
            {
                short x_index = (short)FindAxisNumberByName(axis[i]);
                crdPrm.profile[i] = x_index;
                crdPrm.originPos[i] = 0;
            }
            //设置坐标系最大加速度为0.2脉冲/毫秒^2
            //crdPrm.synAccMax = MmPer2PowerSConvertPulsePer2PowerMS(commPara.CoordSysMaxAddSpeed,1,1);
            crdPrm.synAccMax = 2;
            //设置坐标系最大速度为100脉冲/毫秒
            //crdPrm.synVelMax = MmPerSConvertPulsePerMS(commPara.CoordSysMaxSpeed,1,1);
            crdPrm.synVelMax = 1000;
            //设置坐标系参数，建立坐标系
            ret += multiCardCS.GA_SetCrdPrm(cardNum, ref crdPrm);
        }
        public override bool ConnectCard()
        {
            multiCardCS.GA_StartDebugLog(1);
            int res = multiCardCS.GA_Open(cardNum, commPara.PcIp, (ushort)commPara.PcPort, commPara.CardIp, (ushort)commPara.CardPort);
            if (res == 0)
            {
                IsConnected = true;
                InitializeAxisParas();
                return true;
            }
            else
            {
                return false;
            }         
        }
        public override bool DisconnectCard()
        {
            int res = multiCardCS.GA_Close();
            if (res == 0)
            {
                IsConnected = false;
                return true;
            }
            else
            {
                IsConnected = true;
                return false;
            }

        }
        public override bool ResetCard()
        {
            int ret=multiCardCS.GA_Reset();
            if (ret == 0) return true;
            else
            return true;
        }
        public override void EmergencyStop()
        {
            //MC_Stop停止一个或多个轴的规划运动，停止坐标系运动
            stop = true;
            multiCardCS.GA_Stop(0XFFFFF, 0XFFFFF);//停止所有轴
            Thread.Sleep(1000);
            stop = false;
        }
        public override bool JogMotion(string axis_name, MotionDir dir, double speedper)
        {
            int ret = 0;
            short index = (short)FindIndexByAxisName(axis_name);
            var axis_p = GetAxisPara(axis_name);
            
            MultiCardCS.MultiCardCS.TJogPrm m_jogprm;
            //加速度，单位：脉冲/毫秒/毫秒
            m_jogprm.dAcc = MmPer2PowerSConvertPulsePer2PowerMS(axis_p.JogAddSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

            ////减速度，单位：脉冲/毫秒/毫秒
            m_jogprm.dDec = MmPer2PowerSConvertPulsePer2PowerMS(axis_p.JogSubSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

            //平滑时间(需要设置为0)
            m_jogprm.dSmooth = 0;
         
            //设置为速度模式（通常设置一次即可，不是每次必须）
            ret += multiCardCS.GA_PrfJog(index);

        
            //设置运动参数
            ret += multiCardCS.GA_SetJogPrm(index, ref m_jogprm);
            //速度转换
            double speed = MmPerSConvertPulsePerMS(axis_p.JogSpeed * speedper, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
  
            speed = dir == MotionDir.Positive ? speed : -speed;

            //设置速度 vel
            //设置目标速度，单位是“脉冲 / 毫秒”
            ret+= multiCardCS.GA_SetVel(index, speed);

            //启动运动
            ret+= multiCardCS.GA_Update(0X0001 << (index - 1));
            if(ret==0)
            {
                return true;
            }
            else
            {
                return false;
            }
           
        }
        public override bool JogStopMotion(string axis_name, BrakeMode bm = BrakeMode.Decelstop)
        {
            short index = (short)FindAxisNumberByName(axis_name);
            int ret= multiCardCS.GA_Stop(0X0001 << (index - 1), 1);
            if(ret==0) { return true; }
            else { return false; }
        }
        public override bool ResetAllAlarm()
        {
            int ret= multiCardCS.GA_ClrSts(1, 8);
            if (ret == 0) { return true; }
            else { return false; }
        }
        public override bool PtPMotion(string axis_name, double distance, PositionMode p, double speedper = 1)
        {
            int target_pulse = 0;
            int clock = 0;
            double dprfpos=0;
            short index = (short)FindAxisNumberByName(axis_name);
            var axis_p = GetAxisPara(axis_name);
            int ret = 0;
            MultiCardCS.MultiCardCS.TTrapPrm m_TrapPrm;

            //加速度，单位：脉冲/毫秒/毫秒
            m_TrapPrm.acc = MmPer2PowerSConvertPulsePer2PowerMS(axis_p.PtPAddSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

            //减速度，单位：脉冲/毫秒/毫秒
            m_TrapPrm.dec = MmPer2PowerSConvertPulsePer2PowerMS(axis_p.PtPSubSpeed, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

            //平滑时间(需要设置为0)
            m_TrapPrm.smoothTime = 0;
            //m_TrapPrm.smoothTime = (short)axis.AutoSmoothTime;

            //启动速度(需要设置为0)
            m_TrapPrm.velStart = 0;

            //使能轴（通常设置一次即可，不是每次必须）
            ret+= multiCardCS.GA_AxisOn(index);
            //设置为点位模式（通常设置一次即可，不是每次必须）
            ret+= multiCardCS.GA_PrfTrap(index);


            //设置点位运动参数
            ret += multiCardCS.GA_SetTrapPrm(index, ref m_TrapPrm);

            double speed = MmPerSConvertPulsePerMS(axis_p.PtPSpeed* speedper, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);

            //设置点位运动速度
            //vel
            //设置目标速度，单位是“脉冲 / 毫秒”
            ret += multiCardCS.GA_SetVel(index, speed);

            //获取当前规划位置（脉冲位置）
            ret += multiCardCS.GA_GetPrfPos(index, ref dprfpos, 1, ref  clock);

            if (p == PositionMode.Rela_Location)//移动相对位置
            {
                target_pulse = (int)(dprfpos + MmConvertPulse(distance, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses));
            }
            else if (p == PositionMode.Abs_Location) //移动绝对位置
            {
                target_pulse = MmConvertPulse(distance, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
            }
            //设置目标位置
            ret+= multiCardCS.GA_SetPos(index, target_pulse);

            //启动运动
            ret+= multiCardCS.GA_Update(0X0001 << (index - 1));
            WaitMotorRunFish(axis_name);
            if (ret == 0) return true;
            else return false;
            
        }
        public override bool IsAlarm(string axis_name)
        {
            int value1 = 0;
            multiCardCS.GA_GetDiRaw(MultiCardCS.MultiCardCS.MC_ALARM, ref value1);
            HAND index = (ushort)FindIndexByAxisName(axis_name);
            int value = (int)Math.Pow(index - 1, 2);
            if ((value & value1) == 0)
                return false;
            else return true;
        }
        public override bool IsHome(string axis_name)
        {
            int value1 = 0;
            multiCardCS.GA_GetDiRaw(MultiCardCS.MultiCardCS.MC_HOME, ref value1);
            HAND index = (ushort)FindIndexByAxisName(axis_name);
            int value = (int)Math.Pow(2, index-1);
            if ((value & value1) == 0)
                return false;
            else return true;
        }
        public override bool IsNel(string axis_name)
        {
            int value1 = 0;
            multiCardCS.GA_GetDiRaw(MultiCardCS.MultiCardCS.MC_LIMIT_NEGATIVE, ref value1);
            HAND index = (ushort)FindIndexByAxisName(axis_name);
            int value = (int)Math.Pow(2 , index-1);
            if ((value & value1) == 0)
                return false;
            else return true;
        }
        public override bool IsPel(string axis_name)
        {
            int value1 = 0;
            multiCardCS.GA_GetDiRaw(MultiCardCS.MultiCardCS.MC_LIMIT_POSITIVE, ref value1);
            HAND index = (ushort)FindIndexByAxisName(axis_name);
            int value = (int)Math.Pow(2, index-1);
            if ((value & value1) == 0)
                return false;
            else return true;
        }
        public override bool LineInterpolation(string[] axis_name, List<Point5D> points,bool iswait=false)
        {
            int ret = 0;
            int segnum = 0;
            short fifoindex = 0;//缓存区区间段 默认为0
            double daoc = 0;
            double perpuls = 0;
            Create3CoordSys();
            //清空数据缓存区
            ret = multiCardCS.GA_CrdClear(cardNum, 0);
            axis_name= axis_name.OrderBy(x=>x).ToArray();
            if (axis_name.Length==2)//两轴直线插补
            {
                axis_name.ForEach(x =>
                {
                    var axis = GetAxisPara(x);
                    daoc += axis.ScrewPitch;
                    perpuls += axis.MotorRevolutionPulses;
              

                });
                daoc = daoc / 2;
                perpuls = perpuls / 2;
                points.ForEach(p =>
                {
                    double daoc1 = GetAxisPara(axis_name.First()).ScrewPitch;
                    double perpuls1 = GetAxisPara(axis_name.First()).MotorRevolutionPulses;
                    double daoc2 = GetAxisPara(axis_name.Skip(1).First()).ScrewPitch;
                    double perpuls2 = GetAxisPara(axis_name.Skip(1).First()).MotorRevolutionPulses;
                    double xpos = MmConvertPulse(p.X,daoc1,perpuls1);
                    double ypos = MmConvertPulse(p.Y, daoc2, perpuls2);
                    double vel = MmPerSConvertPulsePerMS(commPara.InterpllateVel, daoc, perpuls);
                    double avel = MmPerSConvertPulsePerMS(commPara.InterpolateAccVel, daoc, perpuls);
                    double evel = MmPerSConvertPulsePerMS(commPara.InterpolateEndSpeed, daoc, perpuls);
                    ret += multiCardCS.GA_LnXY(cardNum, (int)xpos, (int)ypos, vel, avel, evel, fifoindex, segnum);
                    segnum++;
                });
          
            }
            else if(axis_name.Length==3)
            {
                axis_name.ForEach(x =>
                {
                   var axis= GetAxisPara(x);
                    daoc += axis.ScrewPitch;
                    perpuls += axis.MotorRevolutionPulses;
                });
                daoc = daoc / 3;
                perpuls = perpuls / 3;
                points.ForEach(p =>
                {
                    double daoc1 = GetAxisPara(axis_name.First()).ScrewPitch;
                    double perpuls1 = GetAxisPara(axis_name.First()).MotorRevolutionPulses;
                    double daoc2 = GetAxisPara(axis_name.Skip(1).First()).ScrewPitch;
                    double perpuls2 = GetAxisPara(axis_name.Skip(1).First()).MotorRevolutionPulses;
                    double daoc3 = GetAxisPara(axis_name.Skip(2).First()).ScrewPitch;
                    double perpuls3 = GetAxisPara(axis_name.Skip(2).First()).MotorRevolutionPulses;
                    double xpos= MmConvertPulse(p.X, daoc1, perpuls1);
                    double ypos=MmConvertPulse(p.Y,daoc2, perpuls2);
                    double zpos = MmConvertPulse(p.Z, daoc3, perpuls3);
                    double vel= MmPerSConvertPulsePerMS(commPara.InterpllateVel, daoc, perpuls);
                    double avel = MmPerSConvertPulsePerMS(commPara.InterpolateAccVel, daoc, perpuls);
                    double evel = MmPerSConvertPulsePerMS(commPara.InterpolateEndSpeed, daoc, perpuls);
                    ret += multiCardCS.GA_LnXYZ(cardNum, (int)xpos, (int)ypos, (int)zpos, vel, avel, evel, fifoindex, segnum);
                    segnum++;
                });

            }
            //将数据全部压入板卡
            ret += multiCardCS.GA_CrdData(cardNum, 0, 0);
            //启动插补
            ret += multiCardCS.GA_CrdStart(cardNum, 0);
            bool ret1 = false;
            ret1= WaitCoordRunFinish(iswait);     
            if (ret1 == true) return true;
            else return false;
        }
        /// <summary>
        /// 等待坐标系完成 可等待
        /// </summary>
        /// <returns></returns>
        private bool WaitCoordRunFinish(bool iswait)
        {
            int ret = 0;
            short prun = 0;
            int seg = 0;
            short fifoinfo = 0;
            if(iswait)
            {
                do
                {
                    ret = multiCardCS.GA_CrdStatus(cardNum, ref prun, ref seg, fifoinfo);
                    Thread.Sleep(1);
                    if (stop) return false;
                }
                while ((prun& CRDSYS_STATUS_FIFO_FINISH_0) != CRDSYS_STATUS_FIFO_FINISH_0);
                return true;
            }
            else
            {
                ret = multiCardCS.GA_CrdStatus(cardNum, ref prun, ref seg, fifoinfo);
                if ((prun & CRDSYS_STATUS_FIFO_FINISH_0) == CRDSYS_STATUS_FIFO_FINISH_0) { return true; }
                else return false;
            }
        }
        public override bool ArcInterpolation(string[] axis_name, List<Point5D>  points, ArcDiretion arc_dir,bool iswait=false)//只支持2个轴圆弧插补
        {
            int ret = 0;
            int segnum = 0;
            short fifoindex = 0;//缓存区区间段 默认为0
            double daoc = 0;
            double perpuls = 0;
            Create3CoordSys();
            //清空数据缓存区
            ret = multiCardCS.GA_CrdClear(cardNum, 0);
            if (axis_name.Length == 2)//两轴直线插补
            {
                axis_name.ForEach(x =>
                {
                    var axis = GetAxisPara(x);
                    daoc += axis.ScrewPitch;
                    perpuls += axis.MotorRevolutionPulses;
                });
                daoc = daoc / 2;
                perpuls = perpuls / 2;

                var xy= new MathlAlgorithm().CalculateCircleCenter(points[0].X, points[0].Y, points[1].X, points[1].Y, points[2].X, points[2].Y);
                double daoc1 = GetAxisPara(axis_name.First()).ScrewPitch;
                double perpuls1 = GetAxisPara(axis_name.First()).MotorRevolutionPulses;
                double daoc2 = GetAxisPara(axis_name.Skip(1).First()).ScrewPitch;
                double perpuls2 = GetAxisPara(axis_name.Skip(1).First()).MotorRevolutionPulses;
                double onepointx = MmConvertPulse(points[0].X,daoc1,perpuls1);
                double onepointy = MmConvertPulse(points[0].Y, daoc2, perpuls2);
                double centx = MmConvertPulse(xy.x, daoc1, perpuls1);
                double centy = MmConvertPulse(xy.y, daoc2, perpuls2);
                //通过3点拟合中一个圆的中心点坐标

                double vel = MmPerSConvertPulsePerMS(commPara.InterpllateVel, daoc, perpuls);
                double avel = MmPerSConvertPulsePerMS(commPara.InterpolateAccVel, daoc, perpuls);
                double evel = MmPerSConvertPulsePerMS(commPara.InterpolateEndSpeed, daoc, perpuls);
                //0为顺时针 1为逆时针
                ret += multiCardCS.GA_ArcXYC(cardNum, (int)onepointx, (int)onepointy,centx , centy, (short)arc_dir, vel, avel, evel, fifoindex, segnum);
                //将数据全部压入板卡
                ret += multiCardCS.GA_CrdData(cardNum, 0, 0);
                //启动插补
                ret += multiCardCS.GA_CrdStart(1, 0);
            }
            bool ret1 = false;
            ret1 = WaitCoordRunFinish(iswait);
            if (ret1 == true) return true;
            else return false;
        }
        public override bool Home(string axis_name)
        {
            /*short nHomeMode;              //1--HOME回原点	2--HOME加Index回原点	
           short   nHomeDir;               //回零方向，1-正向回零，0-负向回零
           long    lOffset;                //回零偏移，回到零位后再走一个Offset作为零位
           double  dHomeRapidVel;          //回零快移速度，单位：Pluse/ms
           double  dHomeLocatVel;          //回零定位速度，单位：Pluse/ms
           double  dHomeIndexVel;          //回零寻找INDEX速度，单位：Pluse/ms
           double  dHomeAcc;               //回零使用的加速度
           long    ulHomeIndexDis;         //找Index最大距离
           long    ulHomeBackDis;          //回零时，第一次碰到零位后的回退距离
           short   nDelayTimeBeforeZero;   //位置清零前，延时时间，单位ms
           long    ulHomeMaxDis;           //回零最大寻找范围，单位脉冲*/
            stop = false;
            int ret = 0;
            short index = (short)FindAxisNumberByName(axis_name);
            var axis_p = GetAxisPara(axis_name);
            multiCardCS.GA_HomeStop(index);

            if (axis_p.HomeDIR == HomeDir.Negative)//回原方向
            {
                if (IsHome(axis_name))//在原点上就往正方向运动一点，再重新回原
                {
                    PtPMotion(axis_name, axis_p.StopOrgBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    goto end;
                }
            nel: if (IsNel(axis_name))//在负限位上
                {
                    PtPMotion(axis_name, axis_p.StopLimitBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    goto end;
                }
                if (IsPel(axis_name))
                {
                    //在正限位上 控制器会往回点回归的方向运行 直到找到原点
                    goto end;
                }
                else
                {
                    PtPMotion(axis_name, -axis_p.StopLimitBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    if (IsNel(axis_name))
                    {
                        goto nel;
                    }

                }
            end:
                ret = multiCardCS.GA_HomeStart(index); //启动轴回零
                bool ret2 = WaitHomeStsFish(axis_name);
                if (ret2 && ret == 0)
                {
                    goto fish;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (IsHome(axis_name))//在原点上就往正方向运动一点，再重新回原
                {
                    PtPMotion(axis_name, -axis_p.StopOrgBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    goto end;
                }
            pel: if (IsPel(axis_name))//在负限位上
                {
                    PtPMotion(axis_name, -axis_p.StopLimitBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    goto end;
                }
                if (IsNel(axis_name))
                {
                    //在负限位上 控制器会往回点回归的方向运行 直到找到原点
                    goto end;
                }
                else
                {
                    PtPMotion(axis_name, axis_p.StopLimitBackDistance, PositionMode.Rela_Location, 0.5);
                    WaitMotorRunFish(axis_name);
                    if (IsPel(axis_name))
                    {
                        goto pel;
                    }
                }
            end:
                ret = multiCardCS.GA_HomeStart(index); //启动轴回零
                bool ret2 = WaitHomeStsFish(axis_name);
                if (ret2 && ret == 0)
                {
                    goto fish;
                }
                else
                {
                    return false;
                }
            }
        fish:
            ZeroInsPos(axis_name);
            return true;
        }
        public override bool MotorIsRealFish(string axis_name,double set_pos, bool is_wait = true, int outtime = 10)
        {
            int axisstatus = 0;
            int clock = 0;
            int pclock = 0;
            short index = (short)FindAxisNumberByName(axis_name);
            double prf_pos = 0;//规划位置
            double mprfp = 0;
            var axis_p = GetAxisPara(axis_name);
            if (is_wait)
            {
                Stopwatch sw = new Stopwatch();
                sw.Restart();
                do
                {
                    multiCardCS.GA_GetSts(index, ref axisstatus, 1, ref clock);
                    multiCardCS.GA_GetPrfPos(index, ref prf_pos, 1, ref pclock);
                    mprfp = MmConvertPulse(set_pos, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                    var bovertm = sw.ElapsedMilliseconds > outtime * 1000;
                    if (bovertm)
                    {
                        sw.Stop();
                        return false;
                    }
                }
                while ((axisstatus & MultiCardCS.MultiCardCS.AXIS_STATUS_ARRIVE) == 0&&(Math.Abs(set_pos- mprfp)>5d));
                sw.Stop();
                return true;
            }
            else
            {
                multiCardCS.GA_GetSts(index, ref axisstatus, 1, ref clock);
                multiCardCS.GA_GetPrfPos(index, ref prf_pos,1,ref pclock);
                mprfp = MmConvertPulse(set_pos, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
                if((axisstatus&MultiCardCS.MultiCardCS.AXIS_STATUS_ARRIVE)!=0&&(Math.Abs(set_pos- mprfp) <=5d))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }     
        }
        /// <summary>
        /// 电机是否运行到位
        /// </summary>
        /// <param name="axis_name"></param>
        /// <returns></returns>
        private bool WaitMotorRunFish(string axis_name,int outtime=10)
        {
            int axisstatus = 0;
            int clock = 0;
            short index = (short)FindAxisNumberByName(axis_name);
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            do
            {
                multiCardCS.GA_GetSts(index, ref axisstatus, 1, ref clock);
                var bovertm = sw.ElapsedMilliseconds > outtime * 1000;
                if (bovertm)
                {
                    sw.Stop();
                    return false;
                }
                if (stop) { EmergencyStop(); return false; }
            }
            while ((axisstatus & MultiCardCS.MultiCardCS.AXIS_STATUS_ARRIVE) ==0);
            sw.Stop();
            return true;
        }
        /// <summary>
        /// 等待板卡系统状态回零成功
        /// </summary>
        /// <param name="axisname">轴名称</param>
        /// <param name="outTime">超时时间S</param>
        ///0：尚未回零 
        ///1：回零中
        ///2：回零成功
        private  bool WaitHomeStsFish(string axisname, int outtime = 10)
        {
            short nStatus = 0;
            short nAxisNum = (short)FindAxisNumberByName(axisname);
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            do
            {
                multiCardCS.GA_HomeGetSts(nAxisNum, ref nStatus);
                var bovertm =sw.ElapsedMilliseconds > outtime * 1000;
                if (bovertm)
                {
                    sw.Stop();
                    return false;
                }
                if (stop) { EmergencyStop(); return false; }
            }
            while (nStatus != 2);
            sw.Stop();
            return true;
        }
        public override double GetCurrentEncPos(string axis_name)
        {
            throw new NotImplementedException();
        }
        public override double GetCurrentInsPos(string axis_name)
        {
            short index = (short)FindAxisNumberByName(axis_name);
            double daxispos = 0;
            int clock = 0;
            var axis_p = GetAxisPara(axis_name);
            multiCardCS.GA_GetPrfPos(index, ref daxispos, 1, ref clock);
            double pos= PulseConvertMm(daxispos, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
            return Math.Round(pos, 3);
        }
        public override double GetCurrentInsSpeed(string axis_name)
        {
      
            short index = (short)FindAxisNumberByName(axis_name);
            double daxispos = 0;
            int clock = 0;
            var axis_p = GetAxisPara(axis_name);
            multiCardCS.GA_GetPrfVel(index, ref daxispos, 1, ref clock);
            double speed= PulsePerMSConvertMmPerS(daxispos, axis_p.ScrewPitch, axis_p.MotorRevolutionPulses);
            return Math.Round(speed, 3);
        }
        public override void SetCurrentEncPos(string axis_name)
        {
            throw new NotImplementedException();
        }
        public override void SetCurrentInsPos(string axis_name)
        {
            short index = (short)FindAxisNumberByName(axis_name);
            multiCardCS.GA_ZeroPos(index, 1);
      
        }

        public override void ZeroInsPos(params string[]axis_name)
        {
            axis_name.ForEach(axis =>
            {
                short index = (short)FindAxisNumberByName(axis);
                multiCardCS.GA_ZeroPos(index, 1);
            });
        }
    }
    public struct Point5D
    {
        public double X;
        public double Y;
        public double Z;
        public double R;
        public double W;
    }
}
