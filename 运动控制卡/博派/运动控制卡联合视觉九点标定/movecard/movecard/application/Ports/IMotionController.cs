using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using movecard.Application.Contracts;
using movecard.Domain.Motion;
using movecard.Domain.Programs;

namespace movecard.Application.Ports
{
    /// <summary>
    /// 运动控制器端口。实现方负责：串行化所有底层调用、把厂商错误码转成 MotionException、
    /// 在 mm / mm·s⁻¹ 与 pulse / pulse·ms⁻¹ 之间换算。
    /// </summary>
    public interface IMotionController : IDisposable
    {
        void Open(CardConnectionSettings settings, IReadOnlyList<AxisConfig> axes);

        void Close();

        void Reset();

        MotionStatus GetStatus();

        Task HomeAsync(int axisNo, CancellationToken cancellationToken);

        void StartJog(int axisNo, double velocityMmPerSec);

        void StopAll();

        Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            CancellationToken cancellationToken);

        Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            RunPathOptions options,
            CancellationToken cancellationToken);

        void EmergencyStop();
    }
}
