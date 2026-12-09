using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class CooldownTests
    {
        [Test]
        public void ReadyAfterDuration()
        {
            var c = new Cooldown(2);
            c.Start(10);
            Assert.That(c.IsReady(11), Is.False);
            Assert.That(c.IsReady(12), Is.True);
        }
    }
}
