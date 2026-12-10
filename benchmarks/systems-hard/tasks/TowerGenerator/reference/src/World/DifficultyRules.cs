using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What a generated tower may contain on each floor.</summary>
    public sealed class DifficultyRules
    {
        public static DifficultyRules Normal { get; } = new DifficultyRules("normal", 5, 1.0, 1, 6, 9, 3, 6, 10);
        public static DifficultyRules Hard { get; } = new DifficultyRules("hard", 4, 1.5, 2, 8, 7, 2, 5, 8);

        private readonly int _baseCount;
        private readonly int _maxCount;
        private readonly int _slimeLast;
        private readonly int _goblinFrom;
        private readonly int _skeletonFrom;
        private readonly int _golemFrom;

        private DifficultyRules(string name, int bossEvery, double multiplier, int baseCount, int maxCount,
                                int slimeLast, int goblinFrom, int skeletonFrom, int golemFrom)
        {
            Name = name;
            BossEvery = bossEvery;
            ScoreMultiplier = multiplier;
            _baseCount = baseCount;
            _maxCount = maxCount;
            _slimeLast = slimeLast;
            _goblinFrom = goblinFrom;
            _skeletonFrom = skeletonFrom;
            _golemFrom = golemFrom;
        }

        public string Name { get; }
        public int BossEvery { get; }
        public double ScoreMultiplier { get; }

        public bool IsBossFloor(int floor)
        {
            Check(floor);
            return floor % BossEvery == 0;
        }

        public int EnemyCount(int floor)
        {
            return IsBossFloor(floor) ? 1 : Math.Min(_maxCount, _baseCount + floor / 2);
        }

        public IReadOnlyList<EnemyKind> AllowedEnemies(int floor)
        {
            if (IsBossFloor(floor)) return new[] { EnemyKind.Dragon };
            var kinds = new List<EnemyKind>();
            if (floor <= _slimeLast) kinds.Add(EnemyKind.Slime);
            kinds.Add(EnemyKind.Bat);
            if (floor >= _goblinFrom) kinds.Add(EnemyKind.Goblin);
            if (floor >= _skeletonFrom) kinds.Add(EnemyKind.Skeleton);
            if (floor >= _golemFrom) kinds.Add(EnemyKind.Golem);
            return kinds;
        }

        private static void Check(int floor)
        {
            if (floor < 1) throw new ArgumentOutOfRangeException(nameof(floor));
        }
    }
}
