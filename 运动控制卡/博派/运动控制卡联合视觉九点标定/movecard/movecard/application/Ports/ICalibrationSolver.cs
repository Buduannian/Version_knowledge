using System.Collections.Generic;
using movecard.Domain.Calibration;

namespace movecard.Application.Ports
{
    /// <summary>由标定点对求解仿射矩阵并计算残差。</summary>
    public interface ICalibrationSolver
    {
        CalibrationData Solve(IReadOnlyList<PointPair> pairs);
    }
}
