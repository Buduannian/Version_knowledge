using movecard.Domain.Motion;

namespace movecard.Domain.Calibration
{
    /// <summary>一组标定点对：图像坐标 ↔ 机械坐标。</summary>
    public struct PointPair
    {
        public PointPair(ImagePoint image, MachinePoint machine)
        {
            Image = image;
            Machine = machine;
        }

        public ImagePoint Image { get; }
        public MachinePoint Machine { get; }
    }
}
