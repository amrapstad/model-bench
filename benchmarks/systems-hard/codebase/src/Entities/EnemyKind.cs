using System;

namespace Game.Core
{
    public enum EnemyKind
    {
        Slime,
        Bat,
        Goblin,
        Skeleton,
        Golem,
        Dragon,
    }

    /// <summary>Base numbers for one kind of enemy.</summary>
    public sealed class EnemyTemplate
    {
        public EnemyTemplate(int maxHp, int attack, int defense, int coins, int xp)
        {
            MaxHp = maxHp;
            Attack = attack;
            Defense = defense;
            Coins = coins;
            Xp = xp;
        }

        public int MaxHp { get; }
        public int Attack { get; }
        public int Defense { get; }
        public int Coins { get; }
        public int Xp { get; }
    }

    public static class EnemyStats
    {
        public static EnemyTemplate For(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Slime: return new EnemyTemplate(6, 2, 0, 1, 2);
                case EnemyKind.Bat: return new EnemyTemplate(4, 3, 0, 1, 2);
                case EnemyKind.Goblin: return new EnemyTemplate(10, 4, 1, 3, 5);
                case EnemyKind.Skeleton: return new EnemyTemplate(14, 5, 2, 4, 7);
                case EnemyKind.Golem: return new EnemyTemplate(24, 6, 4, 8, 12);
                case EnemyKind.Dragon: return new EnemyTemplate(60, 9, 3, 40, 50);
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        public static bool IsBoss(EnemyKind kind)
        {
            return kind == EnemyKind.Dragon;
        }

        /// <summary>Parses a kind name, ignoring case ("slime", "Dragon").</summary>
        public static EnemyKind Parse(string name)
        {
            if (name != null && Enum.TryParse(name.Trim(), true, out EnemyKind kind) && Enum.IsDefined(typeof(EnemyKind), kind))
            {
                return kind;
            }
            throw new FormatException($"Unknown enemy '{name}'");
        }
    }
}
