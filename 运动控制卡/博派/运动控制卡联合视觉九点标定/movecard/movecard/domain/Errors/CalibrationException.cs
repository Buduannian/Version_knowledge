using System;

namespace movecard.Domain.Errors
{
    /// <summary>标定求解或存取失败。</summary>
    public sealed class CalibrationException : MoveCardException
    {
        public CalibrationException(
            string message,
            int pointCount = 0,
            double? rmsErrorMm = null,
            Exception innerException = null)
            : base(message, innerException)
        {
            PointCount = pointCount;
            RmsErrorMm = rmsErrorMm;
        }

        public int PointCount { get; }
        public double? RmsErrorMm { get; }
    }
}
