using System;

namespace movecard.Domain.Errors
{
    /// <summary>所有业务异常的基类，便于表现层统一兜底。</summary>
    public abstract class MoveCardException : Exception
    {
        protected MoveCardException(string message)
            : base(message)
        {
        }

        protected MoveCardException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
