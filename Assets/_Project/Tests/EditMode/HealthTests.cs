using NUnit.Framework;
using Prototype.Core;
using UnityEngine;

namespace Prototype.Tests
{
    public sealed class HealthTests
    {
        private GameObject go;
        private Health health;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("HealthTest");
            health = go.AddComponent<Health>();
            health.Initialise(100f, Team.Enemy);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(go);

        private static DamageInfo Hit(float amount, Team from = Team.Player) =>
            new DamageInfo(amount, from, null, Vector3.zero, Vector3.zero, default);

        [Test]
        public void Damage_ReducesHealth_AndRaisesChanged()
        {
            float reported = -1f;
            health.Changed += (current, _) => reported = current;

            Assert.IsTrue(health.TryApplyDamage(Hit(30f)));
            Assert.AreEqual(70f, health.Current);
            Assert.AreEqual(70f, reported);
        }

        [Test]
        public void FriendlyFire_IsIgnored()
        {
            Assert.IsFalse(health.TryApplyDamage(Hit(30f, Team.Enemy)));
            Assert.AreEqual(100f, health.Current);
        }

        [Test]
        public void Invulnerable_IgnoresDamage()
        {
            health.IsInvulnerable = true;
            Assert.IsFalse(health.TryApplyDamage(Hit(30f)));
            Assert.AreEqual(100f, health.Current);
        }

        [Test]
        public void Died_RaisesExactlyOnce_AndClampsAtZero()
        {
            int deaths = 0;
            health.Died += () => deaths++;

            health.TryApplyDamage(Hit(150f));
            health.TryApplyDamage(Hit(10f));

            Assert.AreEqual(1, deaths);
            Assert.AreEqual(0f, health.Current);
            Assert.IsTrue(health.IsDead);
        }

        [Test]
        public void Heal_ClampsToMax_AndDoesNotReviveTheDead()
        {
            health.TryApplyDamage(Hit(40f));
            health.Heal(100f);
            Assert.AreEqual(100f, health.Current);

            health.TryApplyDamage(Hit(500f));
            health.Heal(50f);
            Assert.AreEqual(0f, health.Current);
        }
    }
}
