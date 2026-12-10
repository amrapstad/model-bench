using System;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class InventoryTests
    {
        [Test]
        public void AddStacksThenUsesFreeSlots()
        {
            var inv = new Inventory(3, 5);
            Assert.AreEqual(0, inv.Add("gem", 7));
            Assert.AreEqual(5, inv.GetSlot(0).Count);
            Assert.AreEqual(2, inv.GetSlot(1).Count);
            Assert.AreEqual(0, inv.Add("gem", 2));
            Assert.AreEqual(4, inv.GetSlot(1).Count);
        }

        [Test]
        public void FindFreeSlot_FullReturnsMinusOne()
        {
            var inv = new Inventory(2, 1);
            inv.Add("a", 1);
            inv.Add("b", 1);
            Assert.AreEqual(-1, inv.FindFreeSlot());
        }

        [Test]
        public void Add_WhenFullReturnsLeftover()
        {
            var inv = new Inventory(2, 3);
            Assert.AreEqual(4, inv.Add("gem", 10));
            Assert.AreEqual(6, inv.CountOf("gem"));
        }

        [Test]
        public void Remove_ExactlyAll()
        {
            var inv = new Inventory(3, 5);
            inv.Add("gem", 7);
            Assert.IsTrue(inv.Remove("gem", 7));
            Assert.AreEqual(0, inv.CountOf("gem"));
            Assert.IsTrue(inv.GetSlot(0).IsEmpty);
        }

        [Test]
        public void Remove_TooManyChangesNothing()
        {
            var inv = new Inventory(3, 5);
            inv.Add("gem", 3);
            Assert.IsFalse(inv.Remove("gem", 4));
            Assert.AreEqual(3, inv.CountOf("gem"));
        }

        [Test]
        public void Remove_TakesFromLastSlotFirst()
        {
            var inv = new Inventory(3, 5);
            inv.Add("gem", 7);
            Assert.IsTrue(inv.Remove("gem", 3));
            Assert.AreEqual(4, inv.GetSlot(0).Count);
            Assert.IsTrue(inv.GetSlot(1).IsEmpty);
        }

        [Test]
        public void CompactMovesItemsForward()
        {
            var inv = new Inventory(3, 2);
            inv.Add("a", 2);
            inv.Add("b", 2);
            inv.Remove("a", 1);
            inv.Remove("a", 1);
            inv.Compact();
            Assert.AreEqual("b", inv.GetSlot(0).ItemId);
            Assert.IsTrue(inv.GetSlot(1).IsEmpty);
        }
    }
}
