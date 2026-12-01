using System;

namespace movecard.Domain.Errors
{
    /// <summary>配置读取/解析失败。</summary>
    public sealed class ConfigurationException : MoveCardException
    {
        public ConfigurationException(
            string message,
            string key = "",
            string filePath = "",
            Exception innerException = null)
            : base(message, innerException)
        {
            Key = key ?? string.Empty;
            FilePath = filePath ?? string.Empty;
        }

        public string Key { get; }
        public string FilePath { get; }
    }
}
