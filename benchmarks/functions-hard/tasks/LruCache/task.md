Implement `LruCache<TKey, TValue>`, a fixed-size cache for loaded level chunks that throws out the **least recently used** entry when it is full.

- `new LruCache(capacity)`: capacity below 1 throws `ArgumentOutOfRangeException`.
- `Put(key, value)`: an existing key gets the new value and becomes the most recently used (nothing is evicted). A new key, when the cache is full, first evicts the least recently used entry and increases `Evictions` by 1.
- `TryGet(key, out value)`: a hit returns true and makes the key the most recently used; a miss returns false and `default` for the value.
- `Get(key)`: like `TryGet`, but a missing key throws `KeyNotFoundException`.
- `Remove(key)`: returns whether the key was there. Removing is not an eviction.
- `Count`: the number of entries. `Evictions`: how many entries were evicted so far.
- `KeysByRecency()`: all keys, **most recently used first**.
- Every operation must be fast: about constant time (the tests time 200,000 operations on a large cache).
