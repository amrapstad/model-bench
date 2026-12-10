using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class AchievementUnlockHidden
    {
        [Test]
        public void Unlock_ItemsMidRun()
        {
            var t = new AchievementTracker(new[] { new Achievement("g", "G", new ItemsCondition("gem", 2)) });
            var seen = new List<string>();
            t.Unlocked += a => seen.Add(a.Id);
            t.ItemCollected("gem");
            t.ItemCollected("gem");
            CollectionAssert.AreEqual(new[] { "g" }, seen);
            CollectionAssert.AreEqual(new[] { "g" }, t.UnlockedIds);
        }

        [Test]
        public void Unlock_OnlyOnce()
        {
            var t = new AchievementTracker(new[] { new Achievement("h", "H", new HeightCondition(5)) });
            int events = 0;
            t.Unlocked += _ => events++;
            for (int i = 0; i < 4; i++) t.RunFinished(new RunResult(9, true));
            t.ItemCollected("x");
            Assert.AreEqual(1, events);
            Assert.AreEqual(1, t.UnlockedIds.Count);
        }

        [Test]
        public void Unlock_SeveralInGivenOrder()
        {
            var t = new AchievementTracker(new[]
            {
                new Achievement("tall", "Tall", new HeightCondition(50)),
                new Achievement("first", "First", new StreakCondition(1)),
                new Achievement("never", "Never", new HeightCondition(1000)),
                new Achievement("low", "Low", new HeightCondition(1)),
            });
            var seen = new List<string>();
            t.Unlocked += a => seen.Add(a.Id);
            t.RunFinished(new RunResult(60, true));
            CollectionAssert.AreEqual(new[] { "tall", "first", "low" }, seen);
            CollectionAssert.AreEqual(new[] { "tall", "first", "low" }, t.UnlockedIds);
        }

        [Test]
        public void Unlock_ListKeepsUnlockOrder()
        {
            var t = new AchievementTracker(new[]
            {
                new Achievement("a", "A", new HeightCondition(50)),
                new Achievement("b", "B", new ItemsCondition("gem", 1)),
            });
            t.ItemCollected("gem");
            t.RunFinished(new RunResult(50, false));
            CollectionAssert.AreEqual(new[] { "b", "a" }, t.UnlockedIds);
        }

        [Test]
        public void Unlock_EventGivesAchievement()
        {
            var ach = new Achievement("a", "Alpha", new ItemsCondition("k", 1));
            var t = new AchievementTracker(new[] { ach });
            Achievement got = null;
            t.Unlocked += a => got = a;
            t.ItemCollected("k");
            Assert.AreSame(ach, got);
        }

        [Test]
        public void Unlock_NothingMetNothingRaised()
        {
            var t = new AchievementTracker(new[] { new Achievement("a", "A", new StreakCondition(2)) });
            int events = 0;
            t.Unlocked += _ => events++;
            t.RunFinished(new RunResult(0, true));
            Assert.AreEqual(0, events);
            Assert.IsFalse(t.UnlockedIds.Any());
        }
    }
}
