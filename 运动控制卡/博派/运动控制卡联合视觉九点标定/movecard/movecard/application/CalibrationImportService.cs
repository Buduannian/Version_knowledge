using System;
using System.Collections.Generic;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;

namespace movecard.Application
{
    /// <summary>
    /// 九点标定闭环（方案 A）：读取外部像素点文件，与已记录的机械点按顺序配对，
    /// 调用 CalibrationService 求解并持久化。
    /// </summary>
    public sealed class CalibrationImportService
    {
        private readonly IPixelPointStore _pixelPointStore;
        private readonly CalibrationService _calibration;
        private readonly ILog _log;

        public CalibrationImportService(
            IPixelPointStore pixelPointStore,
            CalibrationService calibration,
            ILog log)
        {
            _pixelPointStore = pixelPointStore ?? throw new ArgumentNullException(nameof(pixelPointStore));
            _calibration = calibration ?? throw new ArgumentNullException(nameof(calibration));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public CalibrationData SolveFromFile(string pixelPointFile, IReadOnlyList<MachinePoint> machinePoints)
        {
            if (machinePoints == null)
                throw new ArgumentNullException(nameof(machinePoints));

            IReadOnlyList<ImagePoint> pixels = _pixelPointStore.Load(pixelPointFile);

            if (pixels.Count != machinePoints.Count)
            {
                throw new CalibrationException(
                    "像素点数(" + pixels.Count + ")与机械点数(" + machinePoints.Count + ")不一致",
                    Math.Min(pixels.Count, machinePoints.Count));
            }

            if (pixels.Count < 3)
                throw new CalibrationException("标定至少需要 3 个点对", pixels.Count);

            var pairs = new List<PointPair>(pixels.Count);
            for (int i = 0; i < pixels.Count; i++)
            {
                pairs.Add(new PointPair(pixels[i], machinePoints[i]));
            }

            CalibrationData data = _calibration.Solve(pairs);
            _log.Info("九点标定文件求解完成：" + pixelPointFile);
            return data;
        }
    }
}
