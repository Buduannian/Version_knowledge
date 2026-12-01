using System;

namespace movecard.Application.Contracts
{
    /// <summary>运动卡网络连接参数（替代原硬编码 IP）。</summary>
    public sealed class CardConnectionSettings
    {
        public CardConnectionSettings(string remoteIp, int remotePort, string localIp, int localPort)
        {
            if (string.IsNullOrWhiteSpace(remoteIp))
                throw new ArgumentException("远端 IP 不能为空", nameof(remoteIp));
            if (string.IsNullOrWhiteSpace(localIp))
                throw new ArgumentException("本地 IP 不能为空", nameof(localIp));
            if (remotePort <= 0 || remotePort > 65535)
                throw new ArgumentOutOfRangeException(nameof(remotePort));
            if (localPort <= 0 || localPort > 65535)
                throw new ArgumentOutOfRangeException(nameof(localPort));

            RemoteIp = remoteIp;
            RemotePort = remotePort;
            LocalIp = localIp;
            LocalPort = localPort;
        }

        public string RemoteIp { get; }
        public int RemotePort { get; }
        public string LocalIp { get; }
        public int LocalPort { get; }
    }
}
