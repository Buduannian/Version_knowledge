using System;
using System.IO;
using HalconDotNet;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;

namespace movecard.Infrastructure.Halcon
{
    /// <summary>
    /// 兼容旧版：读取 Halcon 序列化的 HomMat2D 文件（只读）。
    /// 旧文件没有点对与残差，加载后 Pairs 为空、RmsErrorMm = 0。
    /// </summary>
    internal sealed class LegacyHomMatStore : ICalibrationStore
    {
        private readonly string _path;

        public LegacyHomMatStore(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        public bool Exists
        {
            get { return File.Exists(_path); }
        }

        public CalibrationData Load()
        {
            if (!File.Exists(_path))
                throw new CalibrationException("标定文件不存在：" + _path);

            HTuple fileHandle = null;
            HTuple serializedItem = null;
            HTuple homMat = null;

            try
            {
                HOperatorSet.OpenFile(_path, "input_binary", out fileHandle);
                HOperatorSet.FreadSerializedItem(fileHandle, out serializedItem);
                HOperatorSet.DeserializeHomMat2d(serializedItem, out homMat);

                double[] values = homMat.ToDArr();
                if (values.Length < 6)
                    throw new CalibrationException("HALCON 标定矩阵格式不正确：" + _path);

                var affine = new AffineMatrix(
                    values[0], values[1], values[2],
                    values[3], values[4], values[5]);

                return new CalibrationData(
                    version: 0,
                    affine: affine,
                    pairs: Array.Empty<PointPair>(),
                    rmsErrorMm: 0,
                    createdAtUtc: DateTime.UtcNow,
                    source: "HALCON legacy");
            }
            catch (CalibrationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new CalibrationException("读取 HALCON 标定文件失败：" + _path, 0, null, exception);
            }
            finally
            {
                if (homMat != null)
                    homMat.Dispose();
                if (serializedItem != null)
                    serializedItem.Dispose();
                if (fileHandle != null)
                    HOperatorSet.CloseFile(fileHandle);
            }
        }

        public void Save(CalibrationData data)
        {
            throw new NotSupportedException("旧版 HALCON 标定文件为只读");
        }
    }
}
