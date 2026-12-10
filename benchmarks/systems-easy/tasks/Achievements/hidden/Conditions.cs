using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class AchievementConditionsHidden
    {
        private static AchievementTracker One(ICondition c)
        {
            return new AchievementTracker(new[] { new Achievement("x", "X", c) });
        }

        [Test]
        public void Height_UsesBestSingleRun()
        {
            var t = One(new HeightCondition(100));
            t.RunFinished(new RunResult(60, false));
            t.RunFinished(new RunResult(50, false));
            Assert.AreEqual(0.6, t.Progress("x"), 1e-9);
            Assert.IsFalse(t.IsUnlocked("x"));
            t.RunFinished(new RunResult(100, false));
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void Height_IsNotSummedOverRuns()
        {
            var t = One(new HeightCondition(10));
            for (int i = 0; i < 5; i++) t.RunFinished(new RunResult(9, true));
            Assert.IsFalse(t.IsUnlocked("x"));
        }

        [Test]
        public void Streak_CountsRunsInARow()
        {
            var t = One(new StreakCondition(3));
            t.RunFinished(new RunResult(5, true));
            t.RunFinished(new RunResult(5, true));
            Assert.AreEqual(2.0 / 3, t.Progress("x"), 1e-9);
            t.RunFinished(new RunResult(5, true));
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void Streak_ResetsOnFailedRun()
        {
            var t = One(new StreakCondition(2));
            t.RunFinished(new RunResult(5, true));
            t.RunFinished(new RunResult(5, false));
            Assert.AreEqual(0.0, t.Progress("x"), 1e-9);
            t.RunFinished(new RunResult(5, true));
            Assert.IsFalse(t.IsUnlocked("x"));
            t.RunFinished(new RunResult(5, true));
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void Items_CountOverAllRuns()
        {
            var t = One(new ItemsCondition("gem", 3));
            t.ItemCollected("gem");
            t.RunFinished(new RunResult(1, false));
            t.ItemCollected("gem");
            t.ItemCollected("Gem");
            Assert.AreEqual(2.0 / 3, t.Progress("x"), 1e-9);
            t.ItemCollected("gem");
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void AllOf_ProgressIsAverage()
        {
            var t = One(new AllOfCondition(new HeightCondition(10), new ItemsCondition("key", 4)));
            t.RunFinished(new RunResult(10, false));
            t.ItemCollected("key");
            Assert.AreEqual((1.0 + 0.25) / 2, t.Progress("x"), 1e-9);
            Assert.IsFalse(t.IsUnlocked("x"));
            for (int i = 0; i < 3; i++) t.ItemCollected("key");
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void AllOf_Nested()
        {
            var inner = new AllOfCondition(new StreakCondition(1), new HeightCondition(2));
            var t = One(new AllOfCondition(inner, new ItemsCondition("gem", 1)));
            t.ItemCollected("gem");
            t.RunFinished(new RunResult(2, true));
            Assert.IsTrue(t.IsUnlocked("x"));
        }

        [Test]
        public void Progress_IsCappedAtOne()
        {
            var t = new AchievementTracker(new[]
            {
                new Achievement("a", "A", new HeightCondition(10)),
                new Achievement("b", "B", new AllOfCondition(new HeightCondition(5), new StreakCondition(4))),
            });
            t.RunFinished(new RunResult(40, false));
            Assert.AreEqual(1.0, t.Progress("a"), 1e-9);
            Assert.AreEqual(0.5, t.Progress("b"), 1e-9);
        }

        [Test]
        public void Progress_StaysOneAfterUnlock()
        {
            var t = One(new StreakCondition(2));
            t.RunFinished(new RunResult(5, true));
            t.RunFinished(new RunResult(5, true));
            t.RunFinished(new RunResult(5, false));
            Assert.IsTrue(t.IsUnlocked("x"));
            Assert.AreEqual(1.0, t.Progress("x"), 1e-9);
        }
    }
}
