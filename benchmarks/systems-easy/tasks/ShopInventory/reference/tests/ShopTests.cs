using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class ShopTests
    {
        private static Catalog MakeCatalog()
        {
            var catalog = new Catalog();
            catalog.Add(new ItemDef("potion", 8, 3));
            return catalog;
        }

        [Test]
        public void ItemDef_KeepsValues()
        {
            var item = new ItemDef("potion", 8, 3);
            Assert.AreEqual(8, item.Price);
        }

        [Test]
        public void Wallet_Spends()
        {
            var wallet = new Wallet(10);
            Assert.IsTrue(wallet.TrySpend(4));
            Assert.AreEqual(6, wallet.Coins);
        }

        [Test]
        public void Inventory_Stacks()
        {
            var inventory = new Inventory(2, MakeCatalog());
            Assert.AreEqual(1, inventory.Add("potion", 7));
        }

        [Test]
        public void Shop_RefundsThisVisit()
        {
            var catalog = MakeCatalog();
            var wallet = new Wallet(20);
            var shop = new Shop(catalog, wallet, new Inventory(2, catalog));
            shop.Buy("potion", 2);
            shop.Sell("potion", 2);
            Assert.AreEqual(20, wallet.Coins);
        }

        [Test]
        public void ShopSave_RoundTrip()
        {
            var catalog = MakeCatalog();
            var storage = new MemoryStorage();
            var inventory = new Inventory(2, catalog);
            inventory.Add("potion", 2);
            ShopSave.Save(storage, new Wallet(3), inventory);
            var wallet = new Wallet();
            var loaded = new Inventory(2, catalog);
            Assert.IsTrue(ShopSave.Load(storage, wallet, loaded));
            Assert.AreEqual(2, loaded.Count("potion"));
            Assert.AreEqual(3, wallet.Coins);
        }
    }
}
