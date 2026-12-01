using System;
using System.Collections.Generic;
using System.IO;
using movecard.Application;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using MoveCard.Tests.Fakes;
using movecard.Infrastructure.Calibration;
using movecard.Infrastructure.Halcon;
using movecard.Infrastructure.Persistence;
using Xunit;

namespace MoveCard.Tests
{
    public class CalibrationServiceTests
    {
        private static IReadOnlyList<PointPair> SimplePairs()
        {
            return new[]
            {
                new PointPair(new ImagePoint(0, 0), new MachinePoint(10, 5)),
                new PointPair(new ImagePoint(10, 0), new MachinePoint(10, 15)),
                new PointPair(new ImagePoint(0, 10), new MachinePoint(20, 5)),
                new PointPair(new ImagePoint(10, 10), new MachinePoint(20, 15))
            };
        }

        [Fact]
        public void Map_BeforeLoad_Throws()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "movecard-cal-" + Guid.NewGuid().ToString("N") + ".json");

            var service = new CalibrationService(
                new AffineCalibrationSolver(),
                new JsonCalibrationStore(path),
                new ListLog());

            Assert.False(service.HasCalibration);
            Assert.Throws<CalibrationException>(() => service.Map(new ImagePoint(0, 0)));
        }

        [Fact]
        public void Solve_SavesAndMaps()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-cal-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "calibration.json");

            try
            {
                var service = new CalibrationService(
                    new AffineCalibrationSolver(),
                    new JsonCalibrationStore(path),
                    new ListLog());

                service.Solve(SimplePairs());

                Assert.True(service.HasCalibration);
                Assert.True(File.Exists(path));

                MachinePoint mapped = service.Map(new ImagePoint(0, 0));
                Assert.Equal(10.0, mapped.X, 9);
                Assert.Equal(5.0, mapped.Y, 9);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void LegacyStore_MissingFile_Throws()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "movecard-legacy-" + Guid.NewGuid().ToString("N"));

            var store = new LegacyHomMatStore(path);

            Assert.False(store.Exists);
            Assert.Throws<CalibrationException>(() => store.Load());
        }
    }
}
