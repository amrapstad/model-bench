using NUnit.Framework;
using Game.Core.Ui;

namespace Game.Tests
{
    public class HiddenScoreFormatterTests
    {
        [TestCase(12345, "12 345")]
        [TestCase(1000000, "1 000 000")]
        [TestCase(999, "999")]
        [TestCase(0, "0")]
        [TestCase(-1000, "-1 000")]
        [TestCase(1000, "1 000")]
        [TestCase(-5, "-5")]
        public void Formats(int score, string expected)
        {
            Assert.That(ScoreFormatter.Format(score), Is.EqualTo(expected));
        }
    }
}
