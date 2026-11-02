using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision.逻辑模块类
{
    public class MonitorBase
    {
        //private Main_Frm form1 = null;
        SynchronizationContext sync = null;
        public MonitorBase(Form form) 
        {
            //form1 = form as Main_Frm;
            sync = SynchronizationContext.Current;
        }
      
        public virtual void Monitor()
        {
            Task.Factory.StartNew(() =>
            {
                //PublicMethod.StartTracking();
                //while (true)
                //{
                //    if(form1.IsDisposed) return;
                //    TimeSpan ts = PublicMethod.GetTotalRunTime ;
                //    double days = ts.TotalDays;
                //    double hours = ts.TotalHours;
                //    double minutes = ts.TotalMinutes;
                //    sync.Send(new SendOrPostCallback((obj) =>
                //    {
                //        form1.tssl_count_run_time.Text = days.ToString() + hours.ToString() + minutes.ToString();

                //    }), null);
                //}


            },TaskCreationOptions.LongRunning);
        }
    }
}
