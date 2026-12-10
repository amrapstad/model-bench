using System;

namespace Game.Core
{
    /// <summary>Something lying on a floor: a pile of coins or one item.</summary>
    public sealed class Pickup
    {
        private Pickup(bool isCoins, int amount, ItemType item)
        {
            IsCoins = isCoins;
            Amount = amount;
            Item = item;
        }

        public bool IsCoins { get; }

        /// <summary>Number of coins, or 1 for an item.</summary>
        public int Amount { get; }

        /// <summary>The item; only meaningful when IsCoins is false.</summary>
        public ItemType Item { get; }

        public static Pickup Coins(int amount)
        {
            if (amount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            return new Pickup(true, amount, default);
        }

        public static Pickup OfItem(ItemType item)
        {
            return new Pickup(false, 1, item);
        }

        public override string ToString()
        {
            return IsCoins ? $"coins {Amount}" : Items.Name(Item);
        }
    }
}
