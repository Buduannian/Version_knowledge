using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using movecard.Infrastructure.Googol;
using Xunit;

namespace MoveCard.Tests
{
    public class CardCommandQueueTests
    {
        [Fact]
        public async Task Invoke_SerializesAllCallersOnOneWorkerThread()
        {
            using (var queue = new CardCommandQueue("queue-test"))
            {
                var threadIds = new HashSet<int>();
                int active = 0;
                int maxActive = 0;
                var gate = new object();

                var tasks = new List<Task>();
                for (int i = 0; i < 20; i++)
                {
                    tasks.Add(Task.Run(() => queue.Invoke(() =>
                    {
                        int current = Interlocked.Increment(ref active);
                        lock (gate)
                        {
                            if (current > maxActive)
                                maxActive = current;
                            threadIds.Add(Thread.CurrentThread.ManagedThreadId);
                        }

                        Thread.Sleep(1);
                        Interlocked.Decrement(ref active);
                    })));
                }

                await Task.WhenAll(tasks);

                Assert.Equal(1, maxActive);
                Assert.Single(threadIds);
            }
        }

        [Fact]
        public void Invoke_ReturnsValue()
        {
            using (var queue = new CardCommandQueue("queue-test"))
            {
                int result = queue.Invoke(() => 42);
                Assert.Equal(42, result);
            }
        }

        [Fact]
        public void Invoke_PropagatesWorkerException()
        {
            using (var queue = new CardCommandQueue("queue-test"))
            {
                var exception = Assert.Throws<InvalidOperationException>(
                    () => queue.Invoke(() => { throw new InvalidOperationException("boom"); }));

                Assert.Equal("boom", exception.Message);
            }
        }

        [Fact]
        public void Invoke_RejectsReentrantCall()
        {
            using (var queue = new CardCommandQueue("queue-test"))
            {
                var exception = Assert.Throws<InvalidOperationException>(
                    () => queue.Invoke(() => queue.Invoke(() => { })));

                Assert.Contains("工作线程", exception.Message);
            }
        }

        [Fact]
        public void Invoke_AfterDispose_ThrowsObjectDisposed()
        {
            var queue = new CardCommandQueue("queue-test");
            queue.Dispose();

            Assert.Throws<ObjectDisposedException>(() => queue.Invoke(() => { }));
        }
    }
}
