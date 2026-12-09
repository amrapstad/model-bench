using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public class LruCache<TKey, TValue>
    {
        // Typical mistake: updating an existing key doesn't make it the most recently used.
        readonly int capacity;
        readonly Dictionary<TKey, LinkedListNode<(TKey key, TValue value)>> map = new Dictionary<TKey, LinkedListNode<(TKey, TValue)>>();
        readonly LinkedList<(TKey key, TValue value)> order = new LinkedList<(TKey, TValue)>();

        public LruCache(int capacity)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            this.capacity = capacity;
        }

        public int Count => map.Count;
        public int Evictions { get; private set; }

        public void Put(TKey key, TValue value)
        {
            if (map.TryGetValue(key, out var node)) { node.Value = (key, value); return; }
            if (map.Count == capacity)
            {
                map.Remove(order.Last.Value.key);
                order.RemoveLast();
                Evictions++;
            }
            map[key] = order.AddFirst((key, value));
        }

        public bool TryGet(TKey key, out TValue value)
        {
            if (!map.TryGetValue(key, out var node)) { value = default; return false; }
            order.Remove(node);
            order.AddFirst(node);
            value = node.Value.value;
            return true;
        }

        public TValue Get(TKey key)
        {
            if (!TryGet(key, out var value)) throw new KeyNotFoundException();
            return value;
        }

        public bool Remove(TKey key)
        {
            if (!map.TryGetValue(key, out var node)) return false;
            order.Remove(node);
            map.Remove(key);
            return true;
        }

        public IReadOnlyList<TKey> KeysByRecency() => order.Select(n => n.key).ToList();
    }
}
