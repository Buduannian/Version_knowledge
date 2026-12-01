using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace movecard.Infrastructure.Googol
{
    /// <summary>
    /// 运动卡专用单线程命令队列：所有厂商 API 调用都在这一个线程上串行执行，
    /// 避免 monitor 轮询、点动、回原、插补同时进入 SDK。
    /// </summary>
    internal sealed class CardCommandQueue : IDisposable
    {
        private readonly BlockingCollection<Action> _work = new BlockingCollection<Action>();
        private readonly Thread _worker;
        private volatile bool _disposed;

        public CardCommandQueue(string name = "MotionCard")
        {
            _worker = new Thread(Pump)
            {
                IsBackground = true,
                Name = name
            };
            _worker.Start();
        }

        public void Invoke(Action action)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            Invoke<object>(() =>
            {
                action();
                return null;
            });
        }

        public T Invoke<T>(Func<T> func)
        {
            if (func == null)
                throw new ArgumentNullException(nameof(func));
            if (_disposed)
                throw new ObjectDisposedException(nameof(CardCommandQueue));
            if (Thread.CurrentThread == _worker)
                throw new InvalidOperationException("不能在运动卡工作线程上再次同步调用 Invoke");

            var completion = new TaskCompletionSource<T>();

            try
            {
                _work.Add(() =>
                {
                    try
                    {
                        completion.SetResult(func());
                    }
                    catch (Exception exception)
                    {
                        completion.SetException(exception);
                    }
                });
            }
            catch (InvalidOperationException)
            {
                // BlockingCollection.CompleteAdding 之后 Add 会抛这个异常
                throw new ObjectDisposedException(nameof(CardCommandQueue));
            }

            return completion.Task.GetAwaiter().GetResult();
        }

        private void Pump()
        {
            foreach (Action action in _work.GetConsumingEnumerable())
            {
                action();
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _work.CompleteAdding();
            _worker.Join(TimeSpan.FromSeconds(2));
            _work.Dispose();
        }
    }
}
