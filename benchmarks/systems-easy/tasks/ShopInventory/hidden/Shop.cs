using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class ShopHidden
    {
        private Catalog _catalog;
        private Wallet _wallet;
        private Inventory _inv;
        private Shop _shop;

        [SetUp]
        public void Make()
        {
            _catalog = new Catalog();
            _catalog.Add(new ItemDef("potion", 7, 5));
            _catalog.Add(new ItemDef("gem", 20, 2));
            _catalog.Add(new ItemDef("pebble", 1, 99));
            _wallet = new Wallet(100);
            _inv = new Inventory(2, _catalog);
            _shop = new Shop(_catalog, _wallet, _inv);
        }

        [Test]
        public void Buy_Ok_SpendsAndAdds()
        {
            Assert.AreEqual(BuyResult.Ok, _shop.Buy("potion", 3));
            Assert.AreEqual(79, _wallet.Coins);
            Assert.AreEqual(3, _inv.Count("potion"));
        }

        [Test]
        public void Buy_DefaultQuantityIsOne()
        {
            Assert.AreEqual(BuyResult.Ok, _shop.Buy("gem"));
            Assert.AreEqual(1, _inv.Count("gem"));
        }

        [Test]
        public void Buy_ChecksInOrder()
        {
            Assert.AreEqual(BuyResult.InvalidQuantity, _shop.Buy("sword", 0));
            Assert.AreEqual(BuyResult.UnknownItem, _shop.Buy("sword", 999));
            Assert.AreEqual(BuyResult.NotEnoughCoins, _shop.Buy("gem", 9));     // too expensive and too many
            Assert.AreEqual(BuyResult.NoSpace, _shop.Buy("gem", 5));            // affordable, 4 slots of room
            Assert.AreEqual(100, _wallet.Coins);
            Assert.AreEqual(0, _inv.Count("gem"));
        }

        [Test]
        public void Buy_NoSpaceChangesNothing()
        {
            _wallet.Add(100);
            _shop.Buy("pebble", 99);
            _shop.Buy("potion", 1);
            Assert.AreEqual(BuyResult.NoSpace, _shop.Buy("gem", 1));
            Assert.AreEqual(BuyResult.NoSpace, _shop.Buy("potion", 5));   // 4 fit, not 5
            Assert.AreEqual(1, _inv.Count("potion"));
            Assert.AreEqual(200 - 99 * 1 - 7, _wallet.Coins);
        }

        [Test]
        public void Sell_ChecksInOrder()
        {
            Assert.AreEqual(SellResult.InvalidQuantity, _shop.Sell("sword", -2));
            Assert.AreEqual(SellResult.UnknownItem, _shop.Sell("sword", 1));
            Assert.AreEqual(SellResult.NotOwned, _shop.Sell("potion", 1));
            _shop.Buy("potion", 2);
            Assert.AreEqual(SellResult.NotOwned, _shop.Sell("potion", 3));
            Assert.AreEqual(2, _inv.Count("potion"));
        }

        [Test]
        public void SellPrice_IsHalfRoundedDown()
        {
            Assert.AreEqual(3, _shop.SellPrice("potion"));
            Assert.AreEqual(10, _shop.SellPrice("gem"));
            Assert.AreEqual(0, _shop.SellPrice("pebble"));
            Assert.Throws<KeyNotFoundException>(() => _shop.SellPrice("sword"));
        }

        [Test]
        public void Sell_BoughtThisVisit_FullRefund()
        {
            _shop.Buy("potion", 2);
            Assert.AreEqual(SellResult.Ok, _shop.Sell("potion", 2));
            Assert.AreEqual(100, _wallet.Coins);
            Assert.AreEqual(0, _inv.Count("potion"));
        }

        [Test]
        public void Sell_AfterCloseVisit_HalfPrice()
        {
            _shop.Buy("potion", 2);
            _shop.CloseVisit();
            _shop.Sell("potion", 2);
            Assert.AreEqual(100 - 14 + 6, _wallet.Coins);
        }

        [Test]
        public void Sell_MixedRefund_UsesThisVisitFirst()
        {
            _shop.Buy("potion", 3);
            _shop.CloseVisit();
            _shop.Buy("potion", 2);            // 3 old + 2 this visit; coins 100 - 35 = 65
            _shop.Sell("potion", 3);           // 7 + 7 + 3
            Assert.AreEqual(65 + 17, _wallet.Coins);
            _shop.Sell("potion", 1);           // no full-price ones left
            Assert.AreEqual(65 + 17 + 3, _wallet.Coins);
        }

        [Test]
        public void Sell_ItemsNotFromShop_HalfPrice()
        {
            _inv.Add("gem", 2);
            _shop.Sell("gem", 1);
            Assert.AreEqual(110, _wallet.Coins);
        }

        [Test]
        public void Sell_RefundIsPerItemId()
        {
            _shop.Buy("gem", 1);               // 80 left
            _inv.Add("potion", 1);
            _shop.Sell("potion", 1);           // never bought: half price
            Assert.AreEqual(83, _wallet.Coins);
        }
    }
}
