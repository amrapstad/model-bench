using System;
using System.Collections.Generic;

namespace Game.Core
{
    public sealed class Inventory
    {
        private readonly string[] _ids;
        private readonly int[] _counts;
        private readonly Catalog _catalog;

        public Inventory(int slotCount, Catalog catalog)
        {
            if (slotCount < 1) throw new ArgumentOutOfRangeException(nameof(slotCount));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _ids = new string[slotCount];
            _counts = new int[slotCount];
        }

        public int SlotCount => _ids.Length;
        internal Catalog Catalog => _catalog;

        public string SlotItem(int index) => _ids[index];
        public int SlotQuantity(int index) => _counts[index];

        public int Count(string id)
        {
            int total = 0;
            for (int i = 0; i < _ids.Length; i++)
                if (_ids[i] == id) total += _counts[i];
            return total;
        }

        public bool CanAdd(string id, int quantity)
        {
            return Room(id, quantity) >= quantity;
        }

        public int Add(string id, int quantity)
        {
            Check(id, quantity);
            int max = _catalog.Get(id).MaxStack;
            int left = quantity;
            for (int i = 0; i < _ids.Length && left > 0; i++)
            {
                if (_ids[i] == id && _counts[i] < max)
                {
                    int put = Math.Min(left, max - _counts[i]);
                    _counts[i] += put;
                    left -= put;
                }
            }
            for (int i = 0; i < _ids.Length && left > 0; i++)
            {
                if (_ids[i] == null)
                {
                    int put = Math.Min(left, max);
                    _ids[i] = id;
                    _counts[i] = put;
                    left -= put;
                }
            }
            return left;
        }

        public bool Remove(string id, int quantity)
        {
            Check(id, quantity);
            if (Count(id) < quantity) return false;
            int left = quantity;
            for (int i = _ids.Length - 1; i >= 0 && left > 0; i--)
            {
                if (_ids[i] != id) continue;
                int take = Math.Min(left, _counts[i]);
                _counts[i] -= take;
                left -= take;
                if (_counts[i] == 0) _ids[i] = null;
            }
            return true;
        }

        internal void Clear()
        {
            for (int i = 0; i < _ids.Length; i++)
            {
                _ids[i] = null;
                _counts[i] = 0;
            }
        }

        internal void SetSlot(int index, string id, int quantity)
        {
            _ids[index] = quantity > 0 ? id : null;
            _counts[index] = quantity > 0 ? quantity : 0;
        }

        /// <summary>How many of id would fit (checks arguments).</summary>
        private int Room(string id, int quantity)
        {
            Check(id, quantity);
            int max = _catalog.Get(id).MaxStack;
            int room = 0;
            for (int i = 0; i < _ids.Length; i++)
            {
                if (_ids[i] == null) room += max;
                else if (_ids[i] == id) room += Math.Max(0, max - _counts[i]);
            }
            return room;
        }

        private void Check(string id, int quantity)
        {
            if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (!_catalog.Contains(id)) throw new KeyNotFoundException($"Unknown item '{id}'");
        }
    }
}
