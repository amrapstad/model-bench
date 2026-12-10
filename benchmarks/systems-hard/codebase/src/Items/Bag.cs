using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What the player carries during a run: up to MaxPerType of each item type.</summary>
    public sealed class Bag
    {
        public const int MaxPerType = 9;

        private readonly Dictionary<ItemType, int> _counts = new Dictionary<ItemType, int>();

        public int Count(ItemType type)
        {
            return _counts.TryGetValue(type, out int n) ? n : 0;
        }

        /// <summary>Adds as many as fit and returns how many were added.</summary>
        public int Add(ItemType type, int amount = 1)
        {
            if (amount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            int added = Math.Min(amount, MaxPerType - Count(type));
            if (added > 0)
            {
                _counts[type] = Count(type) + added;
            }
            return added;
        }

        /// <summary>Removes the amount if the bag has that many; otherwise changes nothing.</summary>
        public bool Remove(ItemType type, int amount = 1)
        {
            if (amount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            int have = Count(type);
            if (have < amount)
            {
                return false;
            }
            if (have == amount)
            {
                _counts.Remove(type);
            }
            else
            {
                _counts[type] = have - amount;
            }
            return true;
        }

        /// <summary>Every item type held, with its count, in ItemType order.</summary>
        public IReadOnlyList<KeyValuePair<ItemType, int>> All()
        {
            return _counts.OrderBy(kv => kv.Key).ToList();
        }

        public override string ToString()
        {
            var parts = All().Select(kv => $"{Items.Name(kv.Key)} x{kv.Value}").ToList();
            return parts.Count == 0 ? "empty" : string.Join(", ", parts);
        }
    }
}
