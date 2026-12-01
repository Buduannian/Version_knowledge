using System;

namespace movecard.Domain.Geometry
{
    /// <summary>
    /// 由三点求圆心。算法与迁移前 Form1.CalculateCircleCenter 完全一致，
    /// 包括共线判定阈值与各分支的浮点运算顺序。
    /// </summary>
    public static class CircleSolver
    {
        public static (double X, double Y) Center(
            double x1, double y1,
            double x2, double y2,
            double x3, double y3)
        {
            if (Math.Abs((x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)) < 1e-10)
            {
                throw new ArgumentException("三点共线，无法形成圆");
            }

            double cx, cy;

            if (Math.Abs(y2 - y1) < 1e-10) // P1P2 水平
            {
                double m2 = -(x3 - x2) / (double)(y3 - y2);
                double b2 = (y2 + y3) / 2 - m2 * (x2 + x3) / 2;
                cx = (x1 + x2) / 2.0;
                cy = m2 * cx + b2;
            }
            else if (Math.Abs(y3 - y2) < 1e-10) // P2P3 水平
            {
                double m1 = -(x2 - x1) / (double)(y2 - y1);
                double b1 = (y1 + y2) / 2 - m1 * (x1 + x2) / 2;
                cx = (x2 + x3) / 2.0;
                cy = m1 * cx + b1;
            }
            else
            {
                double m1 = -(x2 - x1) / (double)(y2 - y1);
                double m2 = -(x3 - x2) / (double)(y3 - y2);

                double b1 = (y1 + y2) / 2 - m1 * (x1 + x2) / 2;
                double b2 = (y2 + y3) / 2 - m2 * (x2 + x3) / 2;

                cx = (b2 - b1) / (m1 - m2);
                cy = m1 * cx + b1;
            }

            return (cx, cy);
        }
    }
}
