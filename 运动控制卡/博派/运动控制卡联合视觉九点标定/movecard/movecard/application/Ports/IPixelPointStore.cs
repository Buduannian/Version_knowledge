using System.Collections.Generic;
using movecard.Domain.Motion;

namespace movecard.Application.Ports
{
    /// <summary>读取 9 个像素点（Row/Col）的外部文件。</summary>
    public interface IPixelPointStore
    {
        IReadOnlyList<ImagePoint> Load(string path);
    }
}
