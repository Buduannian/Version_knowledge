using movecard.Domain.Geometry;

namespace movecard.Domain.Motion
{
    /// <summary>单轴机械参数。业务层全部使用 mm / mm·s⁻¹。</summary>
    public sealed class AxisConfig
    {
        public int AxisNo { get; set; }

        /// <summary>丝杠导程（mm/转）。</summary>
        public double LeadMm { get; set; } = 4.0;

        /// <summary>电机每转脉冲数。</summary>
        public double PulsesPerRev { get; set; } = 6400.0;

        /// <summary>减速比（电机转数 / 丝杠转数）。</summary>
        public double GearRatio { get; set; } = 1.0;

        /// <summary>方向取反。</summary>
        public bool InvertDirection { get; set; }

        public double MaxVelocityMmPerSec { get; set; }

        public double MinPositionMm { get; set; }

        public double MaxPositionMm { get; set; }

        /// <summary>按当前轴参数创建换算器。</summary>
        public UnitConversion CreateUnitConversion(UnitConversionMode mode)
        {
            return new UnitConversion(LeadMm, PulsesPerRev * GearRatio, mode);
        }
    }
}
