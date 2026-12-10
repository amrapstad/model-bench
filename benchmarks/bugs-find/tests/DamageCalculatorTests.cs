using System;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class DamageCalculatorTests
    {
        [Test]
        public void BaseDamage_Unarmed()
        {
            var calc = new DamageCalculator(() => 0.99);
            Assert.AreEqual(5 + DamageCalculator.UnarmedDamage, calc.BaseDamage(new Fighter("a", 10, 0)));
        }

        [Test]
        public void BaseDamage_WithWeapon()
        {
            var calc = new DamageCalculator(() => 0.99);
            Assert.AreEqual(5 + 8, calc.BaseDamage(new Fighter("a", 11, 0, new Weapon("sword", 8, 0.1))));
        }

        [Test]
        public void Hit_ArmorAndMinimum()
        {
            var calc = new DamageCalculator(() => 0.99);
            var a = new Fighter("a", 10, 0, new Weapon("sword", 8, 0.1));
            Assert.AreEqual(10, calc.Hit(a, new Fighter("b", 0, 3)).Damage);
            Assert.AreEqual(1, calc.Hit(a, new Fighter("c", 0, 50)).Damage);
        }

        [Test]
        public void Hit_CritDoubles()
        {
            var calc = new DamageCalculator(() => 0.05);
            var r = calc.Hit(new Fighter("a", 10, 0, new Weapon("sword", 8, 0.1)), new Fighter("b", 0, 3));
            Assert.IsTrue(r.Critical);
            Assert.AreEqual(20, r.Damage);
        }

        [Test]
        public void Rage_ReadyAfterTenHits()
        {
            var rage = new RageMeter();
            for (int i = 0; i < 9; i++)
            {
                rage.OnHitTaken();
            }
            Assert.IsFalse(rage.Ready);
            rage.OnHitTaken();
            Assert.IsTrue(rage.Ready);
            Assert.IsTrue(rage.Consume());
            Assert.IsFalse(rage.Ready);
        }
    }
}
