using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class ScoreTests
    {
        [Test]
        public void IgnoresNegativePoints()
        {
            var s = new Score();
            s.Add(10);
            s.Add(-5);
            Assert.That(s.Value, Is.EqualTo(10));
        }
    }
}
