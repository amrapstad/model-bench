using System;

namespace Game
{
    public sealed class Weapon
    {
        public Weapon(string name, int damage, double critChance)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            if (damage < 0) throw new ArgumentOutOfRangeException(nameof(damage));
            if (critChance < 0 || critChance > 1) throw new ArgumentOutOfRangeException(nameof(critChance));
            Damage = damage;
            CritChance = critChance;
        }

        public string Name { get; }
        public int Damage { get; }
        public double CritChance { get; }
    }

    public sealed class Fighter
    {
        public Fighter(string name, int strength, int armor, Weapon weapon = null)
        {
            Name = name;
            Strength = strength;
            Armor = armor;
            Weapon = weapon;
            Rage = new RageMeter();
        }

        public string Name { get; }
        public int Strength { get; }
        public int Armor { get; }

        /// <summary>The equipped weapon, or null when the fighter is unarmed.</summary>
        public Weapon Weapon { get; set; }

        public RageMeter Rage { get; }
    }

    /// <summary>Fills by 0.1 for every hit taken. When it reaches full (after 10 hits) it is Ready:
    /// the fighter's next attack is a sure critical hit, and the meter empties.</summary>
    public sealed class RageMeter
    {
        public float Value { get; private set; }
        public bool Ready { get; private set; }

        public void OnHitTaken()
        {
            if (Ready)
            {
                return;
            }
            Value += 0.1f;
            if (Value == 1.0f)
            {
                Value = 1.0f;
                Ready = true;
            }
        }

        public bool Consume()
        {
            if (!Ready)
            {
                return false;
            }
            Ready = false;
            Value = 0f;
            return true;
        }
    }

    public readonly struct HitResult
    {
        public HitResult(int damage, bool critical)
        {
            Damage = damage;
            Critical = critical;
        }

        public int Damage { get; }
        public bool Critical { get; }
    }

    public sealed class DamageCalculator
    {
        public const int UnarmedDamage = 2;
        private readonly Func<double> _roll;

        /// <param name="roll">Returns a random number in [0, 1).</param>
        public DamageCalculator(Func<double> roll)
        {
            _roll = roll ?? throw new ArgumentNullException(nameof(roll));
        }

        /// <summary>Strength / 2 (rounded down) plus the weapon's damage, or plus UnarmedDamage without a weapon.</summary>
        public int BaseDamage(Fighter attacker)
        {
            if (attacker == null) throw new ArgumentNullException(nameof(attacker));
            int weaponDamage = attacker.Weapon.Damage;
            return attacker.Strength / 2 + weaponDamage;
        }

        /// <summary>One attack. Damage is base damage minus armor, at least 1. A critical hit doubles it:
        /// it happens when the roll is below the weapon's crit chance, or when the attacker's rage is ready.
        /// The defender's rage meter fills.</summary>
        public HitResult Hit(Fighter attacker, Fighter defender)
        {
            if (defender == null) throw new ArgumentNullException(nameof(defender));
            int damage = Math.Max(1, BaseDamage(attacker) - defender.Armor);
            double critChance = attacker.Weapon?.CritChance ?? 0.0;
            bool critical = attacker.Rage.Consume() || _roll() < critChance;
            if (critical)
            {
                damage *= 2;
            }
            defender.Rage.OnHitTaken();
            return new HitResult(damage, critical);
        }
    }
}
