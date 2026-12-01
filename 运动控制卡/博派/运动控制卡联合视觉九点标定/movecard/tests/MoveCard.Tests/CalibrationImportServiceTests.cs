using System;
using System.Collections.Generic;
using System.IO;
using movecard.Application;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Infrastructure.Calibration;
using movecard.Infrastructure.Persistence;
using MoveCard.Tests.Fakes;
using Xunit;

namespace MoveCard.Tests
{
    public class CalibrationImportServiceTests
    {
        private static CalibrationImportService CreateService(out CalibrationService calibration)
        {
            calibration = new CalibrationService(
                new AffineCalibrationSolver(),
                new MemoryCalibrationStore(),
                new ListLog());

            return new CalibrationImportService(
                new CsvPixelPointStore(),
                calibration,
                new ListLog());
        }

        private static IReadOnlyList<MachinePoint> MachinePoints()
        {
            return new[]
            {
                new MachinePoint(10, 5),
                new MachinePoint(10, 15),
                new MachinePoint(20, 5),
                new MachinePoint(20, 15)
            };
        }

        [Fact]
        public void SolveFromFile_PairsAndSolves()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-import-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "pixels.csv");

            try
            {
                Directory.CreateDirectory(directory);
                // 机械点顺序：x = col + 10，y = row + 5
                File.WriteAllText(path, "0,0\n10,0\n0,10\n10,10\n");

                CalibrationService calibration;
                CalibrationImportService service = CreateService(out calibration);

                var data = service.SolveFromFile(path, MachinePoints());

                Assert.True(calibration.HasCalibration);
                Assert.Equal(0.0, data.RmsErrorMm, 9);

                MachinePoint mapped = calibration.Map(new ImagePoint(0, 0));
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
        public void SolveFromFile_CountMismatch_Throws()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-import-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "pixels.csv");

            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(path, "0,0\n10,0\n0,10\n");

                CalibrationService calibration;
                CalibrationImportService service = CreateService(out calibration);

                Assert.Throws<CalibrationException>(
                    () => service.SolveFromFile(path, MachinePoints()));
                Assert.False(calibration.HasCalibration);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }
}
