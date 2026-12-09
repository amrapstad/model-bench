using System;
using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class CooldownSchedulerTests
    {
        static CooldownScheduler Make()
        {
            var s = new CooldownScheduler(0.5);
            s.AddAbility("dash", 2);
            s.AddAbility("jump", 0);
            return s;
        }

        [Test] public void ReadyAtStart() { Assert.That(Make().ReadyAt("dash"), Is.EqualTo(0)); }
        [Test] public void FirstUseFires() { Assert.That(Make().TryUse("dash", 0), Is.True); }

        [Test]
        public void OwnCooldownBlocks()
        {
            var s = Make();
            s.TryUse("dash", 0);
            Assert.That(s.TryUse("dash", 1.5), Is.False);
            Assert.That(s.TryUse("dash", 2), Is.True);
        }

        [Test]
        public void GlobalCooldownBlocksOthers()
        {
            var s = Make();
            s.TryUse("dash", 0);
            Assert.That(s.TryUse("jump", 0.25), Is.False);
            Assert.That(s.TryUse("jump", 0.5), Is.True);
        }

        [Test]
        public void ZeroCooldownStillHasGlobal()
        {
            var s = Make();
            Assert.That(s.TryUse("jump", 1), Is.True);
            Assert.That(s.TryUse("jump", 1), Is.False);
            Assert.That(s.TryUse("jump", 1.5), Is.True);
        }

        [Test]
        public void FailedUseChangesNothing()
        {
            var s = Make();
            s.TryUse("dash", 0);
            Assert.That(s.TryUse("jump", 0.25), Is.False);
            Assert.That(s.ReadyAt("jump"), Is.EqualTo(0.5));
            Assert.That(s.TryUse("dash", 1), Is.False);
            Assert.That(s.ReadyAt("dash"), Is.EqualTo(2));
        }

        [Test]
        public void ReadyAt_IsLaterOfOwnAndGlobal()
        {
            var s = new CooldownScheduler(3);
            s.AddAbility("a", 1);
            s.AddAbility("b", 1);
            s.TryUse("a", 0);
            Assert.That(s.ReadyAt("a"), Is.EqualTo(3));
            Assert.That(s.ReadyAt("b"), Is.EqualTo(3));
        }

        [Test]
        public void TimeBackwards_Throws()
        {
            var s = Make();
            s.TryUse("dash", 5);
            Assert.Throws<ArgumentException>(() => s.TryUse("jump", 4));
        }

        [Test]
        public void FailedUseStillMovesTime()
        {
            var s = Make();
            s.TryUse("dash", 0);
            s.TryUse("dash", 1);        // blocked, but time 1 was seen
            Assert.Throws<ArgumentException>(() => s.TryUse("jump", 0.75));
        }

        [Test] public void UnknownAbility_TryUse() { Assert.Throws<KeyNotFoundException>(() => Make().TryUse("fly", 0)); }
        [Test] public void UnknownAbility_ReadyAt() { Assert.Throws<KeyNotFoundException>(() => Make().ReadyAt("fly")); }
        [Test] public void DuplicateAbility_Throws() { Assert.Throws<ArgumentException>(() => Make().AddAbility("dash", 1)); }
        [Test] public void NegativeCooldown_Throws() { Assert.Throws<ArgumentOutOfRangeException>(() => Make().AddAbility("x", -1)); }
        [Test] public void NegativeGlobal_Throws() { Assert.Throws<ArgumentOutOfRangeException>(() => new CooldownScheduler(-0.5)); }
    }
}
