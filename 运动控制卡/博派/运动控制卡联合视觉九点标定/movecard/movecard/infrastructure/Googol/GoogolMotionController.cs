using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using movecard.Application.Contracts;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Geometry;
using movecard.Domain.Motion;
using movecard.Domain.Programs;
using TCrdPrm = MultiCardCS.MultiCardCS.TCrdPrm;
using TJogPrm = MultiCardCS.MultiCardCS.TJogPrm;
using TTrapPrm = MultiCardCS.MultiCardCS.TTrapPrm;

namespace movecard.Infrastructure.Googol
{
    /// <summary>
    /// 固高 GA_* 运动卡适配器。
    /// M3a 阶段仅接线 Open/Close/Reset/GetStatus/Stop；
    /// 点动、回原、插补分别在 M3b/M3c/M3d 接入。
    /// </summary>
    internal sealed class GoogolMotionController : IMotionController
    {
        private const double DefaultLeadMm = 4.0;
        private const double DefaultPulsesPerRev = 6400.0;
        private const double HomeVelocityPulsePerMs = 80.0;
        private static readonly TimeSpan PointMoveTimeout = TimeSpan.FromSeconds(100);
        private static readonly TimeSpan HomeTimeout = TimeSpan.FromSeconds(3);

        private readonly MultiCardCS.MultiCardCS _card;
        private readonly CardCommandQueue _queue;
        private readonly UnitConversionMode _mode;
        private readonly object _conversionSync = new object();
        private readonly Dictionary<int, UnitConversion> _conversions = new Dictionary<int, UnitConversion>();
        private readonly JogVelocityState _jogState = new JogVelocityState();

        private bool _isOpen;
        private volatile bool _disposed;

        public GoogolMotionController(UnitConversionMode mode)
        {
            _mode = mode;
            _card = new MultiCardCS.MultiCardCS();
            _queue = new CardCommandQueue();
        }

        public void Open(CardConnectionSettings settings, IReadOnlyList<AxisConfig> axes)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                if (_isOpen)
                    throw new MotionException(MotionErrorCode.InvalidState, "Open", "板卡已经打开");

                lock (_conversionSync)
                {
                    _conversions.Clear();
                    if (axes != null)
                    {
                        foreach (AxisConfig axis in axes)
                        {
                            _conversions[axis.AxisNo] = axis.CreateUnitConversion(_mode);
                        }
                    }
                }

                int code = _card.GA_Open(
                    1,
                    settings.RemoteIp,
                    (ushort)settings.RemotePort,
                    settings.LocalIp,
                    (ushort)settings.LocalPort);

                if (code != 0)
                    throw MotionErrorMapper.Map(code, "GA_Open");

                _isOpen = true;

                try
                {
                    Check(_card.GA_Reset(), "GA_Reset", 0);
                    ConfigureLimits();
                    PrepareCoordinateSystem();
                }
                catch
                {
                    // 配置失败时回到干净状态，避免"半开"状态
                    _card.GA_Close();
                    _isOpen = false;
                    throw;
                }
            });
        }

        public void Close()
        {
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                if (!_isOpen)
                    throw new MotionException(MotionErrorCode.CardNotOpen, "GA_Close", "板卡未打开");

                int code = _card.GA_Close();
                if (code != 0)
                    throw MotionErrorMapper.Map(code, "GA_Close");

                _isOpen = false;
            });
        }

        public void Reset()
        {
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("GA_Reset");

                int code = _card.GA_Reset();
                if (code != 0)
                    throw MotionErrorMapper.Map(code, "GA_Reset");
            });
        }

        public MotionStatus GetStatus()
        {
            return _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("GetStatus");

                var axes = new List<AxisStatus>(3);
                bool isMoving = false;
                int clock = 0;

                for (int axisNo = 1; axisNo <= 3; axisNo++)
                {
                    double positionPulse = 0;
                    double velocityPulsePerMs = 0;

                    int code = _card.GA_GetPrfPos((short)axisNo, ref positionPulse, 1, ref clock);
                    if (code != 0)
                        throw MotionErrorMapper.Map(code, "GA_GetPrfPos", axisNo);

                    code = _card.GA_GetPrfVel((short)axisNo, ref velocityPulsePerMs, 1, ref clock);
                    if (code != 0)
                        throw MotionErrorMapper.Map(code, "GA_GetPrfVel", axisNo);

                    UnitConversion conversion = ConversionFor(axisNo);
                    double positionMm = conversion.PulseToMm(positionPulse);
                    double velocityMmPerSec = conversion.PulsePerMsToMmPerSec(velocityPulsePerMs);

                    if (Math.Abs(velocityPulsePerMs) > 1e-9)
                        isMoving = true;

                    // 限位/原点的 DI 映射尚未统一（见 M3c），先返回 false，避免给出错误状态
                    axes.Add(new AxisStatus(axisNo, positionMm, velocityMmPerSec, false, false, false));
                }

                return new MotionStatus(axes, isMoving, false);
            });
        }

        public async Task HomeAsync(int axisNo, CancellationToken cancellationToken)
        {
            if (axisNo < 1 || axisNo > 3)
                throw new ArgumentOutOfRangeException(nameof(axisNo));

            try
            {
                await HomeCoreAsync(axisNo, cancellationToken);
            }
            catch
            {
                // 回原失败/取消时先停轴再上抛，避免异常路径上轴仍在运动
                StopAxisBestEffort(axisNo);
                throw;
            }
        }

        /// <summary>回原流程与迁移前 homeSmart 完全一致，包括预移动距离与传感器判断顺序。</summary>
        private async Task HomeCoreAsync(int axisNo, CancellationToken cancellationToken)
        {
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("HomeAsync");
                Check(_card.GA_HomeStop((short)axisNo), "GA_HomeStop", axisNo);
            });

            if (IsHome(axisNo))
            {
                await HomeMoveAsync(axisNo, 12800, cancellationToken);
            }
            else if (IsHomeNegative(axisNo))
            {
                await HomeMoveAsync(axisNo, 25000, cancellationToken);
            }
            else if (IsHomePositive(axisNo))
            {
                await HomeMoveAsync(axisNo, -96000, cancellationToken);
            }
            else
            {
                await HomeMoveAsync(axisNo, -100000, cancellationToken);

                if (IsHomeNegative(axisNo))
                {
                    StopAxis(axisNo);
                    await HomeMoveAsync(axisNo, 25000, cancellationToken);
                }
                else if (IsHome(axisNo))
                {
                    StopAxis(axisNo);
                    await HomeMoveAsync(axisNo, 12800, cancellationToken);
                }
            }

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("HomeAsync");
                Check(_card.GA_HomeStart((short)axisNo), "GA_HomeStart", axisNo);
            });

            await WaitHomeFinishedAsync(axisNo, cancellationToken);

            short count = 0;
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("HomeAsync");
                // 保留迁移前行为：任何轴回原后都清零第 3 轴计数器（已知缺陷，待接线确认后修复）
                Check(_card.GA_ZeroPos((short)3, count), "GA_ZeroPos", axisNo);
            });
        }

        private async Task HomeMoveAsync(int axisNo, int relativePositionPulse, CancellationToken cancellationToken)
        {
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("HomeMove");

                Check(_card.GA_AxisOn((short)axisNo), "GA_AxisOn", axisNo);

                TTrapPrm trapPrm = new TTrapPrm();
                trapPrm.acc = 0.5;
                trapPrm.dec = 0.5;
                trapPrm.velStart = 0;
                trapPrm.smoothTime = 0;

                Check(_card.GA_PrfTrap((short)axisNo), "GA_PrfTrap", axisNo);
                Check(_card.GA_SetTrapPrm((short)axisNo, ref trapPrm), "GA_SetTrapPrm", axisNo);
                Check(_card.GA_SetVel((short)axisNo, HomeVelocityPulsePerMs), "GA_SetVel", axisNo);

                double currentPulse = 0;
                int clock = 0;
                Check(_card.GA_GetPrfPos((short)axisNo, ref currentPulse, 1, ref clock), "GA_GetPrfPos", axisNo);

                Check(_card.GA_SetPos((short)axisNo, (int)currentPulse + relativePositionPulse), "GA_SetPos", axisNo);
                Check(_card.GA_Update(1 << (axisNo - 1)), "GA_Update", axisNo);
            });

            await WaitArrivedAsync(axisNo, cancellationToken);
        }

        private async Task WaitArrivedAsync(int axisNo, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            int axisStatus = 0;
            int clock = 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _queue.Invoke(() =>
                {
                    ThrowIfDisposed();
                    RequireOpen("WaitArrived");
                    Check(_card.GA_GetSts((short)axisNo, ref axisStatus, 1, ref clock), "GA_GetSts", axisNo);
                });

                if ((axisStatus & MultiCardCS.MultiCardCS.AXIS_STATUS_ARRIVE) != 0)
                    return;

                if (stopwatch.Elapsed > PointMoveTimeout)
                {
                    throw new MotionException(
                        MotionErrorCode.Timeout,
                        "WaitArrived",
                        "轴 " + axisNo + " 点位运动超时（" + (int)PointMoveTimeout.TotalSeconds + "s）",
                        axisNo);
                }

                await Task.Delay(1, cancellationToken);
            }
        }

        private async Task WaitHomeFinishedAsync(int axisNo, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            short homeStatus = 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _queue.Invoke(() =>
                {
                    ThrowIfDisposed();
                    RequireOpen("WaitHomeFinished");
                    Check(_card.GA_HomeGetSts((short)axisNo, ref homeStatus), "GA_HomeGetSts", axisNo);
                });

                if (homeStatus == 2)
                    return;

                if (stopwatch.Elapsed > HomeTimeout)
                {
                    throw new MotionException(
                        MotionErrorCode.Timeout,
                        "WaitHomeFinished",
                        "轴 " + axisNo + " 回原超时（" + (int)HomeTimeout.TotalSeconds + "s）",
                        axisNo);
                }

                await Task.Delay(1, cancellationToken);
            }
        }

        private bool IsHome(int axisNo)
        {
            return ReadDiBit(3, axisNo - 1);
        }

        private bool IsHomePositive(int axisNo)
        {
            return ReadDiBit(0, axisNo - 1);
        }

        private bool IsHomeNegative(int axisNo)
        {
            return ReadDiBit(1, axisNo - 1);
        }

        private bool ReadDiBit(int module, int bit)
        {
            return _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("ReadDi");

                int value = 0;
                Check(_card.GA_GetDiRaw((short)module, ref value), "GA_GetDiRaw", module);

                return (value & (1 << bit)) != 0;
            });
        }

        private void StopAxis(int axisNo)
        {
            int mask = 1 << (axisNo - 1);

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("StopAxis");
                Check(_card.GA_Stop(mask, mask), "GA_Stop", axisNo);
            });
        }

        private void StopAxisBestEffort(int axisNo)
        {
            try
            {
                StopAxis(axisNo);
            }
            catch
            {
                // 取消失败不覆盖原始取消异常
            }
        }

        private static void Check(int code, string operation, int axisNo)
        {
            if (code != 0)
                throw MotionErrorMapper.Map(code, operation, axisNo);
        }

        public void StartJog(int axisNo, double velocityMmPerSec)
        {
            UnitConversion conversion = ConversionFor(axisNo);
            double velocityPulsePerMs = conversion.MmPerSecToPulsePerMs(velocityMmPerSec);

            // 先登记期望速度，再入队。若松手先到，StopAll 会清零；启动指令执行时读到 0 直接跳过。
            _jogState.Set(axisNo, velocityPulsePerMs);

            _queue.Invoke(() => ApplyJog(axisNo));
        }

        public void StopAll()
        {
            _jogState.ClearAll();

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();

                int code = _card.GA_Stop(0xFFFF, 0xFFFF);
                if (code != 0)
                    throw MotionErrorMapper.Map(code, "GA_Stop");
            });
        }

        public Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            CancellationToken cancellationToken)
        {
            return RunPathAsync(path, speed, null, cancellationToken);
        }

        public async Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            RunPathOptions options,
            CancellationToken cancellationToken)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));

            var linePoints = new List<MachinePoint>();

            try
            {
                if (options != null && options.StopRunningCoordinateFirst)
                {
                    await EnsureCoordinateIdleAsync(cancellationToken).ConfigureAwait(false);
                }

                foreach (MotionSegment segment in path)
                {
                    if (segment == null)
                        throw new ArgumentException("轨迹段不能为 null", nameof(path));

                    cancellationToken.ThrowIfCancellationRequested();

                    switch (segment.Kind)
                    {
                        case SegmentKind.Line:
                            // 连续直线点合并为一次 CRD 下发；重复点只保留一次
                            AddLinePoint(linePoints, segment.Start);
                            AddLinePoint(linePoints, segment.End);
                            break;
                        case SegmentKind.Arc:
                            await FlushLinePointsAsync(linePoints, speed, cancellationToken).ConfigureAwait(false);
                            linePoints.Clear();
                            await RunArcAsync(segment, speed, cancellationToken).ConfigureAwait(false);
                            break;
                        case SegmentKind.Dwell:
                            await FlushLinePointsAsync(linePoints, speed, cancellationToken).ConfigureAwait(false);
                            linePoints.Clear();
                            break;
                        default:
                            throw new MotionException(
                                MotionErrorCode.InvalidState,
                                "RunPath",
                                "不支持的段类型 " + segment.Kind);
                    }
                }

                await FlushLinePointsAsync(linePoints, speed, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                StopAxesBestEffort(1, 2);
                throw;
            }
        }

        /// <summary>把累积的直线点一次性下发并等待完成（对应迁移前 LineInterpolationPath 的批量下发）。</summary>
        private async Task FlushLinePointsAsync(
            List<MachinePoint> points,
            MotionSpeed speed,
            CancellationToken cancellationToken)
        {
            if (points.Count == 0)
                return;

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("RunPath");
                PrepareInterpolation();

                double velocityPulsePerMs = VelocityPulsePerMs(speed);
                double accelerationPulsePerMs2 = AccelerationPulsePerMs2(speed);
                int segNum = 0;

                foreach (MachinePoint point in points)
                {
                    Check(_card.GA_LnXY(
                        1,
                        MmToPulse(1, point.X),
                        MmToPulse(2, point.Y),
                        velocityPulsePerMs,
                        accelerationPulsePerMs2,
                        0,
                        0,
                        segNum++), "GA_LnXY", 1);
                }

                Check(_card.GA_CrdData(1, 0, 0), "GA_CrdData", 0);
                Check(_card.GA_CrdStart(1, 0), "GA_CrdStart", 0);
            });

            await WaitCoordinateFinishedAsync(cancellationToken).ConfigureAwait(false);
        }

        private static void AddLinePoint(List<MachinePoint> points, MachinePoint point)
        {
            if (points.Count > 0)
            {
                MachinePoint last = points[points.Count - 1];
                if (last.X == point.X && last.Y == point.Y)
                    return;
            }

            points.Add(point);
        }

        /// <summary>迁移前 LineInterpolationPath 的"下发前清状态"：若坐标系仍在运行则停轴，最长等待 2s。</summary>
        private async Task EnsureCoordinateIdleAsync(CancellationToken cancellationToken)
        {
            short runStatus = 0;
            int currentSegment = 0;
            short fifoInfo = 0;

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("EnsureCoordinateIdle");
                Check(_card.GA_CrdStatus(1, ref runStatus, ref currentSegment, fifoInfo), "GA_CrdStatus", 0);
            });

            if (runStatus == 0)
                return;

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("EnsureCoordinateIdle");
                Check(_card.GA_Stop(0x0003, 0x0003), "GA_Stop", 0);
            });

            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < 2000)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _queue.Invoke(() =>
                {
                    ThrowIfDisposed();
                    RequireOpen("EnsureCoordinateIdle");
                    Check(_card.GA_CrdStatus(1, ref runStatus, ref currentSegment, fifoInfo), "GA_CrdStatus", 0);
                });

                if (runStatus == 0)
                    return;

                await Task.Delay(5, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>单点直线移动，用于圆弧前"走到较近端点"。</summary>
        private async Task RunSingleTargetAsync(
            MachinePoint target,
            MotionSpeed speed,
            CancellationToken cancellationToken)
        {
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("RunSingleTarget");
                PrepareInterpolation();

                Check(_card.GA_LnXY(
                    1,
                    MmToPulse(1, target.X),
                    MmToPulse(2, target.Y),
                    VelocityPulsePerMs(speed),
                    AccelerationPulsePerMs2(speed),
                    0,
                    0,
                    0), "GA_LnXY", 1);

                Check(_card.GA_CrdData(1, 0, 0), "GA_CrdData", 0);
                Check(_card.GA_CrdStart(1, 0), "GA_CrdStart", 0);
            });

            await WaitCoordinateFinishedAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <summary>圆弧段：逐行迁移 ArcInterpolation（含起终点选择、共线判定、方向经验值）。</summary>
        private async Task RunArcAsync(MotionSegment segment, MotionSpeed speed, CancellationToken cancellationToken)
        {
            if (!segment.ArcMid.HasValue)
                throw new MotionException(MotionErrorCode.InvalidState, "RunArc", "圆弧段缺少中间点");

            MachinePoint point0 = segment.Start;
            MachinePoint point1 = segment.ArcMid.Value;
            MachinePoint point2 = segment.End;

            // ===== 1. 读取当前位置，判断从哪头开始画弧 =====
            double currentXmm = 0;
            double currentYmm = 0;

            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("RunArc");

                double currentX = 0;
                double currentY = 0;
                int clock = 0;

                Check(_card.GA_GetPrfPos(1, ref currentX, 1, ref clock), "GA_GetPrfPos", 1);
                Check(_card.GA_GetPrfPos(2, ref currentY, 1, ref clock), "GA_GetPrfPos", 2);

                currentXmm = ConversionFor(1).PulseToMm(currentX);
                currentYmm = ConversionFor(2).PulseToMm(currentY);
            });

            double distToStart = Math.Sqrt(Math.Pow(currentXmm - point0.X, 2) + Math.Pow(currentYmm - point0.Y, 2));
            double distToEnd = Math.Sqrt(Math.Pow(currentXmm - point2.X, 2) + Math.Pow(currentYmm - point2.Y, 2));

            MachinePoint startPoint;
            MachinePoint midPoint;
            MachinePoint endPoint;

            // 容差 0.2mm，与迁移前一致
            if (distToStart < 0.2)
            {
                startPoint = point0;
                midPoint = point1;
                endPoint = point2;
            }
            else if (distToEnd < 0.2)
            {
                startPoint = point2;
                midPoint = point1;
                endPoint = point0;
            }
            else
            {
                bool moveToStart = distToStart < distToEnd;
                await RunSingleTargetAsync(moveToStart ? point0 : point2, speed, cancellationToken)
                    .ConfigureAwait(false);

                if (moveToStart)
                {
                    startPoint = point0;
                    midPoint = point1;
                    endPoint = point2;
                }
                else
                {
                    startPoint = point2;
                    midPoint = point1;
                    endPoint = point0;
                }
            }

            // ===== 2. 计算圆心与方向（顺序与迁移前一致） =====
            var center = CircleSolver.Center(
                point0.X, point0.Y,
                point1.X, point1.Y,
                point2.X, point2.Y);

            double cross = (midPoint.X - startPoint.X) * (endPoint.Y - startPoint.Y)
                         - (midPoint.Y - startPoint.Y) * (endPoint.X - startPoint.X);

            if (Math.Abs(cross) < 1e-9)
            {
                throw new MotionException(
                    MotionErrorCode.InvalidState,
                    "RunArc",
                    "三点共线，无法圆弧插补");
            }

            short circleDirection = cross > 0 ? (short)0 : (short)1;

            // ===== 3. 下发插补数据 =====
            _queue.Invoke(() =>
            {
                ThrowIfDisposed();
                RequireOpen("RunArc");
                PrepareInterpolation();

                int xPosition = MmToPulse(1, endPoint.X);
                int yPosition = MmToPulse(2, endPoint.Y);

                double centerOffsetX = center.X - startPoint.X;
                double centerOffsetY = center.Y - startPoint.Y;

                int xCenter = MmToPulse(1, centerOffsetX);
                int yCenter = MmToPulse(2, centerOffsetY);

                Check(_card.GA_ArcXYC(
                    1,
                    xPosition,
                    yPosition,
                    xCenter,
                    yCenter,
                    circleDirection,
                    VelocityPulsePerMs(speed),
                    AccelerationPulsePerMs2(speed),
                    0,
                    0,
                    0), "GA_ArcXYC", 1);

                Check(_card.GA_CrdData(1, 0, 0), "GA_CrdData", 0);
                Check(_card.GA_CrdStart(1, 0), "GA_CrdStart", 0);
            });

            await WaitCoordinateFinishedAsync(cancellationToken).ConfigureAwait(false);
        }

        private async Task WaitCoordinateFinishedAsync(CancellationToken cancellationToken)
        {
            short runStatus = 0;
            int currentSegment = 0;
            short fifoInfo = 0;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _queue.Invoke(() =>
                {
                    ThrowIfDisposed();
                    RequireOpen("WaitCoordinateFinished");
                    Check(_card.GA_CrdStatus(1, ref runStatus, ref currentSegment, fifoInfo), "GA_CrdStatus", 0);
                });

                if ((runStatus & MultiCardCS.MultiCardCS.CRDSYS_STATUS_FIFO_FINISH_0)
                    == MultiCardCS.MultiCardCS.CRDSYS_STATUS_FIFO_FINISH_0)
                {
                    return;
                }

                await Task.Delay(1, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>逐行迁移 InitLimits：轴号、DI 模块、索引、电平与使能标志保持原值。</summary>
        private void ConfigureLimits()
        {
            Check(_card.GA_SetHardLimP(1, 1, 0, 1), "GA_SetHardLimP", 1);
            Check(_card.GA_SetHardLimN(1, 1, 0, 0), "GA_SetHardLimN", 1);
            Check(_card.GA_SetLmtSnsSingle(1, 0, 0), "GA_SetLmtSnsSingle", 1);
            Check(_card.GA_LmtsOn(1, -1), "GA_LmtsOn", 1);

            Check(_card.GA_SetHardLimP(2, 1, 0, 3), "GA_SetHardLimP", 2);
            Check(_card.GA_SetHardLimN(2, 1, 0, 2), "GA_SetHardLimN", 2);
            Check(_card.GA_SetLmtSnsSingle(2, 0, 0), "GA_SetLmtSnsSingle", 2);
            Check(_card.GA_LmtsOn(2, -1), "GA_LmtsOn", 2);

            Check(_card.GA_SetHardLimP(3, 1, 0, 5), "GA_SetHardLimP", 3);
            Check(_card.GA_SetHardLimN(3, 1, 0, 4), "GA_SetHardLimN", 3);
            Check(_card.GA_SetLmtSnsSingle(3, 0, 0), "GA_SetLmtSnsSingle", 3);
            Check(_card.GA_LmtsOn(3, -1), "GA_LmtsOn", 3);

            Check(_card.GA_StepSns(6), "GA_StepSns", 0);
            Check(_card.GA_HomeSns(0), "GA_HomeSns", 0);
        }

        /// <summary>迁移前 Create_xyz：建立 XYZ 坐标系。</summary>
        private void PrepareCoordinateSystem()
        {
            TCrdPrm crdPrm;
            crdPrm.dimension = 3;
            crdPrm.profile = new short[32];
            crdPrm.profile[0] = 1;
            crdPrm.profile[1] = 2;
            crdPrm.profile[2] = 3;
            crdPrm.synVelMax = 100;
            crdPrm.synAccMax = 0.2;
            crdPrm.evenTime = 0;
            crdPrm.setOriginFlag = 1;
            crdPrm.originPos = new int[32];
            crdPrm.originPos[0] = 0;
            crdPrm.originPos[1] = 0;
            crdPrm.originPos[2] = 0;

            Check(_card.GA_SetCrdPrm(1, ref crdPrm), "GA_SetCrdPrm", 0);
        }

        /// <summary>Create_xyz → CrdClear → AxisOn，保持迁移前的调用顺序。</summary>
        private void PrepareInterpolation()
        {
            PrepareCoordinateSystem();

            Check(_card.GA_CrdClear(1, 0), "GA_CrdClear", 0);
            Check(_card.GA_AxisOn(1), "GA_AxisOn", 1);
            Check(_card.GA_AxisOn(2), "GA_AxisOn", 2);
        }

        private int MmToPulse(int axisNo, double mm)
        {
            return (int)Math.Round(ConversionFor(axisNo).MmToPulse(mm));
        }

        private double VelocityPulsePerMs(MotionSpeed speed)
        {
            return ConversionFor(1).MmPerSecToPulsePerMs(speed.VelocityMmPerSec);
        }

        private double AccelerationPulsePerMs2(MotionSpeed speed)
        {
            return ConversionFor(1).MmPerSec2ToPulsePerMs2(speed.AccelerationMmPerSec2);
        }

        private void StopAxesBestEffort(params int[] axes)
        {
            int mask = 0;
            foreach (int axis in axes)
            {
                mask |= 1 << (axis - 1);
            }

            try
            {
                _queue.Invoke(() => _card.GA_Stop(mask, mask));
            }
            catch
            {
                // 错误路径上的停轴尽力而为
            }
        }

        public void EmergencyStop()
        {
            _jogState.ClearAll();

            // 安全相关：任何异常都不向上抛，尽力停轴
            try
            {
                _queue.Invoke(() => _card.GA_Stop(0xFFFF, 0xFFFF));
            }
            catch
            {
                // ignored
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            try
            {
                _queue.Invoke(() =>
                {
                    if (_isOpen)
                    {
                        _card.GA_Close();
                        _isOpen = false;
                    }
                });
            }
            catch
            {
                // 退出阶段不再抛异常
            }

            _queue.Dispose();
        }

        private void ApplyJog(int axisNo)
        {
            ThrowIfDisposed();
            RequireOpen("StartJog");

            double velocityPulsePerMs = _jogState.Get(axisNo);
            if (Math.Abs(velocityPulsePerMs) < 1e-9)
                return; // 松手先到，取消启动

            TJogPrm jogPrm = new TJogPrm();
            jogPrm.dSmooth = 0;
            jogPrm.dAcc = 0.5;
            jogPrm.dDec = 0.5;

            int code = _card.GA_PrfJog((short)axisNo);
            if (code != 0)
                throw MotionErrorMapper.Map(code, "GA_PrfJog", axisNo);

            code = _card.GA_AxisOn((short)axisNo);
            if (code != 0)
                throw MotionErrorMapper.Map(code, "GA_AxisOn", axisNo);

            code = _card.GA_SetJogPrm((short)axisNo, ref jogPrm);
            if (code != 0)
                throw MotionErrorMapper.Map(code, "GA_SetJogPrm", axisNo);

            code = _card.GA_SetVel((short)axisNo, velocityPulsePerMs);
            if (code != 0)
                throw MotionErrorMapper.Map(code, "GA_SetVel", axisNo);

            code = _card.GA_Update(1 << (axisNo - 1));
            if (code != 0)
                throw MotionErrorMapper.Map(code, "GA_Update", axisNo);
        }

        private UnitConversion ConversionFor(int axisNo)
        {
            lock (_conversionSync)
            {
                UnitConversion conversion;
                if (_conversions.TryGetValue(axisNo, out conversion))
                    return conversion;
            }

            // 未配置的轴沿用迁移前的默认参数，避免状态刷新中断
            return new UnitConversion(DefaultLeadMm, DefaultPulsesPerRev, _mode);
        }

        private void RequireOpen(string operation)
        {
            if (!_isOpen)
                throw new MotionException(MotionErrorCode.CardNotOpen, operation, "板卡未打开");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(GoogolMotionController));
        }
    }
}
