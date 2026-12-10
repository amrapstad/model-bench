using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>The floors of one run, from floor 1 at the bottom to the top.</summary>
    public sealed class Tower
    {
        private readonly List<Floor> _floors;

        public Tower(IEnumerable<Floor> floors)
        {
            _floors = (floors ?? throw new ArgumentNullException(nameof(floors))).ToList();
            if (_floors.Count == 0)
            {
                throw new ArgumentException("A tower needs at least one floor", nameof(floors));
            }
            for (int i = 0; i < _floors.Count; i++)
            {
                if (_floors[i].Number != i + 1)
                {
                    throw new ArgumentException($"Floor {i + 1} is numbered {_floors[i].Number}", nameof(floors));
                }
            }
        }

        public int Height => _floors.Count;
        public IReadOnlyList<Floor> Floors => _floors;

        /// <summary>The floor with this number (1 = bottom).</summary>
        public Floor Floor(int number)
        {
            if (number < 1 || number > _floors.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(number));
            }
            return _floors[number - 1];
        }
    }
}
