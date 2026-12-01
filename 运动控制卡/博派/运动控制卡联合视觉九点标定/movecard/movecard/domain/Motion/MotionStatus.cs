using System;
using System.Collections.Generic;
using System.Linq;

namespace movecard.Domain.Motion
{
    /// <summary>整机状态快照。</summary>
    public sealed class MotionStatus
    {
        private readonly IReadOnlyList<AxisStatus> _axes;

        public MotionStatus(IReadOnlyList<AxisStatus> axes, bool isMoving, bool isEstopped)
        {
            _axes = axes ?? throw new ArgumentNullException(nameof(axes));
            IsMoving = isMoving;
            IsEstopped = isEstopped;
        }

        public IReadOnlyList<AxisStatus> Axes => _axes;
        public bool IsMoving { get; }
        public bool IsEstopped { get; }

        public AxisStatus GetAxis(int axisNo)
        {
            AxisStatus axis = _axes.FirstOrDefault(a => a.AxisNo == axisNo);
            if (axis == null)
                throw new ArgumentException("状态快照中不包含轴 " + axisNo, nameof(axisNo));
            return axis;
        }
    }
}
