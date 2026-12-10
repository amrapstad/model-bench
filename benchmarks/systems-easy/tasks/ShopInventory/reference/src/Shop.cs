using System;
using System.Collections.Generic;

namespace Game.Core
{
    public enum BuyResult { Ok, InvalidQuantity, UnknownItem, NotEnoughCoins, NoSpace }

    public enum SellResult { Ok, InvalidQuantity, UnknownItem, NotOwned }

    public sealed class Shop
    {
        private readonly Catalog _catalog;
        private readonly Wallet _wallet;
        private readonly Inventory _inventory;
        private readonly Dictionary<string, int> _boughtThisVisit = new Dictionary<string, int>();

        public Shop(Catalog catalog, Wallet wallet, Inventory inventory)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        }

        public BuyResult Buy(string id, int quantity = 1)
        {
            if (quantity < 1) return BuyResult.InvalidQuantity;
            if (!_catalog.Contains(id)) return BuyResult.UnknownItem;
            long cost = (long)_catalog.Get(id).Price * quantity;
            if (cost > _wallet.Coins) return BuyResult.NotEnoughCoins;
            if (!_inventory.CanAdd(id, quantity)) return BuyResult.NoSpace;
            _wallet.TrySpend((int)cost);
            _inventory.Add(id, quantity);
            _boughtThisVisit[id] = Bought(id) + quantity;
            return BuyResult.Ok;
        }

        public SellResult Sell(string id, int quantity = 1)
        {
            if (quantity < 1) return SellResult.InvalidQuantity;
            if (!_catalog.Contains(id)) return SellResult.UnknownItem;
            if (_inventory.Count(id) < quantity) return SellResult.NotOwned;
            int full = Math.Min(quantity, Bought(id));
            int pay = full * _catalog.Get(id).Price + (quantity - full) * SellPrice(id);
            _inventory.Remove(id, quantity);
            _boughtThisVisit[id] = Bought(id) - full;
            _wallet.Add(pay);
            return SellResult.Ok;
        }

        public int SellPrice(string id)
        {
            return _catalog.Get(id).Price / 2;
        }

        public void CloseVisit()
        {
            _boughtThisVisit.Clear();
        }

        private int Bought(string id)
        {
            return _boughtThisVisit.TryGetValue(id, out int n) ? n : 0;
        }
    }
}
