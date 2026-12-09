using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class InventoryTests
    {
        [Test]
        public void AddStacks()
        {
            var inv = new Inventory();
            inv.Add(new Item("rope", 2), 1);
            inv.Add(new Item("rope", 2), 2);
            Assert.That(inv.Count("rope"), Is.EqualTo(3));
            Assert.That(inv.Kinds, Is.EqualTo(1));
        }

        [Test]
        public void RemoveTooMany_Fails()
        {
            var inv = new Inventory();
            inv.Add(new Item("rope", 2), 1);
            Assert.That(inv.Remove("rope", 2), Is.False);
        }
    }
}
