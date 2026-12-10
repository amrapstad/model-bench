using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class RngTests
    {
        [Test]
        public void SameSeed_SameSequence()
        {
            var a = new Rng(42);
            var b = new Rng(42);
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(a.NextUInt(), b.NextUInt());
            }
        }

        [Test]
        public void DifferentSeeds_DifferentSequences()
        {
            var a = new Rng(1);
            var b = new Rng(2);
            Assert.IsFalse(Enumerable.Range(0, 10).All(_ => a.NextUInt() == b.NextUInt()));
        }

        [Test]
        public void Next_StaysInRange()
        {
            var rng = new Rng(7);
            for (int i = 0; i < 1000; i++)
            {
                int n = rng.Next(3, 9);
                Assert.That(n, Is.InRange(3, 8));
            }
        }

        [Test]
        public void Next_EmptyRange_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new Rng(1).Next(5, 5));
        }

        [Test]
        public void ZeroSeed_Works()
        {
            var rng = new Rng(0);
            Assert.AreNotEqual(rng.NextUInt(), rng.NextUInt());
        }

        [Test]
        public void Chance_ExtremesAreFixed()
        {
            var rng = new Rng(3);
            for (int i = 0; i < 100; i++)
            {
                Assert.IsFalse(rng.Chance(0));
                Assert.IsTrue(rng.Chance(1));
            }
        }
    }
}
