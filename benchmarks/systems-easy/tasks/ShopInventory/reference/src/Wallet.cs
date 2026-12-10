using System;

namespace Game.Core
{
    public sealed class Wallet
    {
        public Wallet(int coins = 0)
        {
            if (coins < 0) throw new ArgumentOutOfRangeException(nameof(coins));
            Coins = coins;
        }

        public int Coins { get; private set; }

        public event Action<int> Changed;

        public void Add(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Set(Coins + amount);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (amount > Coins) return false;
            Set(Coins - amount);
            return true;
        }

        internal void Set(int coins)
        {
            if (coins == Coins) return;
            Coins = coins;
            Changed?.Invoke(coins);
        }
    }
}
