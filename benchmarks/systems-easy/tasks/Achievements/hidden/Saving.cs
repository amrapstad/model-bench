using System;
using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class AchievementSaveHidden
    {
        private static Achievement[] All()
        {
            return new[]
            {
                new Achievement("tall", "Tall", new HeightCondition(100)),
                new Achievement("streak", "Streak", new StreakCondition(3)),
                new Achievement("coins", "Coins", new ItemsCondition("gold coin", 5)),
            };
        }

        [Test]
        public void Save_RoundTripKeepsProgress()
        {
            var t = new AchievementTracker(All());
            t.RunFinished(new RunResult(40, true));
            t.RunFinished(new RunResult(30, true));
            for (int i = 0; i < 3; i++) t.ItemCollected("gold coin");
            var back = AchievementTracker.Import(t.Export(), All());
            Assert.AreEqual(0.4, back.Progress("tall"), 1e-9);
            Assert.AreEqual(2.0 / 3, back.Progress("streak"), 1e-9);
            Assert.AreEqual(0.6, back.Progress("coins"), 1e-9);
            back.RunFinished(new RunResult(1, true));
            Assert.IsTrue(back.IsUnlocked("streak"));
        }

        [Test]
        public void Save_RoundTripKeepsUnlockedInOrder()
        {
            var t = new AchievementTracker(All());
            for (int i = 0; i < 5; i++) t.ItemCollected("gold coin");
            t.RunFinished(new RunResult(100, false));
            var back = AchievementTracker.Import(t.Export(), All());
            CollectionAssert.AreEqual(new[] { "coins", "tall" }, back.UnlockedIds);
            int events = 0;
            back.Unlocked += _ => events++;
            back.RunFinished(new RunResult(200, false));
            back.ItemCollected("gold coin");
            Assert.AreEqual(0, events);
        }

        [Test]
        public void Save_ImportRaisesNoEventsUntilNextCall()
        {
            var noTall = new[] { new Achievement("coins", "Coins", new ItemsCondition("gold coin", 1)) };
            var t = new AchievementTracker(noTall);
            t.RunFinished(new RunResult(150, false));
            var back = AchievementTracker.Import(t.Export(), All());
            Assert.IsFalse(back.IsUnlocked("tall"));
            var seen = new List<string>();
            back.Unlocked += a => seen.Add(a.Id);
            back.ItemCollected("pebble");
            CollectionAssert.AreEqual(new[] { "tall" }, seen);
        }

        [Test]
        public void Save_UnusedItemsAreKept()
        {
            var t = new AchievementTracker(new Achievement[0]);
            t.ItemCollected("key:red");
            t.ItemCollected("key:red");
            var back = AchievementTracker.Import(t.Export(), new[] { new Achievement("k", "K", new ItemsCondition("key:red", 3)) });
            Assert.AreEqual(2.0 / 3, back.Progress("k"), 1e-9);
        }

        [Test]
        public void Save_StrangeItemIdsSurvive()
        {
            string[] ids = { "a=b,c", "gold coin", " lead", "x;y|z", "100", "unlocked tall" };
            var t = new AchievementTracker(new Achievement[0]);
            foreach (string id in ids) t.ItemCollected(id);
            var list = new List<Achievement>();
            foreach (string id in ids) list.Add(new Achievement("ach " + id, id, new ItemsCondition(id, 2)));
            var back = AchievementTracker.Import(t.Export(), list);
            foreach (string id in ids) Assert.AreEqual(0.5, back.Progress("ach " + id), 1e-9, id);
            Assert.AreEqual(0, back.UnlockedIds.Count);
        }

        [Test]
        public void Save_UnknownUnlockedIdsIgnored()
        {
            var t = new AchievementTracker(All());
            t.RunFinished(new RunResult(100, false));
            var back = AchievementTracker.Import(t.Export(), new[] { new Achievement("other", "O", new HeightCondition(500)) });
            Assert.AreEqual(0, back.UnlockedIds.Count);
            Assert.AreEqual(0.2, back.Progress("other"), 1e-9);
        }

        [Test]
        public void Save_EmptyDataGivesFreshTracker()
        {
            Assert.AreEqual(0.0, AchievementTracker.Import(null, All()).Progress("tall"), 1e-9);
            Assert.AreEqual(0, AchievementTracker.Import("", All()).UnlockedIds.Count);
        }

        [Test]
        public void Save_GarbageThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => AchievementTracker.Import("this is not a save\n\u0001\u0002", All()));
        }
    }
}
