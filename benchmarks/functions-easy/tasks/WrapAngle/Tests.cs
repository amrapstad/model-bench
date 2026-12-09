using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class AnglesTests
    {
        [TestCase(0f, 0f)]
        [TestCase(180f, 180f)]
        [TestCase(-180f, 180f)]
        [TestCase(190f, -170f)]
        [TestCase(-190f, 170f)]
        [TestCase(360f, 0f)]
        [TestCase(540f, 180f)]
        [TestCase(-540f, 180f)]
        [TestCase(725.5f, 5.5f)]
        [TestCase(-725.5f, -5.5f)]
        [TestCase(179.5f, 179.5f)]
        [TestCase(-179.5f, -179.5f)]
        [TestCase(1000000f, -80f)]
        public void Wraps(float degrees, float expected)
        {
            Assert.That(Angles.Wrap(degrees), Is.EqualTo(expected).Within(0.0001f));
        }
    }
}
