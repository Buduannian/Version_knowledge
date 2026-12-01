using movecard.Infrastructure.Googol;
using Xunit;

namespace MoveCard.Tests
{
    public class JogVelocityStateTests
    {
        [Fact]
        public void Set_ThenGet_ReturnsVelocity()
        {
            var state = new JogVelocityState();

            state.Set(1, 200);

            Assert.Equal(200.0, state.Get(1));
            Assert.Equal(0.0, state.Get(2));
        }

        [Fact]
        public void ClearAll_ThenGet_ReturnsZero()
        {
            var state = new JogVelocityState();
            state.Set(1, 200);
            state.Set(2, -200);

            state.ClearAll();

            Assert.Equal(0.0, state.Get(1));
            Assert.Equal(0.0, state.Get(2));
        }

        [Fact]
        public void StopBeforeStartCommandRuns_PreventsMotion()
        {
            // 模拟 MouseUp 先于启动指令执行：启动线程读取到 0，应放弃下发
            var state = new JogVelocityState();

            state.Set(1, 200);   // MouseDown 登记
            state.ClearAll();    // MouseUp 先执行

            Assert.Equal(0.0, state.Get(1));
        }
    }
}
