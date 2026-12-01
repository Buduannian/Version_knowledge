using System;
using System.IO;
using movecard.Application.Ports;

namespace movecard.Infrastructure.Logging
{
    /// <summary>按天滚动的轻量文件日志；写入失败不影响主流程。</summary>
    internal sealed class FileLog : ILog
    {
        private readonly object _sync = new object();
        private readonly string _directory;

        public FileLog(string directory)
        {
            _directory = directory ?? throw new ArgumentNullException(nameof(directory));
        }

        public void Info(string message)
        {
            Write("INFO", message, null);
        }

        public void Warn(string message, Exception exception = null)
        {
            Write("WARN", message, exception);
        }

        public void Error(string message, Exception exception = null)
        {
            Write("ERROR", message, exception);
        }

        private void Write(string level, string message, Exception exception)
        {
            lock (_sync)
            {
                try
                {
                    Directory.CreateDirectory(_directory);
                    string path = Path.Combine(_directory, DateTime.Now.ToString("yyyyMMdd") + ".log");

                    string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                  + " [" + level + "] " + message;

                    if (exception != null)
                        line += Environment.NewLine + exception;

                    File.AppendAllText(path, line + Environment.NewLine);
                }
                catch
                {
                    // 日志写入失败不抛出
                }
            }
        }
    }
}
