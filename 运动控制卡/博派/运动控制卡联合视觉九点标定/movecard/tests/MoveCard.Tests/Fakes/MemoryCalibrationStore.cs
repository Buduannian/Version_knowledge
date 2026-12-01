using movecard.Application.Ports;
using movecard.Domain.Calibration;

namespace MoveCard.Tests.Fakes
{
    internal sealed class MemoryCalibrationStore : ICalibrationStore
    {
        private CalibrationData _data;

        public bool Exists
        {
            get { return _data != null; }
        }

        public CalibrationData Load()
        {
            return _data;
        }

        public void Save(CalibrationData data)
        {
            _data = data;
        }
    }
}
