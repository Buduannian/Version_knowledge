using System;
using System.Collections.Generic;
using movecard.Application.Ports;
using movecard.Domain.Calibration;
using movecard.Domain.Errors;
using movecard.Domain.Motion;

namespace movecard.Application
{
    /// <summary>
    /// 标定用例：求解、加载、映射。当前标定数据保存在内存中，供视觉坐标转换使用。
    /// </summary>
    public sealed class CalibrationService
    {
        private readonly ICalibrationSolver _solver;
        private readonly ICalibrationStore _store;
        private readonly ILog _log;
        private volatile CalibrationData _current;

        public CalibrationService(ICalibrationSolver solver, ICalibrationStore store, ILog log)
        {
            _solver = solver ?? throw new ArgumentNullException(nameof(solver));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public bool HasCalibration
        {
            get { return _current != null; }
        }

        public CalibrationData Current
        {
            get { return _current; }
        }

        public CalibrationData Solve(IReadOnlyList<PointPair> pairs)
        {
            CalibrationData data = _solver.Solve(pairs);
            _store.Save(data);
            _current = data;
            _log.Info("标定完成：残差 " + data.RmsErrorMm.ToString("F4") + " mm");
            return data;
        }

        public CalibrationData Load()
        {
            CalibrationData data = _store.Load();
            _current = data;
            _log.Info("标定已加载：" + data.Source);
            return data;
        }

        /// <summary>直接采用一份外部得到的标定数据（如旧版 HALCON 文件）。</summary>
        public void Adopt(CalibrationData data)
        {
            _current = data ?? throw new ArgumentNullException(nameof(data));
            _log.Info("已采用标定数据：" + data.Source);
        }

        public MachinePoint Map(ImagePoint imagePoint)
        {
            CalibrationData data = _current;
            if (data == null)
                throw new CalibrationException("尚未加载标定数据，请先执行九点标定或读取标定文件");

            return data.Map(imagePoint);
        }
    }
}
