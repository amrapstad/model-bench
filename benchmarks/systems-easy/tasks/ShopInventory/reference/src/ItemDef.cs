using System;

namespace Game.Core
{
    public sealed class ItemDef
    {
        public ItemDef(string id, int price, int maxStack)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("id is required", nameof(id));
            if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));
            if (maxStack < 1) throw new ArgumentOutOfRangeException(nameof(maxStack));
            Id = id;
            Price = price;
            MaxStack = maxStack;
        }

        public string Id { get; }
        public int Price { get; }
        public int MaxStack { get; }
    }
}
