using System;
using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class InventoryHidden
    {
        private static Catalog Items()
        {
            var c = new Catalog();
            c.Add(new ItemDef("potion", 6, 3));
            c.Add(new ItemDef("gem", 20, 5));
            c.Add(new ItemDef("rope", 2, 1));
            return c;
        }

        [Test]
        public void Inventory_StartsEmpty()
        {
            var inv = new Inventory(4, Items());
            Assert.AreEqual(4, inv.SlotCount);
            for (int i = 0; i < 4; i++)
            {
                Assert.IsNull(inv.SlotItem(i));
                Assert.AreEqual(0, inv.SlotQuantity(i));
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => new Inventory(0, Items()));
        }

        [Test]
        public void Inventory_AddSplitsIntoStacks()
        {
            var inv = new Inventory(4, Items());
            Assert.AreEqual(0, inv.Add("potion", 7));
            Assert.AreEqual("potion", inv.SlotItem(0));
            Assert.AreEqual(3, inv.SlotQuantity(0));
            Assert.AreEqual(3, inv.SlotQuantity(1));
            Assert.AreEqual(1, inv.SlotQuantity(2));
            Assert.AreEqual(7, inv.Count("potion"));
        }

        [Test]
        public void Inventory_AddFillsPartialStackFirst()
        {
            var inv = new Inventory(4, Items());
            inv.Add("potion", 1);
            inv.Add("gem", 1);
            inv.Add("potion", 3);
            Assert.AreEqual(3, inv.SlotQuantity(0));
            Assert.AreEqual("gem", inv.SlotItem(1));
            Assert.AreEqual("potion", inv.SlotItem(2));
            Assert.AreEqual(1, inv.SlotQuantity(2));
        }

        [Test]
        public void Inventory_AddUsesLowestEmptySlot()
        {
            var inv = new Inventory(3, Items());
            inv.Add("rope", 3);
            inv.Remove("rope", 1);           // empties slot 2 (highest first)
            inv.Remove("rope", 1);           // empties slot 1
            inv.Add("gem", 2);
            Assert.AreEqual("rope", inv.SlotItem(0));
            Assert.AreEqual("gem", inv.SlotItem(1));
            Assert.IsNull(inv.SlotItem(2));
        }

        [Test]
        public void Inventory_AddReturnsWhatDidNotFit()
        {
            var inv = new Inventory(2, Items());
            Assert.AreEqual(4, inv.Add("potion", 10));
            Assert.AreEqual(6, inv.Count("potion"));
        }

        [Test]
        public void Inventory_CanAddChangesNothing()
        {
            var inv = new Inventory(2, Items());
            inv.Add("gem", 4);
            Assert.IsTrue(inv.CanAdd("gem", 6));
            Assert.IsFalse(inv.CanAdd("gem", 7));
            Assert.AreEqual(4, inv.Count("gem"));
            Assert.IsNull(inv.SlotItem(1));
        }

        [Test]
        public void Inventory_RemoveTakesFromHighestSlot()
        {
            var inv = new Inventory(4, Items());
            inv.Add("potion", 7);            // 3, 3, 1
            Assert.IsTrue(inv.Remove("potion", 2));
            Assert.AreEqual(3, inv.SlotQuantity(0));
            Assert.AreEqual(2, inv.SlotQuantity(1));
            Assert.IsNull(inv.SlotItem(2));
            Assert.AreEqual(0, inv.SlotQuantity(2));
        }

        [Test]
        public void Inventory_RemoveTooManyChangesNothing()
        {
            var inv = new Inventory(4, Items());
            inv.Add("gem", 3);
            Assert.IsFalse(inv.Remove("gem", 4));
            Assert.AreEqual(3, inv.Count("gem"));
            Assert.IsFalse(inv.Remove("potion", 1));
        }

        [Test]
        public void Inventory_BadArgumentsThrow()
        {
            var inv = new Inventory(2, Items());
            Assert.Throws<ArgumentOutOfRangeException>(() => inv.Add("gem", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => inv.Remove("gem", 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => inv.CanAdd("gem", -1));
            Assert.Throws<KeyNotFoundException>(() => inv.Add("sword", 1));
            Assert.Throws<KeyNotFoundException>(() => inv.Remove("sword", 1));
            Assert.AreEqual(0, inv.Count("sword"));
        }
    }
}
