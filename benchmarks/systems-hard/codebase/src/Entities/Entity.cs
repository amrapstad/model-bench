using System;

namespace Game.Core
{
    /// <summary>Anything with health that can fight: the player and enemies.</summary>
    public abstract class Entity
    {
        protected Entity(string name, int maxHp, int attack, int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("An entity needs a name", nameof(name));
            }
            if (maxHp < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHp));
            }
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            Attack = attack;
            Defense = defense;
        }

        public string Name { get; }
        public int MaxHp { get; protected set; }
        public int Hp { get; protected set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        public bool IsAlive => Hp > 0;

        /// <summary>Removes health and returns how much was actually lost.</summary>
        public int TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            int lost = Math.Min(Hp, amount);
            Hp -= lost;
            return lost;
        }

        /// <summary>Restores health up to MaxHp and returns how much was restored. The dead stay dead.</summary>
        public int Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            if (!IsAlive)
            {
                return 0;
            }
            int gained = Math.Min(MaxHp - Hp, amount);
            Hp += gained;
            return gained;
        }

        public override string ToString()
        {
            return $"{Name} ({Hp}/{MaxHp} HP)";
        }
    }
}
