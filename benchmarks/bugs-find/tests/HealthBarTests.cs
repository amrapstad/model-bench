using System;
using System.Collections.Generic;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class HealthBarTests
    {
        private sealed class FakeView : IBarView
        {
            public readonly List<string> Calls = new List<string>();
            public void SetFill(float fraction) => Calls.Add($"fill {fraction:0.00}");
            public void SetText(string text) => Calls.Add($"text {text}");
            public void ShowDeath() => Calls.Add("death");
        }

        [Test]
        public void ShowsChanges()
        {
            var health = new Health(100);
            var view = new FakeView();
            using (new HealthBar(health, view))
            {
                health.Damage(80);
            }
            Assert.Contains("fill 1.00", view.Calls);
            Assert.Contains("text LOW 20/100", view.Calls);
        }

        [Test]
        public void ShowsDeath()
        {
            var health = new Health(10);
            var view = new FakeView();
            var bar = new HealthBar(health, view);
            health.Damage(10);
            Assert.AreEqual("death", view.Calls[view.Calls.Count - 1]);
            bar.Dispose();
        }

        [Test]
        public void Dispose_StopsAllUpdates()
        {
            var health = new Health(100);
            var view = new FakeView();
            var bar = new HealthBar(health, view);
            bar.Dispose();
            view.Calls.Clear();
            health.Damage(30);
            health.Heal(10);
            health.Damage(100);
            CollectionAssert.IsEmpty(view.Calls);
        }
    }
}
