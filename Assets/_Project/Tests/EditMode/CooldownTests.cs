using NUnit.Framework;
using Prototype.Core;

namespace Prototype.Tests
{
    public sealed class CooldownTests
    {
        [Test]
        public void NewCooldown_IsReady()
        {
            Assert.IsTrue(new Cooldown(1f).IsReady(0f));
        }

        [Test]
        public void AfterStart_NotReadyUntilDurationElapses()
        {
            var c = new Cooldown(2f);
            c.Start(10f);

            Assert.IsFalse(c.IsReady(11.9f));
            Assert.AreEqual(0.5f, c.NormalisedRemaining(11f), 1e-4f);
            Assert.IsTrue(c.IsReady(12f));
            Assert.AreEqual(0f, c.Remaining(13f));
        }

        [Test]
        public void SetDuration_AppliesOnNextStart()
        {
            var c = new Cooldown(1f);
            c.Start(0f);
            c.SetDuration(5f);
            Assert.IsTrue(c.IsReady(1f), "running cooldown keeps its original end time");

            c.Start(1f);
            Assert.IsFalse(c.IsReady(5.9f));
            Assert.IsTrue(c.IsReady(6f));
        }

        [Test]
        public void NegativeDuration_IsClampedToZero()
        {
            var c = new Cooldown(-3f);
            c.Start(0f);
            Assert.IsTrue(c.IsReady(0f));
        }
    }
}
