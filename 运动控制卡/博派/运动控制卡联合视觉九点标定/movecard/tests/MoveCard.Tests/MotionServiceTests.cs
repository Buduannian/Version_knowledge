using System.Threading.Tasks;
using movecard.Application;
using MoveCard.Tests.Fakes;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;
using Xunit;

namespace MoveCard.Tests
{
    public class MotionServiceTests
    {
        private static MotionSegment Line()
        {
            return new MotionSegment(
                SegmentKind.Line,
                new MachinePoint(0, 0),
                new MachinePoint(1, 1));
        }

        private static MotionService OpenService(FakeMotionController fake, out ListLog log)
        {
            log = new ListLog();
            var service = new MotionService(fake, log);
            AppSettings settings = AppSettings.CreateDefault();
            service.Open(settings.Card, settings.Axes);
            return service;
        }

        [Fact]
        public void Open_TransitionsToIdle()
        {
            var fake = new FakeMotionController();
            var service = OpenService(fake, out _);

            Assert.Equal(MotionState.Idle, service.State);
            Assert.Contains("Open", fake.Calls);
        }

        [Fact]
        public async Task Home_ReturnsToIdle()
        {
            var fake = new FakeMotionController();
            var service = OpenService(fake, out _);

            await service.HomeAsync(1);

            Assert.Equal(MotionState.Idle, service.State);
            Assert.Contains("Home:1", fake.Calls);
        }

        [Fact]
        public async Task HomeAll_HomesEveryAxis_AsOneOperation()
        {
            var fake = new FakeMotionController();
            var service = OpenService(fake, out _);

            await service.HomeAllAsync(new[] { 1, 2, 3 });

            Assert.Equal(MotionState.Idle, service.State);
            Assert.Contains("Home:1", fake.Calls);
            Assert.Contains("Home:2", fake.Calls);
            Assert.Contains("Home:3", fake.Calls);
        }

        [Fact]
        public async Task Home_WhileRunning_IsRejected()
        {
            var fake = new FakeMotionController { RunPathGate = new TaskCompletionSource<bool>() };
            var service = OpenService(fake, out _);

            Task run = service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100));

            await Assert.ThrowsAsync<MotionException>(() => service.HomeAsync(1));

            fake.RunPathGate.SetResult(true);
            await run;

            Assert.Equal(MotionState.Idle, service.State);
        }

        [Fact]
        public async Task RunPath_WhileRunning_IsRejected()
        {
            var fake = new FakeMotionController { RunPathGate = new TaskCompletionSource<bool>() };
            var service = OpenService(fake, out _);

            Task run = service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100));

            await Assert.ThrowsAsync<MotionException>(
                () => service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100)));

            fake.RunPathGate.SetResult(true);
            await run;
        }

        [Fact]
        public async Task Stop_CancelsRunningPath_AndReturnsIdle()
        {
            var fake = new FakeMotionController { RunPathGate = new TaskCompletionSource<bool>() };
            var service = OpenService(fake, out _);

            Task run = service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100));
            Assert.Equal(MotionState.Running, service.State);

            service.Stop();
            await run;

            Assert.Equal(MotionState.Idle, service.State);
            Assert.Contains("StopAll", fake.Calls);
        }

        [Fact]
        public async Task Close_StopsRunningPath_AndCloses()
        {
            var fake = new FakeMotionController { RunPathGate = new TaskCompletionSource<bool>() };
            var service = OpenService(fake, out _);

            Task run = service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100));

            service.Close();
            await run;

            Assert.Equal(MotionState.Closed, service.State);
            Assert.Contains("Close", fake.Calls);
            Assert.False(fake.IsOpen);
        }

        [Fact]
        public void StartJog_EntersJogging_StopReturnsIdle()
        {
            var fake = new FakeMotionController();
            var service = OpenService(fake, out _);

            service.StartJog(1, 10);
            Assert.Equal(MotionState.Jogging, service.State);

            service.Stop();
            Assert.Equal(MotionState.Idle, service.State);
            Assert.Contains("Jog:1", fake.Calls);
        }

        [Fact]
        public void StartJog_WhenClosed_ThrowsCardNotOpen()
        {
            var service = new MotionService(new FakeMotionController(), new ListLog());

            MotionException exception = Assert.Throws<MotionException>(() => service.StartJog(1, 10));

            Assert.Equal(MotionErrorCode.CardNotOpen, exception.Code);
        }

        [Fact]
        public async Task Failure_SetsFault_AndStopRecovers()
        {
            var fake = new FakeMotionController
            {
                RunPathException = new MotionException(MotionErrorCode.CardError, "RunPath", "boom")
            };
            var service = OpenService(fake, out ListLog log);

            await Assert.ThrowsAsync<MotionException>(
                () => service.RunPathAsync(new[] { Line() }, new MotionSpeed(10, 100)));

            Assert.Equal(MotionState.Fault, service.State);
            Assert.Contains(log.Entries, entry => entry.StartsWith("ERROR:"));

            service.Stop();
            Assert.Equal(MotionState.Idle, service.State);
        }

        [Fact]
        public void Dispose_DisposesController()
        {
            var fake = new FakeMotionController();
            var service = OpenService(fake, out _);

            service.Dispose();

            Assert.Contains("Dispose", fake.Calls);
        }
    }
}
