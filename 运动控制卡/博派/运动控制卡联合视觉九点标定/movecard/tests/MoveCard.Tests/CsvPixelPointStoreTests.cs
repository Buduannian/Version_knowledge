using System;
using System.IO;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Infrastructure.Persistence;
using Xunit;

namespace MoveCard.Tests
{
    public class CsvPixelPointStoreTests
    {
        [Fact]
        public void Load_ParsesCommentsAndSeparators()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-pixels-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "pixels.csv");

            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(
                    path,
                    "# row,col\r\n0,0\r\n1.5, 2.5\r\n3\t4\r\n\r\n");

                var store = new CsvPixelPointStore();
                var points = store.Load(path);

                Assert.Equal(3, points.Count);
                Assert.Equal(new ImagePoint(0, 0), points[0]);
                Assert.Equal(new ImagePoint(1.5, 2.5), points[1]);
                Assert.Equal(new ImagePoint(3, 4), points[2]);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void Load_InvalidLine_Throws()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-pixels-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "pixels.csv");

            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(path, "0,0\r\nbad-line\r\n");

                var store = new CsvPixelPointStore();

                Assert.Throws<CalibrationException>(() => store.Load(path));
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void Load_MissingFile_Throws()
        {
            var store = new CsvPixelPointStore();

            Assert.Throws<CalibrationException>(
                () => store.Load("C:/movecard-tests/missing-pixels.csv"));
        }
    }
}
