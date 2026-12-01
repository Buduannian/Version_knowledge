using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using movecard.Application.Contracts;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using movecard.Domain.Motion;
using movecard.Domain.Programs;

namespace movecard.Application
{
    /// <summary>
    /// 运动用例入口：维护状态机、保证同一时刻只有一个运动任务、
    /// 把停止/取消信号贯穿到适配器的等待循环。
    /// </summary>
    public sealed class MotionService : IDisposable
    {
        private readonly IMotionController _controller;
        private readonly ILog _log;
        private readonly object _sync = new object();

        private MotionState _state = MotionState.Closed;
        private CancellationTokenSource _operationCts;
        private int _generation;

        public MotionService(IMotionController controller, ILog log)
        {
            _controller = controller ?? throw new ArgumentNullException(nameof(controller));
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public MotionState State
        {
            get
            {
                lock (_sync)
                {
                    return _state;
                }
            }
        }

        public void Open(CardConnectionSettings settings, IReadOnlyList<AxisConfig> axes)
        {
            lock (_sync)
            {
                if (_state != MotionState.Closed && _state != MotionState.Idle)
                    throw new MotionException(MotionErrorCode.InvalidState, "Open", "当前状态不允许打开板卡：" + _state);
            }

            _controller.Open(settings, axes);
            SetState(MotionState.Idle);
            _log.Info("板卡已打开");
        }

        public void Close()
        {
            Stop();
            _controller.Close();
            SetState(MotionState.Closed);
            _log.Info("板卡已关闭");
        }

        public MotionStatus GetStatus()
        {
            return _controller.GetStatus();
        }

        public async Task HomeAsync(int axisNo)
        {
            int generation;
            CancellationToken token;
            BeginOperation(MotionState.Homing, "Home", out generation, out token);

            try
            {
                await _controller.HomeAsync(axisNo, token).ConfigureAwait(false);
                EndOperation(generation, null);
            }
            catch (OperationCanceledException)
            {
                EndOperation(generation, null);
            }
            catch (Exception exception)
            {
                _log.Error("回原失败：轴 " + axisNo, exception);
                EndOperation(generation, exception);
                throw;
            }
        }

        /// <summary>多轴回原：保持迁移前的 100ms 交错启动与并发执行，但视为同一个运动任务。</summary>
        public async Task HomeAllAsync(IReadOnlyList<int> axes)
        {
            if (axes == null)
                throw new ArgumentNullException(nameof(axes));

            int generation;
            CancellationToken token;
            BeginOperation(MotionState.Homing, "HomeAll", out generation, out token);

            try
            {
                var tasks = new List<Task>(axes.Count);
                foreach (int axisNo in axes)
                {
                    tasks.Add(_controller.HomeAsync(axisNo, token));
                    await Task.Delay(100, token).ConfigureAwait(false);
                }

                await Task.WhenAll(tasks).ConfigureAwait(false);
                EndOperation(generation, null);
            }
            catch (OperationCanceledException)
            {
                EndOperation(generation, null);
            }
            catch (Exception exception)
            {
                _log.Error("全部回原失败", exception);
                EndOperation(generation, exception);
                throw;
            }
        }

        public void StartJog(int axisNo, double velocityMmPerSec)
        {
            bool enteredJogging = false;

            lock (_sync)
            {
                if (_state == MotionState.Closed)
                    throw new MotionException(MotionErrorCode.CardNotOpen, "StartJog", "板卡未打开");
                if (_state != MotionState.Idle && _state != MotionState.Jogging)
                    throw new MotionException(MotionErrorCode.InvalidState, "StartJog", "当前状态不允许点动：" + _state);

                if (_state == MotionState.Idle)
                {
                    _generation++;
                    _state = MotionState.Jogging;
                    enteredJogging = true;
                }
            }

            if (enteredJogging)
                _log.Info("进入点动状态");

            try
            {
                _controller.StartJog(axisNo, velocityMmPerSec);
            }
            catch
            {
                lock (_sync)
                {
                    if (_state == MotionState.Jogging)
                        _state = MotionState.Idle;
                }
                throw;
            }
        }

        public Task RunPathAsync(IReadOnlyList<MotionSegment> path, MotionSpeed speed)
        {
            return RunPathAsync(path, speed, null);
        }

        public async Task RunPathAsync(
            IReadOnlyList<MotionSegment> path,
            MotionSpeed speed,
            RunPathOptions options)
        {
            int generation;
            CancellationToken token;
            BeginOperation(MotionState.Running, "RunPath", out generation, out token);

            try
            {
                await _controller.RunPathAsync(path, speed, options, token).ConfigureAwait(false);
                EndOperation(generation, null);
            }
            catch (OperationCanceledException)
            {
                EndOperation(generation, null);
            }
            catch (Exception exception)
            {
                _log.Error("轨迹执行失败", exception);
                EndOperation(generation, exception);
                throw;
            }
        }

        /// <summary>停止当前运动（取消等待并停轴），状态回到 Idle。</summary>
        public void Stop()
        {
            CancellationTokenSource cts;
            bool changed = false;
            bool closed;

            lock (_sync)
            {
                _generation++;
                cts = _operationCts;
                _operationCts = null;

                closed = _state == MotionState.Closed;
                if (!closed && _state != MotionState.Idle)
                {
                    _state = MotionState.Idle;
                    changed = true;
                }
            }

            try
            {
                cts?.Cancel();
            }
            catch
            {
                // ignored
            }

            if (!closed)
            {
                try
                {
                    _controller.StopAll();
                }
                catch (Exception exception)
                {
                    _log.Warn("停轴失败", exception);
                }
            }

            if (changed)
                _log.Info("已停止");
        }

        public void EmergencyStop()
        {
            CancellationTokenSource cts;

            lock (_sync)
            {
                _generation++;
                cts = _operationCts;
                _operationCts = null;
                if (_state != MotionState.Closed)
                    _state = MotionState.Idle;
            }

            try
            {
                cts?.Cancel();
            }
            catch
            {
                // ignored
            }

            _controller.EmergencyStop();
            _log.Warn("急停已触发");
        }

        public void Dispose()
        {
            try
            {
                Stop();
            }
            catch
            {
                // ignored
            }

            _controller.Dispose();
        }

        private void BeginOperation(
            MotionState runningState,
            string operation,
            out int generation,
            out CancellationToken token)
        {
            lock (_sync)
            {
                if (_state != MotionState.Idle)
                    throw new MotionException(MotionErrorCode.InvalidState, operation, "当前状态不允许该操作：" + _state);

                _generation++;
                generation = _generation;
                _state = runningState;
                _operationCts = new CancellationTokenSource();
                token = _operationCts.Token;
            }

            _log.Info("开始 " + operation);
        }

        private void EndOperation(int generation, Exception error)
        {
            MotionState newState;

            lock (_sync)
            {
                if (_generation != generation)
                    return; // 已被 Stop/新操作取代，状态由取代者维护

                _operationCts?.Dispose();
                _operationCts = null;
                newState = error == null ? MotionState.Idle : MotionState.Fault;
                _state = newState;
            }

            if (error != null)
                _log.Info("操作失败，状态 " + newState);
            else
                _log.Info("操作结束，状态 " + newState);
        }

        private void SetState(MotionState state)
        {
            lock (_sync)
            {
                _state = state;
            }
        }
    }
}
