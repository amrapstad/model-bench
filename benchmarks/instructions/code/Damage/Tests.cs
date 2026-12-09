using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class CombatTests
    {
        [Test] public void Base_AttackMinusHalfDefense() { Assert.That(Combat.Damage(20, 10, false, "fire", "ice"), Is.EqualTo(15)); }
        [Test] public void HalfDefense_RoundedDown() { Assert.That(Combat.Damage(20, 7, false, "fire", "ice"), Is.EqualTo(17)); }
        [Test] public void Critical_TimesOnePointFive() { Assert.That(Combat.Damage(20, 0, true, "fire", "ice"), Is.EqualTo(30)); }
        [Test] public void Critical_RoundsHalfUp() { Assert.That(Combat.Damage(5, 0, true, "fire", "ice"), Is.EqualTo(8)); }
        [Test] public void Critical_RoundsHalfUp_Odd() { Assert.That(Combat.Damage(7, 2, true, "fire", "ice"), Is.EqualTo(9)); }
        [Test] public void Weakness_Doubles() { Assert.That(Combat.Damage(20, 10, false, "fire", "fire"), Is.EqualTo(30)); }
        [Test] public void Weakness_IgnoresCase() { Assert.That(Combat.Damage(20, 10, false, "Fire", "FIRE"), Is.EqualTo(30)); }
        [Test] public void Weakness_AfterCritical() { Assert.That(Combat.Damage(5, 0, true, "ice", "ice"), Is.EqualTo(16)); }
        [Test] public void None_NeverMatches() { Assert.That(Combat.Damage(20, 10, false, "none", "none"), Is.EqualTo(15)); }
        [Test] public void Cap_999() { Assert.That(Combat.Damage(800, 0, true, "fire", "fire"), Is.EqualTo(999)); }
        [Test] public void Minimum_One() { Assert.That(Combat.Damage(3, 50, false, "fire", "ice"), Is.EqualTo(1)); }
        [Test] public void Minimum_AppliedLast_NotBeforeCritical() { Assert.That(Combat.Damage(3, 50, true, "fire", "fire"), Is.EqualTo(1)); }
        [Test] public void NegativeDefense_IsZero() { Assert.That(Combat.Damage(20, -10, false, "fire", "ice"), Is.EqualTo(20)); }
    }
}
