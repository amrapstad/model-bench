using System;
using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class ShopBasicsHidden
    {
        [Test]
        public void Item_RejectsBadValues()
        {
            Assert.Throws<ArgumentException>(() => new ItemDef("", 1, 1));
            Assert.Throws<ArgumentException>(() => new ItemDef(null, 1, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemDef("a", -1, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ItemDef("a", 1, 0));
            Assert.DoesNotThrow(() => new ItemDef("free", 0, 1));
        }

        [Test]
        public void Catalog_DuplicateIdThrows()
        {
            var c = new Catalog();
            c.Add(new ItemDef("potion", 5, 3));
            Assert.Throws<ArgumentException>(() => c.Add(new ItemDef("potion", 9, 9)));
            Assert.DoesNotThrow(() => c.Add(new ItemDef("Potion", 9, 9)));
        }

        [Test]
        public void Catalog_GetAndContains()
        {
            var c = new Catalog();
            c.Add(new ItemDef("gem", 20, 5));
            Assert.AreEqual(20, c.Get("gem").Price);
            Assert.IsTrue(c.Contains("gem"));
            Assert.IsFalse(c.Contains("GEM"));
            Assert.IsFalse(c.Contains(null));
            Assert.Throws<KeyNotFoundException>(() => c.Get("rope"));
        }

        [Test]
        public void Wallet_NegativeValuesThrow()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(-1));
            var w = new Wallet(5);
            Assert.Throws<ArgumentOutOfRangeException>(() => w.Add(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => w.TrySpend(-1));
        }

        [Test]
        public void Wallet_SpendTooMuchChangesNothing()
        {
            var w = new Wallet(10);
            Assert.IsFalse(w.TrySpend(11));
            Assert.AreEqual(10, w.Coins);
            Assert.IsTrue(w.TrySpend(10));
            Assert.AreEqual(0, w.Coins);
        }

        [Test]
        public void Wallet_ChangedOnlyOnRealChanges()
        {
            var w = new Wallet(3);
            var seen = new List<int>();
            w.Changed += seen.Add;
            w.Add(4);
            w.Add(0);
            w.TrySpend(0);
            w.TrySpend(100);
            w.TrySpend(2);
            CollectionAssert.AreEqual(new[] { 7, 5 }, seen);
        }
    }
}
