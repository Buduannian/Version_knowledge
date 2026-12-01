using System;

namespace movecard.Domain.Errors
{
    /// <summary>视觉处理失败（读图、轮廓提取等）。</summary>
    public sealed class VisionException : MoveCardException
    {
        public VisionException(
            string stage,
            string imagePath,
            string message,
            Exception innerException = null)
            : base(message, innerException)
        {
            Stage = stage ?? string.Empty;
            ImagePath = imagePath ?? string.Empty;
        }

        public string Stage { get; }
        public string ImagePath { get; }
    }
}
