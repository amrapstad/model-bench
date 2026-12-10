using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class ShopSaveHidden
    {
        private static Catalog Items()
        {
            var c = new Catalog();
            c.Add(new ItemDef("potion", 6, 3));
            c.Add(new ItemDef("gem", 20, 5));
            return c;
        }

        [Test]
        public void Save_UsesKey()
        {
            var storage = new MemoryStorage();
            ShopSave.Save(storage, new Wallet(5), new Inventory(2, Items()));
            Assert.IsNotNull(storage.Read("shop"));
            Assert.AreEqual("shop", ShopSave.Key);
        }

        [Test]
        public void Load_NothingSaved_ReturnsFalseAndKeepsState()
        {
            var wallet = new Wallet(9);
            var inv = new Inventory(2, Items());
            inv.Add("gem", 1);
            Assert.IsFalse(ShopSave.Load(new MemoryStorage(), wallet, inv));
            Assert.AreEqual(9, wallet.Coins);
            Assert.AreEqual(1, inv.Count("gem"));
        }

        [Test]
        public void RoundTrip_KeepsSlotLayout()
        {
            var catalog = Items();
            var inv = new Inventory(4, catalog);
            inv.Add("potion", 4);              // slots 0 (3) and 1 (1)
            inv.Add("gem", 2);                 // slot 2
            inv.Remove("potion", 1);           // slot 1 empty again
            var storage = new MemoryStorage();
            ShopSave.Save(storage, new Wallet(42), inv);

            var wallet = new Wallet(1);
            var loaded = new Inventory(4, catalog);
            loaded.Add("gem", 5);              // replaced by the load
            Assert.IsTrue(ShopSave.Load(storage, wallet, loaded));
            Assert.AreEqual(42, wallet.Coins);
            Assert.AreEqual("potion", loaded.SlotItem(0));
            Assert.AreEqual(3, loaded.SlotQuantity(0));
            Assert.IsNull(loaded.SlotItem(1));
            Assert.AreEqual("gem", loaded.SlotItem(2));
            Assert.AreEqual(2, loaded.SlotQuantity(2));
            Assert.IsNull(loaded.SlotItem(3));
        }

        [Test]
        public void Load_DropsItemsMissingFromCatalog()
        {
            var full = Items();
            var inv = new Inventory(2, full);
            inv.Add("potion", 2);
            inv.Add("gem", 1);
            var storage = new MemoryStorage();
            ShopSave.Save(storage, new Wallet(0), inv);

            var smaller = new Catalog();
            smaller.Add(new ItemDef("gem", 20, 5));
            var loaded = new Inventory(2, smaller);
            ShopSave.Load(storage, new Wallet(), loaded);
            Assert.IsNull(loaded.SlotItem(0));
            Assert.AreEqual("gem", loaded.SlotItem(1));
            Assert.AreEqual(1, loaded.Count("gem"));
        }

        [Test]
        public void Load_IntoFewerSlots_KeepsFirst()
        {
            var catalog = Items();
            var inv = new Inventory(3, catalog);
            inv.Add("potion", 3);
            inv.Add("gem", 5);
            var storage = new MemoryStorage();
            ShopSave.Save(storage, new Wallet(0), inv);
            var loaded = new Inventory(1, catalog);
            ShopSave.Load(storage, new Wallet(), loaded);
            Assert.AreEqual(3, loaded.Count("potion"));
            Assert.AreEqual(0, loaded.Count("gem"));
        }

        [Test]
        public void Load_ZeroCoins()
        {
            var storage = new MemoryStorage();
            ShopSave.Save(storage, new Wallet(0), new Inventory(1, Items()));
            var wallet = new Wallet(50);
            ShopSave.Load(storage, wallet, new Inventory(1, Items()));
            Assert.AreEqual(0, wallet.Coins);
        }
    }
}
