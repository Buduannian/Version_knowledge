using System.Collections.Generic;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using Xunit;

namespace MoveCard.Tests
{
    public class AffineSolverTests
    {
        private static PointPair Pair(double row, double col, double x, double y)
        {
            return new PointPair(new ImagePoint(row, col), new MachinePoint(x, y));
        }

        private static List<PointPair> KnownAffinePairs()
        {
            var pairs = new List<PointPair>();
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    double row = r * 100.0;
                    double col = c * 100.0;
                    double x = 0.5 * col + 0.1 * row + 10.0;
                    double y = -0.2 * col + 0.4 * row + 5.0;
                    pairs.Add(Pair(row, col, x, y));
                }
            }

            return pairs;
        }

        [Fact]
        public void Solve_RecoversKnownAffine()
        {
            AffineSolveResult result = AffineSolver.Solve(KnownAffinePairs());

            Assert.Equal(0.5, result.Matrix.A11, 9);
            Assert.Equal(0.1, result.Matrix.A12, 9);
            Assert.Equal(10.0, result.Matrix.A13, 9);
            Assert.Equal(-0.2, result.Matrix.A21, 9);
            Assert.Equal(0.4, result.Matrix.A22, 9);
            Assert.Equal(5.0, result.Matrix.A23, 9);
            Assert.Equal(0.0, result.RmsErrorMm, 9);
        }

        [Fact]
        public void Solve_ReportsResidualForNoisyData()
        {
            List<PointPair> pairs = KnownAffinePairs();
            PointPair noisy = pairs[4];
            pairs[4] = Pair(noisy.Image.Row, noisy.Image.Col, noisy.Machine.X + 0.2, noisy.Machine.Y);

            AffineSolveResult result = AffineSolver.Solve(pairs);

            Assert.True(result.RmsErrorMm > 0);
            Assert.True(result.RmsErrorMm < 0.2);
        }

        [Fact]
        public void Solve_ThrowsOnCollinearPoints()
        {
            var pairs = new List<PointPair>
            {
                Pair(0, 0, 0, 0),
                Pair(1, 1, 1, 1),
                Pair(2, 2, 2, 2)
            };

            Assert.Throws<CalibrationException>(() => AffineSolver.Solve(pairs));
        }

        [Fact]
        public void Solve_ThrowsWhenFewerThanThreePoints()
        {
            var pairs = new List<PointPair>
            {
                Pair(0, 0, 0, 0),
                Pair(1, 1, 1, 1)
            };

            Assert.Throws<CalibrationException>(() => AffineSolver.Solve(pairs));
        }
    }
}
