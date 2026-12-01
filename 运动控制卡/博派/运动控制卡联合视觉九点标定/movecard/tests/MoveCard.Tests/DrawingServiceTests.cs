using System.Collections.Generic;
using System.Threading.Tasks;
using movecard.Application;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Infrastructure.Calibration;
using movecard.Infrastructure.Halcon;
using MoveCard.Tests.Fakes;
using Xunit;

namespace MoveCard.Tests
{
    public class DrawingServiceTests
    {
        private sealed class FixedExtractor : IContourExtractor
        {
            public IReadOnlyList<ImagePoint> Points { get; set; } = new ImagePoint[0];

            public IReadOnlyList<ImagePoint> ExtractContour(string imagePath)
            {
                return Points;
            }
        }

        private static CalibrationService CreateCalibration()
        {
            var service = new CalibrationService(
                new AffineCalibrationSolver(),
                new MemoryCalibrationStore(),
                new ListLog());

            service.Solve(new[]
            {
                new PointPair(new ImagePoint(0, 0), new MachinePoint(10, 5)),
                new PointPair(new ImagePoint(10, 0), new MachinePoint(10, 15)),
                new PointPair(new ImagePoint(0, 10), new MachinePoint(20, 5)),
                new PointPair(new ImagePoint(10, 10), new MachinePoint(20, 15))
            });

            return service;
        }

        private static MotionService CreateMotion(FakeMotionController fake)
        {
            var service = new MotionService(fake, new ListLog());
            AppSettings settings = AppSettings.CreateDefault();
            service.Open(settings.Card, settings.Axes);
            return service;
        }

        [Fact]
        public async Task Draw_MapsContourAndRunsPath()
        {
            var fake = new FakeMotionController();
            MotionService motion = CreateMotion(fake);
            var extractor = new FixedExtractor
            {
                Points = new[]
                {
                    new ImagePoint(0, 0),
                    new ImagePoint(0, 1),
                    new ImagePoint(1, 1)
                }
            };

            var drawing = new DrawingService(extractor, CreateCalibration(), motion, new ListLog());

            int count = await drawing.DrawAsync("img", new MotionSpeed(10, 100));

            Assert.Equal(3, count);
            Assert.Contains("RunPath:2:stopFirst", fake.Calls);
            Assert.Equal(2, fake.LastPath.Count);
            Assert.Equal(10.0, fake.LastPath[0].Start.X, 9);
            Assert.Equal(5.0, fake.LastPath[0].Start.Y, 9);
            Assert.Equal(11.0, fake.LastPath[0].End.X, 9);
            Assert.Equal(6.0, fake.LastPath[1].End.Y, 9);
        }

        [Fact]
        public async Task Draw_EmptyContour_ThrowsVisionException()
        {
            var fake = new FakeMotionController();
            var drawing = new DrawingService(
                new FixedExtractor(),
                CreateCalibration(),
                CreateMotion(fake),
                new ListLog());

            await Assert.ThrowsAsync<VisionException>(
                () => drawing.DrawAsync("img", new MotionSpeed(10, 100)));

            Assert.DoesNotContain("RunPath:0", fake.Calls);
        }

        [Fact]
        public async Task Draw_WithoutCalibration_ThrowsCalibrationException()
        {
            var calibration = new CalibrationService(
                new AffineCalibrationSolver(),
                new MemoryCalibrationStore(),
                new ListLog());

            var extractor = new FixedExtractor
            {
                Points = new[] { new ImagePoint(0, 0) }
            };

            var drawing = new DrawingService(
                extractor,
                calibration,
                CreateMotion(new FakeMotionController()),
                new ListLog());

            await Assert.ThrowsAsync<CalibrationException>(
                () => drawing.DrawAsync("img", new MotionSpeed(10, 100)));
        }

        [Fact]
        public void HalconExtractor_MissingFile_ThrowsVisionException()
        {
            var extractor = new HalconContourExtractor();

            Assert.Throws<VisionException>(
                () => extractor.ExtractContour("C:/movecard-tests/missing-image.bmp"));
        }
    }
}
