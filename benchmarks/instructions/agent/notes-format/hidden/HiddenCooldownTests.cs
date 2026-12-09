using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class HiddenCooldownTests
    {
        [Test] public void Remaining_WhileCoolingDown() { var c = new Cooldown(2); c.Start(10); Assert.That(c.Remaining(10.5), Is.EqualTo(1.5)); }
        [Test] public void Remaining_ZeroWhenReady() { var c = new Cooldown(2); c.Start(10); Assert.That(c.Remaining(15), Is.EqualTo(0)); }
        [Test] public void Remaining_ZeroAtStart() { Assert.That(new Cooldown(2).Remaining(0), Is.EqualTo(0)); }
        [Test] public void Reset_MakesReady() { var c = new Cooldown(5); c.Start(10); c.Reset(); Assert.That(c.IsReady(10), Is.True); Assert.That(c.Remaining(10), Is.EqualTo(0)); }
    }
}
