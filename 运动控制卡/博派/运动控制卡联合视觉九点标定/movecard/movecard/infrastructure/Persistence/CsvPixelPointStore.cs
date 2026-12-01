using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Motion;

namespace movecard.Infrastructure.Persistence
{
    /// <summary>
    /// 像素点 CSV：每行 "row,col"，支持空格/制表符/分号分隔，
    /// 空行与 # 开头的注释行忽略。顺序需与九点取点顺序一致。
    /// </summary>
    internal sealed class CsvPixelPointStore : IPixelPointStore
    {
        public IReadOnlyList<ImagePoint> Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new CalibrationException("像素点文件路径为空");
            if (!File.Exists(path))
                throw new CalibrationException("像素点文件不存在：" + path);

            var points = new List<ImagePoint>();
            int lineNumber = 0;

            try
            {
                foreach (string rawLine in File.ReadAllLines(path))
                {
                    lineNumber++;
                    string line = rawLine.Trim();

                    if (line.Length == 0 || line.StartsWith("#"))
                        continue;

                    string[] parts = line.Split(
                        new[] { ',', ';', '\t', ' ' },
                        StringSplitOptions.RemoveEmptyEntries);

                    double row;
                    double col;

                    if (parts.Length < 2
                        || !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out row)
                        || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out col))
                    {
                        throw new CalibrationException(
                            "像素点文件第 " + lineNumber + " 行格式不正确：" + rawLine);
                    }

                    points.Add(new ImagePoint(row, col));
                }
            }
            catch (CalibrationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new CalibrationException(
                    "读取像素点文件失败：" + path,
                    points.Count,
                    null,
                    exception);
            }

            return points;
        }
    }
}
