using System;

namespace movecard.Domain.Errors
{
    /// <summary>程序/数据校验失败，携带可定位的段号与规则名。</summary>
    public sealed class ValidationException : MoveCardException
    {
        public ValidationException(
            string message,
            int? segmentIndex = null,
            string rule = "")
            : base(message)
        {
            SegmentIndex = segmentIndex;
            Rule = rule ?? string.Empty;
        }

        public int? SegmentIndex { get; }
        public string Rule { get; }
    }
}
