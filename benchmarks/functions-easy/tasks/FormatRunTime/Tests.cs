using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class RunClockTests
    {
        [TestCase(0.0, "0:00.0")]
        [TestCase(5.25, "0:05.2")]
        [TestCase(59.95, "0:59.9")]
        [TestCase(60.0, "1:00.0")]
        [TestCase(65.99, "1:05.9")]
        [TestCase(600.0, "10:00.0")]
        [TestCase(3599.95, "59:59.9")]
        [TestCase(3600.0, "1:00:00")]
        [TestCase(3661.7, "1:01:01")]
        [TestCase(36000.0, "10:00:00")]
        [TestCase(-1.0, "0:00.0")]
        public void Formats(double seconds, string expected)
        {
            Assert.That(RunClock.Format(seconds), Is.EqualTo(expected));
        }

        [Test]
        public void NaN_ShowsZero() { Assert.That(RunClock.Format(double.NaN), Is.EqualTo("0:00.0")); }

        [Test]
        public void Infinity_ShowsZero() { Assert.That(RunClock.Format(double.PositiveInfinity), Is.EqualTo("0:00.0")); }
    }
}
