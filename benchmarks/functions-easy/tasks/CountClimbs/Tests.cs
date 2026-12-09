using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class ClimbsTests
    {
        [Test]
        public void Null_IsZero() { Assert.That(Climbs.Count(null), Is.EqualTo(0)); }

        [TestCase(new int[0], 0)]
        [TestCase(new[] { 1, 2 }, 0)]
        [TestCase(new[] { 1, 2, 3 }, 1)]
        [TestCase(new[] { 1, 2, 3, 4, 5 }, 1)]
        [TestCase(new[] { 1, 2, 3, 1, 2, 3 }, 2)]
        [TestCase(new[] { 3, 2, 1 }, 0)]
        [TestCase(new[] { 1, 2, 2, 3, 4 }, 1)]
        [TestCase(new[] { 1, 3, 5, 4, 6, 8, 10 }, 2)]
        [TestCase(new[] { 5, 6, 7, 7, 8, 9, 10, 1 }, 2)]
        [TestCase(new[] { 0, 1, 0, 1, 2, 0, 1, 2, 3 }, 2)]
        [TestCase(new[] { 4, 4, 4, 4 }, 0)]
        [TestCase(new[] { -3, -2, -1, 0 }, 1)]
        public void Counts(int[] heights, int expected)
        {
            Assert.That(Climbs.Count(heights), Is.EqualTo(expected));
        }
    }
}
