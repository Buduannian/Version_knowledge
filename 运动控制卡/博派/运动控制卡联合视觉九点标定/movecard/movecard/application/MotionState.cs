namespace movecard.Application
{
    /// <summary>整机运动状态。</summary>
    public enum MotionState
    {
        Closed = 0,
        Idle = 1,
        Homing = 2,
        Running = 3,
        Jogging = 4,
        Fault = 5
    }
}
