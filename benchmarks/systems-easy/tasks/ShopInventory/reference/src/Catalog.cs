using System;
using System.Collections.Generic;

namespace Game.Core
{
    public sealed class Catalog
    {
        private readonly Dictionary<string, ItemDef> _items = new Dictionary<string, ItemDef>(StringComparer.Ordinal);

        public void Add(ItemDef item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (_items.ContainsKey(item.Id)) throw new ArgumentException($"Duplicate item '{item.Id}'", nameof(item));
            _items[item.Id] = item;
        }

        public bool Contains(string id)
        {
            return id != null && _items.ContainsKey(id);
        }

        public ItemDef Get(string id)
        {
            if (id != null && _items.TryGetValue(id, out ItemDef item)) return item;
            throw new KeyNotFoundException($"Unknown item '{id}'");
        }
    }
}
