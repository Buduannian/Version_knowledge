using System;
using System.Collections.Generic;
using movecard.Domain.Motion;

namespace movecard.Domain.Calibration
{
    /// <summary>一次标定的完整结果，可序列化、带版本与残差。</summary>
    public sealed class CalibrationData
    {
        public CalibrationData(
            int version,
            AffineMatrix affine,
            IReadOnlyList<PointPair> pairs,
            double rmsErrorMm,
            DateTime createdAtUtc,
            string source)
        {
            if (rmsErrorMm < 0)
                throw new ArgumentOutOfRangeException(nameof(rmsErrorMm), "残差不能为负");

            Version = version;
            Affine = affine;
            Pairs = pairs ?? throw new ArgumentNullException(nameof(pairs));
            RmsErrorMm = rmsErrorMm;
            CreatedAtUtc = createdAtUtc;
            Source = source ?? string.Empty;
        }

        public int Version { get; }
        public AffineMatrix Affine { get; }
        public IReadOnlyList<PointPair> Pairs { get; }
        public double RmsErrorMm { get; }
        public DateTime CreatedAtUtc { get; }
        public string Source { get; }

        public MachinePoint Map(ImagePoint imagePoint)
        {
            return Affine.Map(imagePoint);
        }
    }
}
