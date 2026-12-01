namespace movecard.Application.Contracts
{
    /// <summary>轨迹下发选项。</summary>
    public sealed class RunPathOptions
    {
        /// <summary>
        /// 下发前若坐标系仍在运行，先停轴并等待其停止（最长 2s）。
        /// 绘制路径用它在覆盖上一次未完成的轨迹。
        /// </summary>
        public bool StopRunningCoordinateFirst { get; set; }
    }
}
