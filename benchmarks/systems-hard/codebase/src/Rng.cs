using System;
using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>
    /// Deterministic random numbers (xorshift32). The same seed gives the same sequence on every
    /// machine and .NET version, which System.Random does not promise.
    /// </summary>
    public sealed class Rng
    {
        private uint _state;

        public Rng(int seed)
        {
            _state = unchecked((uint)seed) ^ 0x9E3779B9u;
            if (_state == 0)
            {
                _state = 0x6D2B79F5u;
            }
            for (int i = 0; i < 4; i++)
            {
                NextUInt();
            }
        }

        public uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        /// <summary>A number from minInclusive up to, but not including, maxExclusive.</summary>
        public int Next(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive must be greater than minInclusive");
            }
            uint range = (uint)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextUInt() % range);
        }

        /// <summary>A number in [0, 1).</summary>
        public double NextDouble()
        {
            return NextUInt() / 4294967296.0;
        }

        /// <summary>True with the given probability (0 = never, 1 = always).</summary>
        public bool Chance(double probability)
        {
            return NextDouble() < probability;
        }

        public T Pick<T>(IReadOnlyList<T> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("Nothing to pick from", nameof(items));
            }
            return items[Next(0, items.Count)];
        }
    }
}
