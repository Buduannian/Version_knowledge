using System;
using System.Threading;
using System.Threading.Tasks;
using movecard.Application;
using movecard.Application.Contracts;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;
using MoveCard.Tests.Fakes;
using Xunit;

namespace MoveCard.Tests
{
    /// <summary>验证端口契约与 Fake 的行为，作为后续服务层测试的模板。</summary>
    public class InterfaceContractTests
    {
        [Fact]
        public async Task Workflow_IsRecordedInOrder()
        {
            var fake = new FakeMotionController();
            var settings = AppSettings.CreateDefault();

            fake.Open(settings.Card, settings.Axes);
            await fake.HomeAsync(1, CancellationToken.None);
            fake.StartJog(2, 10.0);
            fake.StopAll();
            await fake.RunPathAsync(
                new[] { new MotionSegment(SegmentKind.Line, new MachinePoint(0, 0), new MachinePoint(1, 1)) },
                new MotionSpeed(10, 100),
                CancellationToken.None);
            fake.EmergencyStop();
            fake.Close();

            Assert.Equal(
                new[] { "Open", "Home:1", "Jog:2", "StopAll", "RunPath:1", "EmergencyStop", "Close" },
                fake.Calls);
            Assert.False(fake.IsOpen);
            Assert.Equal(10.0, fake.LastJogVelocity.Value);
        }

        [Fact]
        public void GetStatus_ThrowsCardNotOpen_WhenClosed()
        {
            var fake = new FakeMotionController();

            var exception = Assert.Throws<MotionException>(() => fake.GetStatus());

            Assert.Equal(MotionErrorCode.CardNotOpen, exception.Code);
            Assert.Equal("GetStatus", exception.Operation);
        }

        [Fact]
        public async Task RunPath_PropagatesInjectedFailure()
        {
            var fake = new FakeMotionController
            {
                RunPathException = new MotionException(
                    MotionErrorCode.LimitTriggered,
                    "RunPathAsync",
                    "触发限位",
                    axisNo: 1,
                    nativeErrorCode: 7)
            };

            var exception = await Assert.ThrowsAsync<MotionException>(() => fake.RunPathAsync(
                new MotionSegment[0],
                new MotionSpeed(10, 100),
                CancellationToken.None));

            Assert.Equal(MotionErrorCode.LimitTriggered, exception.Code);
            Assert.Equal(7, exception.NativeErrorCode);
        }

        [Fact]
        public async Task RunPath_RecordsStopFirstOption()
        {
            var fake = new FakeMotionController();

            await fake.RunPathAsync(
                new MotionSegment[0],
                new MotionSpeed(10, 100),
                new RunPathOptions { StopRunningCoordinateFirst = true },
                CancellationToken.None);

            Assert.Contains("RunPath:0:stopFirst", fake.Calls);
        }

        [Fact]
        public async Task RunPath_HonorsCancellation()
        {
            var fake = new FakeMotionController();
            var cts = new CancellationTokenSource();
            cts.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fake.RunPathAsync(
                new MotionSegment[0],
                new MotionSpeed(10, 100),
                cts.Token));
        }

        [Fact]
        public async Task RunPath_CanSimulateLongRunningMotion()
        {
            var fake = new FakeMotionController
            {
                RunPathGate = new TaskCompletionSource<bool>()
            };

            Task run = fake.RunPathAsync(
                new MotionSegment[0],
                new MotionSpeed(10, 100),
                CancellationToken.None);

            Assert.False(run.IsCompleted);
            fake.RunPathGate.SetResult(true);
            await run;

            Assert.Contains("RunPath:0", fake.Calls);
        }
    }
}
