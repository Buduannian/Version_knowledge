using System;
using movecard.Domain.Motion;

namespace movecard.Domain.Programs
{
    /// <summary>一段运动指令。圆弧必须提供中间点；Z 为可选的目标高度。</summary>
    public sealed class MotionSegment
    {
        public MotionSegment(
            SegmentKind kind,
            MachinePoint start,
            MachinePoint end,
            MachinePoint? arcMid = null,
            double? targetZ = null)
        {
            if (kind == SegmentKind.Arc && !arcMid.HasValue)
                throw new ArgumentException("圆弧段必须提供中间点", nameof(arcMid));

            Kind = kind;
            Start = start;
            End = end;
            ArcMid = arcMid;
            TargetZ = targetZ;
        }

        public SegmentKind Kind { get; }
        public MachinePoint Start { get; }
        public MachinePoint End { get; }
        public MachinePoint? ArcMid { get; }
        public double? TargetZ { get; }
    }
}
