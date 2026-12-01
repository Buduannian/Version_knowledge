using System;
using System.Collections.Generic;
using System.IO;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using Newtonsoft.Json;

namespace movecard.Infrastructure.Persistence
{
    /// <summary>新格式：JSON（矩阵 + 点对 + 残差 + 时间 + 来源），带版本字段。</summary>
    internal sealed class JsonCalibrationStore : ICalibrationStore
    {
        private readonly string _path;

        public JsonCalibrationStore(string path)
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

            try
            {
                string json = File.ReadAllText(_path);
                CalibrationFileModel model = JsonConvert.DeserializeObject<CalibrationFileModel>(json);

                if (model == null || model.Matrix == null || model.Matrix.Length < 6)
                    throw new CalibrationException("标定文件格式不正确：" + _path);

                var pairs = new List<PointPair>();
                if (model.Pairs != null)
                {
                    foreach (PointPairModel pair in model.Pairs)
                    {
                        pairs.Add(new PointPair(
                            new ImagePoint(pair.Row, pair.Col),
                            new MachinePoint(pair.X, pair.Y)));
                    }
                }

                double[] m = model.Matrix;
                var affine = new AffineMatrix(m[0], m[1], m[2], m[3], m[4], m[5]);

                return new CalibrationData(
                    model.Version,
                    affine,
                    pairs,
                    model.RmsErrorMm,
                    model.CreatedAtUtc,
                    model.Source);
            }
            catch (CalibrationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new CalibrationException("读取标定文件失败：" + _path, 0, null, exception);
            }
        }

        public void Save(CalibrationData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            try
            {
                string directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                var model = new CalibrationFileModel
                {
                    Version = data.Version,
                    Matrix = data.Affine.ToArray(),
                    Pairs = new List<PointPairModel>(),
                    RmsErrorMm = data.RmsErrorMm,
                    CreatedAtUtc = data.CreatedAtUtc,
                    Source = data.Source
                };

                foreach (PointPair pair in data.Pairs)
                {
                    model.Pairs.Add(new PointPairModel
                    {
                        Row = pair.Image.Row,
                        Col = pair.Image.Col,
                        X = pair.Machine.X,
                        Y = pair.Machine.Y
                    });
                }

                File.WriteAllText(_path, JsonConvert.SerializeObject(model, Formatting.Indented));
            }
            catch (Exception exception)
            {
                throw new CalibrationException(
                    "保存标定文件失败：" + _path,
                    data.Pairs.Count,
                    data.RmsErrorMm,
                    exception);
            }
        }
    }

    internal sealed class CalibrationFileModel
    {
        public int Version { get; set; }
        public double[] Matrix { get; set; }
        public List<PointPairModel> Pairs { get; set; }
        public double RmsErrorMm { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public string Source { get; set; }
    }

    internal sealed class PointPairModel
    {
        public double Row { get; set; }
        public double Col { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }
}
