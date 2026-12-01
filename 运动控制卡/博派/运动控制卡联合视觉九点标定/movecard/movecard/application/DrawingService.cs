using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using movecard.Application.Contracts;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;

namespace movecard.Application
{
    /// <summary>
    /// 轮廓绘制用例：图像 → 轮廓点 → 标定映射 → 连续直线路径 → 运动服务。
    /// </summary>
    public sealed class DrawingService
    {
        private readonly IContourExtractor _extractor;
        private readonly CalibrationService _calibration;
        private readonly MotionService _motion;
        private readonly ILog _log;

        public DrawingService(
            IContourExtractor extractor,
            CalibrationService calibration,
            MotionService motion,
            ILog log)
        {
            _extractor = extractor ?? throw new ArgumentNullException(nameof(extractor));
            _calibration = calibration ?? throw new ArgumentNullException(nameof(calibration));
            _motion = motion ?? throw new ArgumentNullException(nameof(motion));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        /// <summary>执行绘制，返回实际发送的轮廓点数。</summary>
        public async Task<int> DrawAsync(string imagePath, MotionSpeed speed)
        {
            IReadOnlyList<ImagePoint> contour = _extractor.ExtractContour(imagePath);
            if (contour.Count == 0)
                throw new VisionException("ExtractContour", imagePath, "未检测到有效轮廓，请检查图像/阈值");

            var points = new List<MachinePoint>(contour.Count);
            foreach (ImagePoint imagePoint in contour)
            {
                points.Add(_calibration.Map(imagePoint));
            }

            var segments = new List<MotionSegment>();
            if (points.Count == 1)
            {
                segments.Add(new MotionSegment(SegmentKind.Line, points[0], points[0]));
            }
            else
            {
                for (int i = 1; i < points.Count; i++)
                {
                    segments.Add(new MotionSegment(SegmentKind.Line, points[i - 1], points[i]));
                }
            }

            await _motion.RunPathAsync(
                segments,
                speed,
                new RunPathOptions { StopRunningCoordinateFirst = true }).ConfigureAwait(false);

            _log.Info("绘制完成：轮廓点 " + points.Count);
            return points.Count;
        }
    }
}
