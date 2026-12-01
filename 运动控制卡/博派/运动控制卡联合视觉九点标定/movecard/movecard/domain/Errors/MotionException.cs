using System;

namespace movecard.Domain.Errors
{
    public enum MotionErrorCode
    {
        CardNotOpen = 0,
        CardError = 1,
        Timeout = 2,
        Cancelled = 3,
        LimitTriggered = 4,
        InvalidState = 5
    }

    /// <summary>运动控制相关错误，适配器保留厂商原始错误码。</summary>
    public sealed class MotionException : MoveCardException
    {
        public MotionException(
            MotionErrorCode code,
            string operation,
            string message,
            int axisNo = 0,
            int nativeErrorCode = 0,
            Exception innerException = null)
            : base(message, innerException)
        {
            Code = code;
            Operation = operation ?? string.Empty;
            AxisNo = axisNo;
            NativeErrorCode = nativeErrorCode;
        }

        public MotionErrorCode Code { get; }
        public string Operation { get; }
        public int AxisNo { get; }
        public int NativeErrorCode { get; }
    }
}
