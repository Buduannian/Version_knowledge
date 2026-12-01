using movecard.Domain.Calibration;

namespace movecard.Application.Ports
{
    /// <summary>标定结果的持久化。</summary>
    public interface ICalibrationStore
    {
        bool Exists { get; }

        CalibrationData Load();

        void Save(CalibrationData data);
    }
}
