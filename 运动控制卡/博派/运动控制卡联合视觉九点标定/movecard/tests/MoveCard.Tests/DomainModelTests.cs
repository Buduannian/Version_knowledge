using System;
using movecard.Application;
using movecard.Domain.Geometry;
using movecard.Domain.Motion;
using movecard.Domain.Programs;
using Xunit;

namespace MoveCard.Tests
{
    public class DomainModelTests
    {
        [Fact]
        public void MotionSegment_ArcRequiresMidPoint()
        {
            Assert.Throws<ArgumentException>(() => new MotionSegment(
                SegmentKind.Arc,
                new MachinePoint(0, 0),
                new MachinePoint(10, 0)));
        }

        [Fact]
        public void MotionSegment_LineDoesNotRequireMidPoint()
        {
            var segment = new MotionSegment(
                SegmentKind.Line,
                new MachinePoint(0, 0),
                new MachinePoint(10, 10));
            Assert.Equal(SegmentKind.Line, segment.Kind);
            Assert.Null(segment.ArcMid);
        }

        [Theory]
        [InlineData(0, 100)]
        [InlineData(-1, 100)]
        [InlineData(10, 0)]
        public void MotionSpeed_RejectsNonPositiveValues(double velocity, double acceleration)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new MotionSpeed(velocity, acceleration));
        }

        [Fact]
        public void MotionStatus_GetAxis_ReturnsMatchingAxis()
        {
            var status = new MotionStatus(
                new[]
                {
                    new AxisStatus(1, 12.5, 0, false, false, true),
                    new AxisStatus(2, -3.0, 0, true, false, false)
                },
                isMoving: false,
                isEstopped: false);

            Assert.Equal(12.5, status.GetAxis(1).PositionMm);
            Assert.True(status.GetAxis(2).PositiveLimit);
        }

        [Fact]
        public void MotionStatus_GetAxis_ThrowsWhenMissing()
        {
            var status = new MotionStatus(new AxisStatus[0], false, false);
            Assert.Throws<ArgumentException>(() => status.GetAxis(3));
        }

        [Fact]
        public void AxisConfig_AppliesGearRatioToPulseScale()
        {
            var axis = new AxisConfig
            {
                AxisNo = 1,
                LeadMm = 4.0,
                PulsesPerRev = 6400.0,
                GearRatio = 2.0
            };

            var conversion = axis.CreateUnitConversion(UnitConversionMode.Exact);
            Assert.Equal(4.0 / 12800.0, conversion.MmPerPulse, 12);
        }

        [Fact]
        public void AppSettings_Default_MatchesCurrentHardwareSetup()
        {
            var settings = AppSettings.CreateDefault();

            Assert.Equal("192.168.0.2", settings.Card.RemoteIp);
            Assert.Equal(9000, settings.Card.RemotePort);
            Assert.Equal(3, settings.Axes.Count);
            Assert.Equal(1, settings.Axes[0].AxisNo);
            Assert.Equal(4.0, settings.Axes[0].LeadMm);
            Assert.Equal(6400.0, settings.Axes[0].PulsesPerRev);
            Assert.Equal(UnitConversionMode.Legacy, settings.UnitMode);
        }
    }
}
