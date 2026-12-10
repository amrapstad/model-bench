using System;

namespace Game.Core
{
    /// <summary>The climber. Levels up from experience; carries coins and a bag.</summary>
    public sealed class Player : Entity
    {
        public const int StartHp = 30;
        public const int StartAttack = 5;
        public const int StartDefense = 2;

        public Player(string name = "Climber")
            : base(name, StartHp, StartAttack, StartDefense)
        {
            Level = 1;
            Bag = new Bag();
        }

        public int Level { get; private set; }
        public int Xp { get; private set; }
        public int Coins { get; private set; }
        public Bag Bag { get; }

        /// <summary>Experience needed to go from the current level to the next.</summary>
        public int XpToNextLevel => Level * 20;

        /// <summary>Adds experience and returns how many levels were gained.</summary>
        public int AddXp(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            Xp += amount;
            int gained = 0;
            while (Xp >= XpToNextLevel)
            {
                Xp -= XpToNextLevel;
                Level++;
                gained++;
                MaxHp += 5;
                Attack += 1;
                Hp = MaxHp;
            }
            return gained;
        }

        public void AddCoins(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            Coins += amount;
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            if (amount > Coins)
            {
                return false;
            }
            Coins -= amount;
            return true;
        }
    }
}
