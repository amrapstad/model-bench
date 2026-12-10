using System;
using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class AchievementBasicsHidden
    {
        [Test]
        public void Build_BadNumbersThrow()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RunResult(-1, false));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HeightCondition(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new StreakCondition(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemsCondition("gem", 0));
            Assert.DoesNotThrow(() => new RunResult(0, false));
        }

        [Test]
        public void Build_BadTextAndNullsThrow()
        {
            Assert.Throws<ArgumentException>(() => new ItemsCondition("", 1));
            Assert.Throws<ArgumentException>(() => new AllOfCondition());
            Assert.Throws<ArgumentNullException>(() => new AllOfCondition(new HeightCondition(1), null));
            Assert.Throws<ArgumentException>(() => new Achievement("", "t", new HeightCondition(1)));
            Assert.Throws<ArgumentNullException>(() => new Achievement("a", "t", null));
        }

        [Test]
        public void Build_DuplicateIdsThrow()
        {
            var list = new[]
            {
                new Achievement("a", "One", new HeightCondition(5)),
                new Achievement("a", "Two", new StreakCondition(2)),
            };
            Assert.Throws<ArgumentException>(() => new AchievementTracker(list));
        }

        [Test]
        public void Lookup_UnknownIdThrows()
        {
            var t = new AchievementTracker(new[] { new Achievement("a", "A", new HeightCondition(5)) });
            Assert.Throws<KeyNotFoundException>(() => t.IsUnlocked("b"));
            Assert.Throws<KeyNotFoundException>(() => t.Progress("b"));
            Assert.Throws<ArgumentNullException>(() => t.RunFinished(null));
        }

        [Test]
        public void Achievement_KeepsValues()
        {
            var c = new HeightCondition(3);
            var a = new Achievement("climber", "Climber", c);
            Assert.AreEqual("climber", a.Id);
            Assert.AreEqual("Climber", a.Title);
            Assert.AreSame(c, a.Condition);
        }
    }
}
