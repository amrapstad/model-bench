using System;
using System.Collections.Generic;

namespace Game
{
    /// <summary>One inventory slot: an item id and how many of it. Empty when ItemId is null.</summary>
    public sealed class Slot
    {
        public string ItemId { get; internal set; }
        public int Count { get; internal set; }
        public bool IsEmpty => ItemId == null;

        internal void Clear()
        {
            ItemId = null;
            Count = 0;
        }
    }

    /// <summary>A fixed number of slots. Each slot holds up to MaxStack of one item.</summary>
    public sealed class Inventory
    {
        private readonly Slot[] _slots;

        public Inventory(int size, int maxStack)
        {
            if (size < 1) throw new ArgumentOutOfRangeException(nameof(size));
            if (maxStack < 1) throw new ArgumentOutOfRangeException(nameof(maxStack));
            _slots = new Slot[size];
            for (int i = 0; i < size; i++)
            {
                _slots[i] = new Slot();
            }
            MaxStack = maxStack;
        }

        public int Size => _slots.Length;
        public int MaxStack { get; }

        /// <summary>Raised with the slot index whenever a slot's contents change.</summary>
        public event Action<int> SlotChanged;

        public Slot GetSlot(int index)
        {
            if (index < 0 || index >= _slots.Length) throw new ArgumentOutOfRangeException(nameof(index));
            return _slots[index];
        }

        /// <summary>Adds items, topping up existing stacks first. Returns how many did not fit.</summary>
        public int Add(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId)) throw new ArgumentException("item id is required", nameof(itemId));
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            int left = count;
            for (int i = 0; i < _slots.Length && left > 0; i++)
            {
                Slot s = _slots[i];
                if (s.ItemId == itemId && s.Count < MaxStack)
                {
                    int put = Math.Min(MaxStack - s.Count, left);
                    s.Count += put;
                    left -= put;
                    SlotChanged?.Invoke(i);
                }
            }
            while (left > 0)
            {
                int free = FindFreeSlot();
                if (free < 0)
                {
                    break;
                }
                int put = Math.Min(MaxStack, left);
                _slots[free].ItemId = itemId;
                _slots[free].Count = put;
                left -= put;
                SlotChanged?.Invoke(free);
            }
            return left;
        }

        /// <summary>Index of the first empty slot, or -1 when every slot is in use.</summary>
        public int FindFreeSlot()
        {
            for (int i = 0; i <= _slots.Length; i++)
            {
                if (_slots[i].IsEmpty)
                {
                    return i;
                }
            }
            return -1;
        }

        public int CountOf(string itemId)
        {
            int total = 0;
            foreach (Slot s in _slots)
            {
                if (s.ItemId == itemId)
                {
                    total += s.Count;
                }
            }
            return total;
        }

        /// <summary>Removes count items, taking from the last slots first.
        /// Returns false, and removes nothing, when there are fewer than count.</summary>
        public bool Remove(string itemId, int count)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            if (CountOf(itemId) <= count)
            {
                return false;
            }
            int left = count;
            for (int i = _slots.Length - 1; i >= 0 && left > 0; i--)
            {
                Slot s = _slots[i];
                if (s.ItemId != itemId)
                {
                    continue;
                }
                int take = Math.Min(s.Count, left);
                s.Count -= take;
                left -= take;
                if (s.Count == 0)
                {
                    s.Clear();
                }
                SlotChanged?.Invoke(i);
            }
            return true;
        }

        /// <summary>Moves every non-empty slot to the front, keeping their order.</summary>
        public void Compact()
        {
            var kept = new List<Slot>();
            foreach (Slot s in _slots)
            {
                if (!s.IsEmpty)
                {
                    kept.Add(new Slot { ItemId = s.ItemId, Count = s.Count });
                }
            }
            for (int i = 0; i < _slots.Length; i++)
            {
                if (i < kept.Count)
                {
                    _slots[i].ItemId = kept[i].ItemId;
                    _slots[i].Count = kept[i].Count;
                }
                else
                {
                    _slots[i].Clear();
                }
                SlotChanged?.Invoke(i);
            }
        }
    }
}
