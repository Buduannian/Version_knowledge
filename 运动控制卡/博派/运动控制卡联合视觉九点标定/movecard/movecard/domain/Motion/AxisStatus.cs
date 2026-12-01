namespace movecard.Domain.Motion
{
    /// <summary>单轴实时状态快照。</summary>
    public sealed class AxisStatus
    {
        public AxisStatus(
            int axisNo,
            double positionMm,
            double velocityMmPerSec,
            bool positiveLimit,
            bool negativeLimit,
            bool atHome)
        {
            AxisNo = axisNo;
            PositionMm = positionMm;
            VelocityMmPerSec = velocityMmPerSec;
            PositiveLimit = positiveLimit;
            NegativeLimit = negativeLimit;
            AtHome = atHome;
        }

        public int AxisNo { get; }
        public double PositionMm { get; }
        public double VelocityMmPerSec { get; }
        public bool PositiveLimit { get; }
        public bool NegativeLimit { get; }
        public bool AtHome { get; }
    }
}
