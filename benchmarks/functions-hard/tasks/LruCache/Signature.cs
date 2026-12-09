using System.Collections.Generic;

namespace Game.Core
{
    public class LruCache<TKey, TValue>
    {
        public LruCache(int capacity) { throw new System.NotImplementedException(); }
        public int Count => throw new System.NotImplementedException();
        public int Evictions => throw new System.NotImplementedException();
        public void Put(TKey key, TValue value) { throw new System.NotImplementedException(); }
        public bool TryGet(TKey key, out TValue value) { throw new System.NotImplementedException(); }
        public TValue Get(TKey key) { throw new System.NotImplementedException(); }
        public bool Remove(TKey key) { throw new System.NotImplementedException(); }
        public IReadOnlyList<TKey> KeysByRecency() { throw new System.NotImplementedException(); }
    }
}
