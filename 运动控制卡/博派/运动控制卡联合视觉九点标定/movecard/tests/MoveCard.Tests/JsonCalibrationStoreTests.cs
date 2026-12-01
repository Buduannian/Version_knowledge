using System;
using System.IO;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Infrastructure.Persistence;
using Xunit;

namespace MoveCard.Tests
{
    public class JsonCalibrationStoreTests
    {
        [Fact]
        public void SaveAndLoad_RoundTrips()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-cal-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "calibration.json");

            try
            {
                var store = new JsonCalibrationStore(path);
                var data = new CalibrationData(
                    version: 1,
                    affine: new AffineMatrix(1, 0, 10, 0, 1, 20),
                    pairs: new[] { new PointPair(new ImagePoint(1, 2), new MachinePoint(12, 21)) },
                    rmsErrorMm: 0.02,
                    createdAtUtc: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    source: "test");

                store.Save(data);

                Assert.True(store.Exists);

                CalibrationData loaded = store.Load();
                Assert.Equal(1, loaded.Version);
                Assert.Equal(10.0, loaded.Affine.A13);
                Assert.Equal(20.0, loaded.Affine.A23);
                Assert.Equal(0.02, loaded.RmsErrorMm, 9);
                Assert.Single(loaded.Pairs);
                Assert.Equal(2.0, loaded.Pairs[0].Image.Col);
                Assert.Equal(1.0, loaded.Pairs[0].Image.Row);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void Load_MissingFile_ThrowsCalibrationException()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "movecard-missing-" + Guid.NewGuid().ToString("N") + ".json");

            var store = new JsonCalibrationStore(path);

            Assert.False(store.Exists);
            Assert.Throws<CalibrationException>(() => store.Load());
        }
    }
}
