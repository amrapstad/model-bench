using System.Globalization;
using System.Threading;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class HudTests
    {
        [Test] public void InputIsCentimeters() { Assert.That(Hud.DistanceLabel(1230), Is.EqualTo("12.3 m")); }
        [Test] public void OneDecimalInMeters() { Assert.That(Hud.DistanceLabel(500), Is.EqualTo("5.0 m")); }
        [Test] public void BankersRounding_DownToEven() { Assert.That(Hud.DistanceLabel(1225), Is.EqualTo("12.2 m")); }
        [Test] public void BankersRounding_UpToEven() { Assert.That(Hud.DistanceLabel(1235), Is.EqualTo("12.4 m")); }
        [Test] public void Kilometers_AtThousandMeters() { Assert.That(Hud.DistanceLabel(100000), Is.EqualTo("1.00 km")); }
        [Test] public void Kilometers_TwoDecimals() { Assert.That(Hud.DistanceLabel(125000), Is.EqualTo("1.25 km")); }
        [Test] public void Kilometers_BankersRounding() { Assert.That(Hud.DistanceLabel(123500), Is.EqualTo("1.24 km")); }
        [Test] public void Kilometers_BankersRounding_Down() { Assert.That(Hud.DistanceLabel(122500), Is.EqualTo("1.22 km")); }
        [Test] public void UnitChosenBeforeRounding() { Assert.That(Hud.DistanceLabel(99999), Is.EqualTo("1000.0 m")); }
        [Test] public void Negative_IsZero() { Assert.That(Hud.DistanceLabel(-50), Is.EqualTo("0.0 m")); }

        [Test]
        public void DotSeparator_InAnyCulture()
        {
            var old = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("nb-NO");
                Assert.That(Hud.DistanceLabel(1230), Is.EqualTo("12.3 m"));
                Assert.That(Hud.DistanceLabel(125000), Is.EqualTo("1.25 km"));
            }
            finally { Thread.CurrentThread.CurrentCulture = old; }
        }
    }
}
