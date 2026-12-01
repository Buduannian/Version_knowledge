using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using movecard.Application.Contracts;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;

namespace MoveCard.Tests.Fakes
{
    /// <summary>
    /// 无硬件的 IMotionController 实现：记录调用顺序，可注入异常与"长时间运行"门闩。
    /// 后续 MotionService / MotionProgramRunner 的测试都基于它。
    /// </summary>
    public sealed class FakeMotionController : IMotionController
    {
        public List<string> Calls { get; } = new List<string>();

        public MotionStatus Status { get; set; } =
            new MotionStatus(Array.Empty<AxisStatus>(), false, false);

        /// <summary>设置后 RunPathAsync 立即抛出该异常，用于验证错误传播。</summary>
        public Exception RunPathException { get; set; }

        /// <summary>设置后 RunPathAsync 会等待该门闩，用于模拟长时间运动/取消。</summary>
        public TaskCompletionSource<bool> RunPathGate { get; set; }

        public CardConnectionSettings LastSettings { get; private set; }
        public IReadOnlyList<AxisConfig> LastAxes { get; private set; }
        public double? LastJogVelocity { get; private set; }
        public IReadOnlyList<MotionSegment> LastPath { get; private set; }
        public bool IsOpen { get; private set; }

        public void Open(CardConnectionSettings settings, IReadOnlyList<AxisConfig> axes)
        {
            Calls.Add("Open");
            LastSettings = settings;
            LastAxes = axes;
            IsOpen = true;
        }

        public void Close()
        {
            Calls.Add("Close");
            IsOpen = false;
        }

        public void Reset()
        {
            Calls.Add("Reset");
        }

        public MotionStatus GetStatus()
        {
            Calls.Add("GetStatus");
            if (!IsOpen)
                throw new MotionException(MotionErrorCode.CardNotOpen, "GetStatus", "板卡未打开");
            return Status;
        }

        public Task HomeAsync(int axisNo, CancellationToken cancellationToken)
        {
            Calls.Add("Home:" + axisNo);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        public void StartJog(int axisNo, double velocityMmPerSec)
        {
            Calls.Add("Jog:" + axisNo);
            LastJogVelocity = velocityMmPerSec;
        }

        public void StopAll()
        {
            Calls.Add("StopAll");
        }

        public Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            CancellationToken cancellationToken)
        {
            return RunPathAsync(path, speed, null, cancellationToken);
        }

        public async Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            RunPathOptions options,
            CancellationToken cancellationToken)
        {
            LastPath = path;

            string call = "RunPath:" + (path == null ? 0 : path.Count);
            if (options != null && options.StopRunningCoordinateFirst)
                call += ":stopFirst";
            Calls.Add(call);

            if (RunPathException != null)
                throw RunPathException;

            if (RunPathGate != null)
            {
                Task cancelTask = Task.Delay(Timeout.Infinite, cancellationToken);
                Task completed = await Task.WhenAny(RunPathGate.Task, cancelTask);
                if (completed != RunPathGate.Task)
                    cancellationToken.ThrowIfCancellationRequested();
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        public void EmergencyStop()
        {
            Calls.Add("EmergencyStop");
        }

        public void Dispose()
        {
            Calls.Add("Dispose");
            IsOpen = false;
        }
    }
}
