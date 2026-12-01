using System.Collections.Generic;

namespace movecard.Infrastructure.Googol
{
    /// <summary>
    /// 点动"期望速度"状态。
    /// StartJog 写入、StopAll 清零；命令线程执行启动指令前读取此值，
    /// 从而保证"鼠标先松开、启动指令后执行"时不会继续运动。
    /// </summary>
    internal sealed class JogVelocityState
    {
        private readonly object _sync = new object();
        private readonly Dictionary<int, double> _velocityPulsePerMs = new Dictionary<int, double>();

        public void Set(int axisNo, double pulsePerMs)
        {
            lock (_sync)
            {
                _velocityPulsePerMs[axisNo] = pulsePerMs;
            }
        }

        public double Get(int axisNo)
        {
            lock (_sync)
            {
                double velocity;
                return _velocityPulsePerMs.TryGetValue(axisNo, out velocity) ? velocity : 0.0;
            }
        }

        /// <summary>清空所有轴的期望速度。</summary>
        public void ClearAll()
        {
            lock (_sync)
            {
                _velocityPulsePerMs.Clear();
            }
        }
    }
}
