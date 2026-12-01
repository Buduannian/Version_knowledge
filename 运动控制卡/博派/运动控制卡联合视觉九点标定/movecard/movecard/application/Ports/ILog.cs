using System;

namespace movecard.Application.Ports
{
    /// <summary>轻量日志端口。</summary>
    public interface ILog
    {
        void Info(string message);

        void Warn(string message, Exception exception = null);

        void Error(string message, Exception exception = null);
    }
}
