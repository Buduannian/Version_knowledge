using System;

namespace movecard.Domain.Geometry
{
    /// <summary>
    /// 换算模式。
    /// Legacy：完整保留重构前的舍入行为，用于"外部行为不变"的迁移期。
    /// Exact：物理正确值，去除中间舍入。切换前需重新验证行程。
    /// </summary>
    public enum UnitConversionMode
    {
        Legacy,
        Exact
    }

    /// <summary>
    /// 单轴脉冲与物理量换算。
    /// 业务层使用 mm / mm·s⁻¹；适配层使用 pulse / pulse·ms⁻¹。
    /// </summary>
    public sealed class UnitConversion
    {
        private readonly double _leadMm;
        private readonly double _pulsesPerRev;
        private readonly UnitConversionMode _mode;

        public UnitConversion(double leadMm, double pulsesPerRev, UnitConversionMode mode)
        {
            if (leadMm <= 0)
                throw new ArgumentOutOfRangeException(nameof(leadMm), "导程必须大于 0");
            if (pulsesPerRev <= 0)
                throw new ArgumentOutOfRangeException(nameof(pulsesPerRev), "每转脉冲数必须大于 0");

            _leadMm = leadMm;
            _pulsesPerRev = pulsesPerRev;
            _mode = mode;
        }

        /// <summary>每脉冲对应的毫米数。</summary>
        public double MmPerPulse
        {
            get
            {
                double equivalent = _leadMm / _pulsesPerRev;
                return _mode == UnitConversionMode.Legacy
                    ? Math.Round(equivalent, 5)
                    : equivalent;
            }
        }

        /// <summary>脉冲 → 毫米（位置）。</summary>
        public double PulseToMm(double pulses)
        {
            double distance = pulses * MmPerPulse;
            return _mode == UnitConversionMode.Legacy
                ? Math.Round(distance, 5)
                : distance;
        }

        /// <summary>毫米 → 脉冲。Legacy 返回四舍五入后的整数脉冲（double 承载）。</summary>
        public double MmToPulse(double mm)
        {
            double pulses = mm / MmPerPulse;
            return _mode == UnitConversionMode.Legacy
                ? Math.Round(pulses)
                : pulses;
        }

        /// <summary>
        /// 规划速度（pulse/ms）→ 毫米每秒。
        /// 注意：Legacy 复刻旧实现的 /1000，与物理值相差 1e6 倍，属已知缺陷，
        /// 修正会改变界面显示，需单独确认后切到 Exact。
        /// </summary>
        public double PulsePerMsToMmPerSec(double pulsePerMs)
        {
            if (_mode == UnitConversionMode.Legacy)
            {
                double equivalent = MmPerPulse;
                return Math.Round(pulsePerMs / equivalent / Math.Pow(10, 3), 5);
            }

            return pulsePerMs * MmPerPulse * Math.Pow(10, 3);
        }

        /// <summary>
        /// 毫米每秒 → 规划速度（pulse/ms）。
        /// Legacy 使用舍入后的 MmPerPulse，因此与旧代码直接写死 200 pulse/ms 的点动速度
        /// 存在约 0.8% 差异（125 mm/s → 约 198~202 pulse/ms，取决于舍入方向）。
        /// </summary>
        public double MmPerSecToPulsePerMs(double mmPerSec)
        {
            return mmPerSec / MmPerPulse / Math.Pow(10, 3);
        }

        /// <summary>毫米每二次方秒 → 规划加速度（pulse/ms²）。</summary>
        public double MmPerSec2ToPulsePerMs2(double mmPerSec2)
        {
            return mmPerSec2 / MmPerPulse / 1000000.0;
        }
    }
}
