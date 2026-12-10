namespace Game.Core
{
    public sealed class Enemy : Entity
    {
        public Enemy(EnemyKind kind)
            : this(kind, EnemyStats.For(kind))
        {
        }

        private Enemy(EnemyKind kind, EnemyTemplate t)
            : base(kind.ToString(), t.MaxHp, t.Attack, t.Defense)
        {
            Kind = kind;
            CoinReward = t.Coins;
            XpReward = t.Xp;
        }

        public EnemyKind Kind { get; }
        public int CoinReward { get; }
        public int XpReward { get; }
        public bool IsBoss => EnemyStats.IsBoss(Kind);
    }
}
