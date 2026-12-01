using System;

namespace movecard.Domain.Motion
{
    /// <summary>业务层速度参数，单位 mm/s、mm/s²。</summary>
    public struct MotionSpeed
    {
        public MotionSpeed(double velocityMmPerSec, double accelerationMmPerSec2)
        {
            if (velocityMmPerSec <= 0)
                throw new ArgumentOutOfRangeException(nameof(velocityMmPerSec), "速度必须大于 0");
            if (accelerationMmPerSec2 <= 0)
                throw new ArgumentOutOfRangeException(nameof(accelerationMmPerSec2), "加速度必须大于 0");

            VelocityMmPerSec = velocityMmPerSec;
            AccelerationMmPerSec2 = accelerationMmPerSec2;
        }

        public double VelocityMmPerSec { get; }
        public double AccelerationMmPerSec2 { get; }
    }
}
