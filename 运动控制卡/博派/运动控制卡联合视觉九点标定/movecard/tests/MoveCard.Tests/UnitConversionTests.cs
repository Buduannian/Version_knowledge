using System;
using movecard.Domain.Geometry;
using Xunit;

namespace MoveCard.Tests
{
    /// <summary>
    /// 锁定 Legacy 模式的"逐位复刻"契约：迁移前后同一脉冲/毫米输入必须得到同一结果。
    /// </summary>
    public class UnitConversionTests
    {
        private const double Lead = 4.0;
        private const double Ppr = 6400.0;

        private static readonly UnitConversion Legacy = new UnitConversion(Lead, Ppr, UnitConversionMode.Legacy);
        private static readonly UnitConversion Exact = new UnitConversion(Lead, Ppr, UnitConversionMode.Exact);

        private static double LegacyEquivalent()
        {
            return Math.Round(Lead / Ppr, 5);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(1.0)]
        [InlineData(6400.0)]
        [InlineData(158730.0)]
        [InlineData(-6400.0)]
        public void Legacy_PulseToMm_MatchesOriginalFormula(double pulses)
        {
            double expected = Math.Round(pulses * LegacyEquivalent(), 5);
            Assert.Equal(expected, Legacy.PulseToMm(pulses));
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(0.001)]
        [InlineData(100.0)]
        [InlineData(-100.0)]
        public void Legacy_MmToPulse_MatchesOriginalFormula(double mm)
        {
            double expected = Math.Round(mm / LegacyEquivalent());
            Assert.Equal(expected, Legacy.MmToPulse(mm));
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(50.0)]
        [InlineData(-200.0)]
        public void Legacy_PulsePerMsToMmPerSec_MatchesOriginalFormula(double pulsePerMs)
        {
            double expected = Math.Round(pulsePerMs / LegacyEquivalent() / Math.Pow(10, 3), 5);
            Assert.Equal(expected, Legacy.PulsePerMsToMmPerSec(pulsePerMs));
        }

        [Fact]
        public void Legacy_Equivalent_IsRoundedTo5Decimals()
        {
            Assert.Equal(LegacyEquivalent(), Legacy.MmPerPulse);
            // 5 位小数舍入误差为 5e-6，留 1 ulp 余量避免浮点边界误报
            Assert.InRange(Math.Abs(Legacy.MmPerPulse - 0.000625), 0.0, 5.1e-6);
        }

        [Fact]
        public void Exact_UsesTrueLeadPerPulse()
        {
            Assert.Equal(0.000625, Exact.MmPerPulse, 12);
            Assert.Equal(100.0, Exact.PulseToMm(160000.0), 9);
            Assert.Equal(160000.0, Exact.MmToPulse(100.0), 6);
        }

        [Fact]
        public void Exact_PulsePerMsToMmPerSec_IsPhysicallyCorrect()
        {
            // 50 pulse/ms * 0.000625 mm/pulse * 1000 = 31.25 mm/s
            Assert.Equal(31.25, Exact.PulsePerMsToMmPerSec(50.0), 9);
            Assert.NotEqual(Exact.PulsePerMsToMmPerSec(50.0), Legacy.PulsePerMsToMmPerSec(50.0));
        }

        [Fact]
        public void Exact_MmPerSecToPulsePerMs_MatchesOriginalJogSpeed()
        {
            // 迁移前点动写死 200 pulse/ms，对应 125 mm/s
            Assert.Equal(200.0, Exact.MmPerSecToPulsePerMs(125.0), 9);
            Assert.Equal(-200.0, Exact.MmPerSecToPulsePerMs(-125.0), 9);
            Assert.Equal(0.0, Exact.MmPerSecToPulsePerMs(0.0));
        }

        [Fact]
        public void Legacy_MmPerSecToPulsePerMs_KeepsLegacyScaleError()
        {
            double pulsePerMs = Legacy.MmPerSecToPulsePerMs(125.0);

            Assert.NotEqual(200.0, pulsePerMs);
            Assert.InRange(Math.Abs(pulsePerMs - 200.0) / 200.0, 0.0, 0.009);
        }

        [Fact]
        public void Exact_GridSpeed_MapsBackToOriginalPulseParameters()
        {
            // 旧插补参数：50 pulse/ms、0.5 pulse/ms²
            Assert.Equal(50.0, Exact.MmPerSecToPulsePerMs(31.25), 9);
            Assert.Equal(0.5, Exact.MmPerSec2ToPulsePerMs2(312.5), 9);
        }

        [Fact]
        public void Legacy_GridAcceleration_KeepsLegacyScaleError()
        {
            double acceleration = Legacy.MmPerSec2ToPulsePerMs2(312.5);

            Assert.NotEqual(0.5, acceleration);
            Assert.InRange(Math.Abs(acceleration - 0.5) / 0.5, 0.0, 0.009);
        }

        [Fact]
        public void Exact_vs_Legacy_PositionScaleDiffersByRoundedEquivalent()
        {
            double exactPulses = Exact.MmToPulse(100.0);
            double legacyPulses = Legacy.MmToPulse(100.0);
            double ratio = Math.Abs(exactPulses - legacyPulses) / exactPulses;

            // 4/6400 舍入到 5 位小数带来的约 0.8% 比例差，迁移期保留，单独排期修正
            Assert.InRange(ratio, 0.0079, 0.0081);
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-1.0)]
        public void Constructor_RejectsNonPositiveScale(double value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new UnitConversion(value, Ppr, UnitConversionMode.Legacy));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new UnitConversion(Lead, value, UnitConversionMode.Legacy));
        }
    }
}
