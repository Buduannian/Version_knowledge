using System.Collections.Generic;
using movecard.Domain.Motion;

namespace movecard.Application.Ports
{
    /// <summary>从图像提取轮廓点（图像坐标）。</summary>
    public interface IContourExtractor
    {
        IReadOnlyList<ImagePoint> ExtractContour(string imagePath);
    }
}
