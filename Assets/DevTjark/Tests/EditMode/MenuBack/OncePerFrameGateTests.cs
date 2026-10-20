using MenuBack;
using NUnit.Framework;

namespace MenuBack.Tests
{
    public class OncePerFrameGateTests
    {
        [Test]
        public void TryPass_FirstCallInFrame_Passes()
        {
            var gate = new OncePerFrameGate();

            Assert.IsTrue(gate.TryPass(10));
        }

        [Test]
        public void TryPass_SecondCallSameFrame_Blocked()
        {
            var gate = new OncePerFrameGate();
            gate.TryPass(10);

            Assert.IsFalse(gate.TryPass(10));
        }

        [Test]
        public void TryPass_NextFrame_PassesAgain()
        {
            var gate = new OncePerFrameGate();
            gate.TryPass(10);

            Assert.IsTrue(gate.TryPass(11));
        }

        [Test]
        public void TryPass_FrameZero_PassesOnFreshGate()
        {
            var gate = new OncePerFrameGate();

            Assert.IsTrue(gate.TryPass(0));
        }
    }
}
