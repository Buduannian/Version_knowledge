using System;
using System.Collections.Generic;
using movecard.Domain.Errors;
using movecard.Domain.Motion;

namespace movecard.Domain.Calibration
{
    /// <summary>
    /// 纯 C# 最小二乘求解二维仿射矩阵（不依赖 HALCON，可单测）。
    /// 模型：x' = a11*col + a12*row + a13；y' = a21*col + a22*row + a23。
    /// </summary>
    public static class AffineSolver
    {
        public static AffineSolveResult Solve(IReadOnlyList<PointPair> pairs)
        {
            if (pairs == null)
                throw new ArgumentNullException(nameof(pairs));
            if (pairs.Count < 3)
                throw new CalibrationException("标定至少需要 3 个点对", pairs.Count);

            double sumCol = 0;
            double sumRow = 0;
            double sumOne = 0;
            double sumCol2 = 0;
            double sumRow2 = 0;
            double sumColRow = 0;
            double rhsXCol = 0;
            double rhsXRow = 0;
            double rhsXOne = 0;
            double rhsYCol = 0;
            double rhsYRow = 0;
            double rhsYOne = 0;

            foreach (PointPair pair in pairs)
            {
                double col = pair.Image.Col;
                double row = pair.Image.Row;
                double x = pair.Machine.X;
                double y = pair.Machine.Y;

                sumCol += col;
                sumRow += row;
                sumOne += 1;
                sumCol2 += col * col;
                sumRow2 += row * row;
                sumColRow += col * row;

                rhsXCol += col * x;
                rhsXRow += row * x;
                rhsXOne += x;

                rhsYCol += col * y;
                rhsYRow += row * y;
                rhsYOne += y;
            }

            var normal = new[,]
            {
                { sumCol2, sumColRow, sumCol },
                { sumColRow, sumRow2, sumRow },
                { sumCol, sumRow, sumOne }
            };

            double[] xParams = Solve3(normal, new[] { rhsXCol, rhsXRow, rhsXOne }, pairs.Count);
            double[] yParams = Solve3(normal, new[] { rhsYCol, rhsYRow, rhsYOne }, pairs.Count);

            var matrix = new AffineMatrix(
                xParams[0], xParams[1], xParams[2],
                yParams[0], yParams[1], yParams[2]);

            double sumSquared = 0;
            foreach (PointPair pair in pairs)
            {
                MachinePoint mapped = matrix.Map(pair.Image);
                double dx = mapped.X - pair.Machine.X;
                double dy = mapped.Y - pair.Machine.Y;
                sumSquared += dx * dx + dy * dy;
            }

            double rms = Math.Sqrt(sumSquared / pairs.Count);
            return new AffineSolveResult(matrix, rms);
        }

        private static double[] Solve3(double[,] matrix, double[] rhs, int pairCount)
        {
            // 构造增广矩阵并做部分主元高斯-约当消元
            var a = new double[3, 4];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    a[i, j] = matrix[i, j];
                a[i, 3] = rhs[i];
            }

            double scale = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    scale = Math.Max(scale, Math.Abs(matrix[i, j]));
            }

            double threshold = Math.Max(scale, 1.0) * 1e-12;

            for (int column = 0; column < 3; column++)
            {
                int pivotRow = column;
                for (int row = column + 1; row < 3; row++)
                {
                    if (Math.Abs(a[row, column]) > Math.Abs(a[pivotRow, column]))
                        pivotRow = row;
                }

                if (Math.Abs(a[pivotRow, column]) < threshold)
                {
                    throw new CalibrationException(
                        "标定点分布退化（共线或重合），无法求解",
                        pairCount);
                }

                if (pivotRow != column)
                {
                    for (int j = column; j < 4; j++)
                    {
                        double temp = a[column, j];
                        a[column, j] = a[pivotRow, j];
                        a[pivotRow, j] = temp;
                    }
                }

                double pivot = a[column, column];
                for (int j = column; j < 4; j++)
                    a[column, j] /= pivot;

                for (int row = 0; row < 3; row++)
                {
                    if (row == column)
                        continue;

                    double factor = a[row, column];
                    if (factor == 0)
                        continue;

                    for (int j = column; j < 4; j++)
                        a[row, j] -= factor * a[column, j];
                }
            }

            return new[] { a[0, 3], a[1, 3], a[2, 3] };
        }
    }
}
