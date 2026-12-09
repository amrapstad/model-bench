using System;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class RewardsTests
    {
        const DayOfWeek Mon = DayOfWeek.Monday, Sat = DayOfWeek.Saturday, Sun = DayOfWeek.Sunday;

        [Test] public void TenPerFloor() { Assert.That(Rewards.Coins(7, true, RunEnd.Died, Mon, 0), Is.EqualTo(70)); }
        [Test] public void NoDamageBonus() { Assert.That(Rewards.Coins(7, false, RunEnd.Won, Mon, 0), Is.EqualTo(120)); }
        [Test] public void NoDamageBonus_NeedsThreeFloors() { Assert.That(Rewards.Coins(2, false, RunEnd.Died, Mon, 0), Is.EqualTo(20)); }
        [Test] public void NoDamageBonus_ExactlyThreeFloors() { Assert.That(Rewards.Coins(3, false, RunEnd.Died, Mon, 0), Is.EqualTo(80)); }
        [Test] public void Quit_HalvesRoundedDown() { Assert.That(Rewards.Coins(5, true, RunEnd.Quit, Mon, 0), Is.EqualTo(25)); }
        [Test] public void Quit_NoBonus() { Assert.That(Rewards.Coins(7, false, RunEnd.Quit, Mon, 0), Is.EqualTo(35)); }
        [Test] public void Weekend_DoublesIncludingBonus() { Assert.That(Rewards.Coins(7, false, RunEnd.Won, Sat, 0), Is.EqualTo(240)); }
        [Test] public void Sunday_IsWeekend() { Assert.That(Rewards.Coins(7, true, RunEnd.Died, Sun, 0), Is.EqualTo(140)); }
        [Test] public void Weekend_QuitStillHalvedThenDoubled() { Assert.That(Rewards.Coins(5, true, RunEnd.Quit, Sat, 0), Is.EqualTo(50)); }
        [Test] public void DailyCap_OnlyWhatFits() { Assert.That(Rewards.Coins(7, false, RunEnd.Won, Mon, 450), Is.EqualTo(50)); }
        [Test] public void DailyCap_AlreadyFull() { Assert.That(Rewards.Coins(7, true, RunEnd.Died, Mon, 500), Is.EqualTo(0)); }
        [Test] public void DailyCap_NeverNegative() { Assert.That(Rewards.Coins(7, true, RunEnd.Died, Mon, 650), Is.EqualTo(0)); }
        [Test] public void NegativeFloors_IsZero() { Assert.That(Rewards.Coins(-3, false, RunEnd.Died, Mon, 0), Is.EqualTo(0)); }
    }
}
