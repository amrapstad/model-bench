using System;
using NUnit.Framework;
using UnityEngine;

namespace Bench.Hidden
{
    public class HealthHiddenTests
    {
        private static Health Make(int max)
        {
            var h = new GameObject("h").AddComponent<Health>();
            h.maxHealth = max;
            h.ResetHealth();
            return h;
        }

        [Test]
        public void Hidden_ResetFillsToMax()
        {
            var h = Make(40);
            Assert.AreEqual(40, h.Current);
            Assert.IsFalse(h.IsDead);
        }

        [Test]
        public void Hidden_DamageStopsAtZero()
        {
            var h = Make(10);
            h.TakeDamage(25);
            Assert.AreEqual(0, h.Current);
            Assert.IsTrue(h.IsDead);
        }

        [Test]
        public void Hidden_DiedRaisedOnce()
        {
            var h = Make(10);
            int died = 0;
            h.Died += () => died++;
            h.TakeDamage(6);
            h.TakeDamage(6);
            h.TakeDamage(6);
            Assert.AreEqual(1, died);
        }

        [Test]
        public void Hidden_HealCapsAtMax()
        {
            var h = Make(50);
            h.TakeDamage(20);
            h.Heal(5);
            Assert.AreEqual(35, h.Current);
            h.Heal(100);
            Assert.AreEqual(50, h.Current);
        }

        [Test]
        public void Hidden_DeadStayDead()
        {
            var h = Make(5);
            h.TakeDamage(5);
            h.Heal(3);
            Assert.AreEqual(0, h.Current);
        }

        [Test]
        public void Hidden_NegativeAmountsThrow()
        {
            var h = Make(5);
            Assert.Throws<ArgumentOutOfRangeException>(() => h.TakeDamage(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => h.Heal(-1));
        }
    }
}
