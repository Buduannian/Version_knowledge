using System;
using System.Collections.Generic;
using System.IO;
using HalconDotNet;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using VisionNamespace;

namespace movecard.Infrastructure.Halcon
{
    /// <summary>HDevelop 导出代码的适配器：文件路径 → 轮廓点（Row/Col）。</summary>
    internal sealed class HalconContourExtractor : IContourExtractor
    {
        public IReadOnlyList<ImagePoint> ExtractContour(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                throw new VisionException("ExtractContour", imagePath, "图片路径为空");
            if (!File.Exists(imagePath))
                throw new VisionException("ExtractContour", imagePath, "图片不存在：" + imagePath);

            HTuple rows = null;
            HTuple cols = null;

            try
            {
                var export = new HDevelopExport();
                var result = export.action(imagePath);

                rows = result.x; // x = Row
                cols = result.y; // y = Col

                double[] rowValues = rows.ToDArr();
                double[] colValues = cols.ToDArr();

                if (rowValues.Length != colValues.Length)
                    throw new VisionException("ExtractContour", imagePath, "轮廓 Row/Col 数量不一致");

                var points = new List<ImagePoint>(rowValues.Length);
                for (int i = 0; i < rowValues.Length; i++)
                {
                    points.Add(new ImagePoint(rowValues[i], colValues[i]));
                }

                return points;
            }
            catch (VisionException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new VisionException("ExtractContour", imagePath, "轮廓提取失败", exception);
            }
            finally
            {
                if (rows != null)
                    rows.Dispose();
                if (cols != null)
                    cols.Dispose();
            }
        }
    }
}
