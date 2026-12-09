using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class ScoringTests
    {
        [TestCase(0, 0, 0)]
        [TestCase(-5, 10, 0)]
        [TestCase(12, 0, 84)]
        [TestCase(12, 4, 84)]
        [TestCase(12, 5, 126)]
        [TestCase(3, 5, 31)]
        [TestCase(3, 9, 31)]
        [TestCase(10, 10, 140)]
        [TestCase(10, 19, 140)]
        [TestCase(10, 20, 210)]
        [TestCase(1, -3, 7)]
        [TestCase(1, 5, 10)]
        [TestCase(4761, 20, 99981)]
        [TestCase(4762, 20, 99999)]
        [TestCase(5000, 25, 99999)]
        public void Scores(int meters, int combo, int expected)
        {
            Assert.That(Scoring.HeightScore(meters, combo), Is.EqualTo(expected));
        }
    }
}
