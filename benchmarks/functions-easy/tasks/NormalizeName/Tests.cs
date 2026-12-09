using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class NamesTests
    {
        [Test]
        public void Null_IsPlayer() { Assert.That(Names.Normalize(null), Is.EqualTo("Player")); }

        [TestCase("   ", "Player")]
        [TestCase("anna", "Anna")]
        [TestCase("  aNNa   lee ", "Anna Lee")]
        [TestCase("JOHN\tDOE", "John Doe")]
        [TestCase("x_x!!", "Xx")]
        [TestCase("!!!", "Player")]
        [TestCase("o'neil", "Oneil")]
        [TestCase("player 2", "Player 2")]
        [TestCase("émile", "Émile")]
        [TestCase("abcdefghijklmnopqrstu", "Abcdefghijklmnop")]
        [TestCase("abcdefghijklmno pqr", "Abcdefghijklmno")]
        [TestCase("a - b", "A B")]
        public void Normalizes(string input, string expected)
        {
            Assert.That(Names.Normalize(input), Is.EqualTo(expected));
        }
    }
}
