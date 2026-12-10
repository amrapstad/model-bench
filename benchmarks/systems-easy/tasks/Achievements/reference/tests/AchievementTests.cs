using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class AchievementTests
    {
        [Test]
        public void Achievement_KeepsId()
        {
            Assert.AreEqual("a", new Achievement("a", "A", new HeightCondition(1)).Id);
        }

        [Test]
        public void AchievementTracker_UnlocksHeight()
        {
            var t = new AchievementTracker(new[] { new Achievement("a", "A", new HeightCondition(3)) });
            t.RunFinished(new RunResult(3, false));
            Assert.IsTrue(t.IsUnlocked("a"));
        }

        [Test]
        public void StreakCondition_NeedsRunsInARow()
        {
            var t = new AchievementTracker(new[] { new Achievement("s", "S", new StreakCondition(2)) });
            t.RunFinished(new RunResult(1, true));
            t.RunFinished(new RunResult(1, false));
            t.RunFinished(new RunResult(1, true));
            Assert.IsFalse(t.IsUnlocked("s"));
        }

        [Test]
        public void ItemsCondition_Counts()
        {
            var t = new AchievementTracker(new[] { new Achievement("i", "I", new ItemsCondition("gem", 2)) });
            t.ItemCollected("gem");
            Assert.AreEqual(0.5, t.Progress("i"), 1e-9);
        }

        [Test]
        public void AllOfCondition_NeedsAll()
        {
            var t = new AchievementTracker(new[]
            {
                new Achievement("all", "All", new AllOfCondition(new HeightCondition(1), new ItemsCondition("gem", 1))),
            });
            t.RunFinished(new RunResult(5, false));
            Assert.IsFalse(t.IsUnlocked("all"));
            t.ItemCollected("gem");
            Assert.IsTrue(t.IsUnlocked("all"));
        }
    }
}
