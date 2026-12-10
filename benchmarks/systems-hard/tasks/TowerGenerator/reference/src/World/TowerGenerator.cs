using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>Seeded towers: the same seed and rules always give the same floors.</summary>
    public sealed class TowerGenerator
    {
        public const int MaxFloors = 100;

        public TowerGenerator(DifficultyRules rules)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        public DifficultyRules Rules { get; }

        public Tower Generate(int seed, int floors)
        {
            if (floors < 1 || floors > MaxFloors) throw new ArgumentOutOfRangeException(nameof(floors));
            return new Tower(Enumerable.Range(1, floors).Select(n => GenerateFloor(seed, n)));
        }

        public Floor GenerateFloor(int seed, int number)
        {
            if (number < 1) throw new ArgumentOutOfRangeException(nameof(number));
            var rng = new Rng(unchecked(seed * 7919 + number));
            var allowed = Rules.AllowedEnemies(number);
            var enemies = new List<Enemy>();
            for (int i = 0; i < Rules.EnemyCount(number); i++) enemies.Add(new Enemy(rng.Pick(allowed)));
            var pickups = new List<Pickup>();
            if (Rules.IsBossFloor(number))
            {
                pickups.Add(Pickup.OfItem(ItemType.Gem));
            }
            else
            {
                pickups.Add(Pickup.Coins(rng.Next(number, 3 * number + 1)));
                bool beforeBoss = Rules.IsBossFloor(number + 1);
                if (rng.Chance(0.3) || beforeBoss) pickups.Add(Pickup.OfItem(ItemType.Potion));
                if (rng.Chance(0.2) && number >= 3) pickups.Add(Pickup.OfItem(ItemType.Bomb));
            }
            return new Floor(number, enemies, pickups, Rules.IsBossFloor(number));
        }
    }
}
