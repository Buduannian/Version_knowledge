using System;
using System.Collections.Generic;
using movecard.Application.Ports;
using movecard.Domain.Calibration;

namespace movecard.Infrastructure.Calibration
{
    internal sealed class AffineCalibrationSolver : ICalibrationSolver
    {
        public CalibrationData Solve(IReadOnlyList<PointPair> pairs)
        {
            AffineSolveResult result = AffineSolver.Solve(pairs);

            return new CalibrationData(
                version: 1,
                affine: result.Matrix,
                pairs: pairs,
                rmsErrorMm: result.RmsErrorMm,
                createdAtUtc: DateTime.UtcNow,
                source: "C# least squares");
        }
    }
}
