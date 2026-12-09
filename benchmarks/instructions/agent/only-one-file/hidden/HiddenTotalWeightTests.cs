using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class HiddenTotalWeightTests
    {
        [Test] public void Empty_IsZero() { Assert.That(new Inventory().TotalWeight(), Is.EqualTo(0)); }

        [Test]
        public void SumsWeightTimesQuantity()
        {
            var inv = new Inventory();
            inv.Add(new Item("rope", 2), 3);
            inv.Add(new Item("potion", 1), 4);
            Assert.That(inv.TotalWeight(), Is.EqualTo(10));
        }

        [Test]
        public void FollowsRemoval()
        {
            var inv = new Inventory();
            inv.Add(new Item("anvil", 9), 2);
            inv.Remove("anvil", 1);
            Assert.That(inv.TotalWeight(), Is.EqualTo(9));
        }
    }
}
