using System;
using movecard.Domain.Motion;

namespace movecard.Domain.Calibration
{
    /// <summary>
    /// 二维仿射变换（HALCON HomMat2D 的前两行，6 元组）：
    /// x' = A11*x + A12*y + A13；y' = A21*x + A22*y + A23，
    /// 其中 x=Col，y=Row（与 HALCON affine_trans_point_2d 一致）。
    /// </summary>
    public struct AffineMatrix
    {
        public AffineMatrix(double a11, double a12, double a13, double a21, double a22, double a23)
        {
            A11 = a11;
            A12 = a12;
            A13 = a13;
            A21 = a21;
            A22 = a22;
            A23 = a23;
        }

        public double A11 { get; }
        public double A12 { get; }
        public double A13 { get; }
        public double A21 { get; }
        public double A22 { get; }
        public double A23 { get; }

        public static AffineMatrix Identity => new AffineMatrix(1, 0, 0, 0, 1, 0);

        /// <summary>图像点（Row/Col）→ 机械点（X/Y）。Z 置 0。</summary>
        public MachinePoint Map(ImagePoint imagePoint)
        {
            double x = A11 * imagePoint.Col + A12 * imagePoint.Row + A13;
            double y = A21 * imagePoint.Col + A22 * imagePoint.Row + A23;
            return new MachinePoint(x, y);
        }

        public double[] ToArray()
        {
            return new[] { A11, A12, A13, A21, A22, A23 };
        }

        public static AffineMatrix FromArray(double[] values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (values.Length != 6)
                throw new ArgumentException("仿射矩阵必须是 6 个元素", nameof(values));

            return new AffineMatrix(values[0], values[1], values[2], values[3], values[4], values[5]);
        }
    }
}
