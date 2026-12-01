using System;
using movecard.Domain.Geometry;
using Xunit;

namespace MoveCard.Tests
{
    public class CircleSolverTests
    {
        [Fact]
        public void Center_P1P2Horizontal()
        {
            // 过 (0,0)、(2,0)、(1,1) 的圆，圆心 (1,0)
            var c = CircleSolver.Center(0, 0, 2, 0, 1, 1);
            Assert.Equal(1.0, c.X, 9);
            Assert.Equal(0.0, c.Y, 9);
        }

        [Fact]
        public void Center_P2P3Horizontal()
        {
            // 过 (-1,0)、(0,1)、(1,1) 的圆，圆心 (0.5,-0.5)
            var c = CircleSolver.Center(-1, 0, 0, 1, 1, 1);
            Assert.Equal(0.5, c.X, 9);
            Assert.Equal(-0.5, c.Y, 9);
        }

        [Fact]
        public void Center_GeneralCase()
        {
            // 过 (0,0)、(2,1)、(1,3) 的圆，圆心 (0.5,1.5)
            var c = CircleSolver.Center(0, 0, 2, 1, 1, 3);
            Assert.Equal(0.5, c.X, 9);
            Assert.Equal(1.5, c.Y, 9);
        }

        [Fact]
        public void Center_ReturnsSameResultRegardlessOfStartPoint()
        {
            var a = CircleSolver.Center(0, 0, 2, 1, 1, 3);
            var b = CircleSolver.Center(1, 3, 0, 0, 2, 1);
            Assert.Equal(a.X, b.X, 9);
            Assert.Equal(a.Y, b.Y, 9);
        }

        [Fact]
        public void Center_ThrowsOnCollinearPoints()
        {
            Assert.Throws<ArgumentException>(() => CircleSolver.Center(0, 0, 1, 1, 2, 2));
            Assert.Throws<ArgumentException>(() => CircleSolver.Center(0, 0, 2, 0, 5, 0));
        }

        [Fact]
        public void Center_HandlesNegativeCoordinates()
        {
            // 过 (-2,0)、(0,2)、(2,0) 的圆，圆心 (0,0)
            var c = CircleSolver.Center(-2, 0, 0, 2, 2, 0);
            Assert.Equal(0.0, c.X, 9);
            Assert.Equal(0.0, c.Y, 9);
        }
    }
}
