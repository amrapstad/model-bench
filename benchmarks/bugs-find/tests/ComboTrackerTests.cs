using System;
using System.Collections.Generic;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class ComboTrackerTests
    {
        [Test]
        public void ComboGrowsWithinWindow()
        {
            var c = new ComboTracker(1f, 1.5f);
            c.RegisterHit(0f);
            c.RegisterHit(0.5f);
            c.RegisterHit(1.5f);
            Assert.AreEqual(3, c.Combo);
            Assert.AreEqual(1.2f, c.Multiplier(), 0.0001f);
            Assert.AreEqual(0.75f, c.AverageGap(), 0.0001f);
            c.RegisterHit(3f);
            Assert.AreEqual(1, c.Combo);
            Assert.AreEqual(3, c.BestCombo);
        }

        [Test]
        public void MultiplierCapsAndMilestones()
        {
            var c = new ComboTracker(1f, 1.5f);
            var seen = new List<int>();
            Action<int> listener = n => seen.Add(n);
            c.AddMilestoneListener(listener);
            for (int i = 0; i < 10; i++)
            {
                c.RegisterHit(i * 0.1f);
            }
            Assert.IsTrue(c.IsAtMaxMultiplier());
            Assert.AreEqual(15, c.ApplyTo(10));
            Assert.IsTrue(c.RemoveMilestoneListener(listener));
            CollectionAssert.AreEqual(new[] { 10 }, seen);
        }

        [Test]
        public void UpdateDropsOldHits()
        {
            var c = new ComboTracker(1f, 2f);
            c.RegisterHit(0f);
            c.RegisterHit(0.6f);
            c.RegisterHit(1.2f);
            c.Update(1.5f);
            Assert.AreEqual(2, c.Combo);
            c.Update(5f);
            Assert.AreEqual(0, c.Combo);
        }
    }
}
