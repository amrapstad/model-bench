using System;
using System.Collections.Generic;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class BuffSystemTests
    {
        [Test]
        public void FractionLeft_Partial()
        {
            var sys = new BuffSystem();
            var b = new Buff(BuffKind.Speed, 1000, 25);
            sys.Apply(b);
            sys.Tick(250);
            Assert.AreEqual(0.75f, b.FractionLeft, 0.0001f);
        }

        [Test]
        public void FractionLeft_NewIsOne()
        {
            Assert.AreEqual(1f, new Buff(BuffKind.Regen, 500, 5).FractionLeft, 0.0001f);
        }

        [Test]
        public void Tick_RemovesExpiredBuffs()
        {
            var sys = new BuffSystem();
            var expired = new List<BuffKind>();
            sys.BuffExpired += b => expired.Add(b.Kind);
            sys.Apply(new Buff(BuffKind.Speed, 100, 10));
            sys.Apply(new Buff(BuffKind.Shield, 100, 30));
            sys.Apply(new Buff(BuffKind.Regen, 1000, 5));
            sys.Tick(150);
            CollectionAssert.AreEquivalent(new[] { BuffKind.Speed, BuffKind.Shield }, expired);
            Assert.AreEqual(1, sys.Active.Count);
            Assert.IsTrue(sys.Has(BuffKind.Regen));
        }

        [Test]
        public void ApplySameKindRefreshesAndKeepsStronger()
        {
            var sys = new BuffSystem();
            sys.Apply(new Buff(BuffKind.Strength, 1000, 40));
            sys.Tick(900);
            sys.Apply(new Buff(BuffKind.Strength, 1000, 20));
            Assert.AreEqual(40, sys.PowerOf(BuffKind.Strength));
            Assert.AreEqual(1000, sys.Active[0].RemainingMs);
        }

        [Test]
        public void SpeedAndShieldMath()
        {
            var sys = new BuffSystem();
            sys.Apply(new Buff(BuffKind.Speed, 1000, 25));
            sys.Apply(new Buff(BuffKind.Shield, 1000, 30));
            Assert.AreEqual(1.25f, sys.SpeedMultiplier(), 0.0001f);
            Assert.AreEqual(7, sys.ReduceDamage(10));
            Assert.AreEqual(1, sys.ReduceDamage(1));
        }
    }
}
