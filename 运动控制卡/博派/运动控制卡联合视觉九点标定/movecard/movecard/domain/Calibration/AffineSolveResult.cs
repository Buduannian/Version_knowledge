namespace movecard.Domain.Calibration
{
    /// <summary>仿射求解结果：矩阵 + 残差（mm）。</summary>
    public struct AffineSolveResult
    {
        public AffineSolveResult(AffineMatrix matrix, double rmsErrorMm)
        {
            Matrix = matrix;
            RmsErrorMm = rmsErrorMm;
        }

        public AffineMatrix Matrix { get; }
        public double RmsErrorMm { get; }
    }
}
