using System;
using movecard.Domain.Calibration;
using movecard.Domain.Motion;
using Xunit;

namespace MoveCard.Tests
{
    public class AffineMatrixTests
    {
        [Fact]
        public void Identity_MapsColumnToX_AndRowToY()
        {
            var mapped = AffineMatrix.Identity.Map(new ImagePoint(row: 10, col: 20));
            Assert.Equal(20.0, mapped.X);
            Assert.Equal(10.0, mapped.Y);
        }

        [Fact]
        public void Map_AppliesScaleAndTranslation()
        {
            // x' = 2*col + 5；y' = 3*row - 1
            var matrix = new AffineMatrix(2, 0, 5, 0, 3, -1);
            var mapped = matrix.Map(new ImagePoint(row: 4, col: 7));
            Assert.Equal(19.0, mapped.X);
            Assert.Equal(11.0, mapped.Y);
        }

        [Fact]
        public void ArrayRoundTrip_PreservesMatrix()
        {
            var matrix = new AffineMatrix(1.1, 2.2, 3.3, 4.4, 5.5, 6.6);
            var restored = AffineMatrix.FromArray(matrix.ToArray());
            Assert.Equal(matrix.A11, restored.A11);
            Assert.Equal(matrix.A12, restored.A12);
            Assert.Equal(matrix.A13, restored.A13);
            Assert.Equal(matrix.A21, restored.A21);
            Assert.Equal(matrix.A22, restored.A22);
            Assert.Equal(matrix.A23, restored.A23);
        }

        [Fact]
        public void FromArray_RejectsInvalidInput()
        {
            Assert.Throws<ArgumentNullException>(() => AffineMatrix.FromArray(null));
            Assert.Throws<ArgumentException>(() => AffineMatrix.FromArray(new double[5]));
        }

        [Fact]
        public void CalibrationData_DelegatesMappingToAffineMatrix()
        {
            var data = new CalibrationData(
                version: 1,
                affine: new AffineMatrix(1, 0, 100, 0, 1, 200),
                pairs: new PointPair[0],
                rmsErrorMm: 0.01,
                createdAtUtc: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                source: "test");

            var mapped = data.Map(new ImagePoint(row: 0, col: 0));
            Assert.Equal(100.0, mapped.X);
            Assert.Equal(200.0, mapped.Y);
        }
    }
}
