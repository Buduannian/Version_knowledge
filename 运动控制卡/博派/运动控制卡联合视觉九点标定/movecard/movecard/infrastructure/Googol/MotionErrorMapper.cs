using movecard.Domain.Errors;

namespace movecard.Infrastructure.Googol
{
    /// <summary>GA_* 返回码 → 业务异常，保留厂商原始码便于现场排查。</summary>
    internal static class MotionErrorMapper
    {
        public static MotionException Map(int nativeCode, string operation, int axisNo = 0)
        {
            return new MotionException(
                MotionErrorCode.CardError,
                operation,
                operation + " 失败，错误码 " + nativeCode,
                axisNo,
                nativeCode);
        }
    }
}
