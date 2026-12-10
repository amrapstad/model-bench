using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>One floor of the tower: enemies that guard it and pickups that lie on it.</summary>
    public sealed class Floor
    {
        private readonly List<Enemy> _enemies;
        private readonly List<Pickup> _pickups;

        public Floor(int number, IEnumerable<Enemy> enemies, IEnumerable<Pickup> pickups, bool isBoss = false)
        {
            if (number < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Floors are numbered from 1");
            }
            Number = number;
            _enemies = (enemies ?? Enumerable.Empty<Enemy>()).ToList();
            _pickups = (pickups ?? Enumerable.Empty<Pickup>()).ToList();
            IsBoss = isBoss;
        }

        public int Number { get; }
        public bool IsBoss { get; }
        public IReadOnlyList<Enemy> Enemies => _enemies;
        public IReadOnlyList<Pickup> Pickups => _pickups;
        public IEnumerable<Enemy> AliveEnemies => _enemies.Where(e => e.IsAlive);

        /// <summary>A floor is cleared when every enemy on it is defeated.</summary>
        public bool IsCleared => !AliveEnemies.Any();

        /// <summary>The first enemy still alive, or null.</summary>
        public Enemy NextEnemy()
        {
            return AliveEnemies.FirstOrDefault();
        }

        /// <summary>Removes and returns every pickup on the floor.</summary>
        public IReadOnlyList<Pickup> TakePickups()
        {
            var taken = _pickups.ToList();
            _pickups.Clear();
            return taken;
        }
    }
}
