# Shop and inventory

Build the shop system for a game: an item catalog, a coin wallet, a slot inventory, a shop that
buys and sells, and saving/loading through the storage interface that already exists in
`src/Storage.cs` (`IStorage`, `MemoryStorage`; don't change that file).

## Public API (the hidden tests use exactly this)

```csharp
namespace Game.Core
{
    public sealed class ItemDef
    {
        public ItemDef(string id, int price, int maxStack);
        public string Id { get; }
        public int Price { get; }
        public int MaxStack { get; }
    }

    public sealed class Catalog
    {
        public Catalog();
        public void Add(ItemDef item);
        public bool Contains(string id);
        public ItemDef Get(string id);
    }

    public sealed class Wallet
    {
        public Wallet(int coins = 0);
        public int Coins { get; }
        public event Action<int> Changed;
        public void Add(int amount);
        public bool TrySpend(int amount);
    }

    public sealed class Inventory
    {
        public Inventory(int slotCount, Catalog catalog);
        public int SlotCount { get; }
        public string SlotItem(int index);
        public int SlotQuantity(int index);
        public int Count(string id);
        public bool CanAdd(string id, int quantity);
        public int Add(string id, int quantity);
        public bool Remove(string id, int quantity);
    }

    public enum BuyResult { Ok, InvalidQuantity, UnknownItem, NotEnoughCoins, NoSpace }
    public enum SellResult { Ok, InvalidQuantity, UnknownItem, NotOwned }

    public sealed class Shop
    {
        public Shop(Catalog catalog, Wallet wallet, Inventory inventory);
        public BuyResult Buy(string id, int quantity = 1);
        public SellResult Sell(string id, int quantity = 1);
        public int SellPrice(string id);
        public void CloseVisit();
    }

    public static class ShopSave
    {
        public const string Key = "shop";
        public static void Save(IStorage storage, Wallet wallet, Inventory inventory);
        public static bool Load(IStorage storage, Wallet wallet, Inventory inventory);
    }
}
```

## Requirements

### Items and catalog
1. `ItemDef`: `id` must not be null or empty (`ArgumentException`); `price` must be 0 or more
   and `maxStack` 1 or more (`ArgumentOutOfRangeException`).
2. `Catalog.Add` throws `ArgumentException` if an item with the same id is already there.
   Ids are case-sensitive.
3. `Catalog.Get` throws `KeyNotFoundException` for an unknown id. `Contains` never throws.

### Wallet
4. `Coins` is never negative. `Wallet(coins)` with a negative number throws `ArgumentOutOfRangeException`.
5. `Add` and `TrySpend` throw `ArgumentOutOfRangeException` for a negative amount.
6. `TrySpend` returns false and changes nothing when there aren't enough coins.
7. `Changed` is raised with the new balance after every change of `Coins`, and only then
   (adding or spending 0 raises nothing).

### Inventory
8. The inventory has `slotCount` slots (1 or more, else `ArgumentOutOfRangeException`), numbered from 0.
   An empty slot has `SlotItem` null and `SlotQuantity` 0. A slot holds one item id, up to that
   item's `MaxStack`.
9. `Add` puts items first into slots that already hold that id and aren't full (lowest index first),
   then into empty slots (lowest index first). It adds as many as fit and returns how many did
   **not** fit (0 when all fit).
10. `CanAdd` says whether the whole quantity would fit, without changing anything.
11. `Remove` returns false and changes nothing when there are fewer than `quantity` of that id.
    Otherwise it takes from the slot with the highest index that holds the id first, then the next
    highest, and so on. A slot that reaches 0 becomes empty.
12. `Count` is the total over all slots (0 for ids not held).
13. `Add`, `CanAdd` and `Remove` throw `ArgumentOutOfRangeException` when `quantity` is less than 1,
    and `KeyNotFoundException` for an id that isn't in the catalog (`Count` just returns 0).

### Shop
14. `Buy` checks in this order and returns the first problem: `quantity` < 1 → `InvalidQuantity`;
    id not in catalog → `UnknownItem`; price × quantity more than the wallet's coins →
    `NotEnoughCoins`; not all of them fit in the inventory → `NoSpace`. On any problem nothing changes.
    On `Ok` the coins are spent and all items added.
15. `Sell` checks in this order: `quantity` < 1 → `InvalidQuantity`; unknown id → `UnknownItem`;
    the inventory holds fewer than `quantity` → `NotOwned`. On `Ok` the items are removed and the
    coins paid into the wallet.
16. Sell prices: items bought during the current visit sell back for their **full price**, the
    rest for `SellPrice(id)`, which is half the price rounded down. When selling, items bought this
    visit are used first. Example: price 7, bought 2 this visit, already owned 3 before: selling 3
    pays 7 + 7 + 3 = 17. Selling items reduces the count bought this visit by the number of
    full-price items sold.
17. `CloseVisit()` ends the visit: from then on everything sells at `SellPrice`. A new visit starts
    right away.
18. `SellPrice` throws `KeyNotFoundException` for an unknown id.

### Saving
19. `ShopSave.Save` writes the wallet's coins and every slot (in slot order, including empty slots)
    to `storage` under the key `ShopSave.Key`. You choose the text format.
20. `ShopSave.Load` returns false and changes nothing when nothing is stored under the key.
    Otherwise it replaces the wallet's coins and the inventory's contents with what was saved, so
    every slot has the same item and quantity as when saved, and returns true. Items whose id is no
    longer in the inventory's catalog are dropped.
21. Loading into an inventory with fewer slots than were saved keeps the first slots and drops the rest.
