using System;
using System.Collections.Generic;

namespace Game
{
    public enum BuffKind
    {
        Speed,
        Strength,
        Shield,
        Regen,
    }

    /// <summary>A timed effect on a character. Power is a percentage (25 = +25%).</summary>
    public sealed class Buff
    {
        public Buff(BuffKind kind, int durationMs, int power)
        {
            if (durationMs <= 0) throw new ArgumentOutOfRangeException(nameof(durationMs));
            if (power < 0) throw new ArgumentOutOfRangeException(nameof(power));
            Kind = kind;
            DurationMs = durationMs;
            RemainingMs = durationMs;
            Power = power;
        }

        public BuffKind Kind { get; }
        public int DurationMs { get; }
        public int RemainingMs { get; internal set; }
        public int Power { get; }
        public bool Expired => RemainingMs <= 0;

        /// <summary>How much of the buff is left: 1 when just applied, falling to 0 when it runs out.
        /// Used to draw the shrinking ring around the buff icon.</summary>
        public float FractionLeft => Math.Max(0, RemainingMs / DurationMs);
    }

    /// <summary>The active buffs of one character.</summary>
    public sealed class BuffSystem
    {
        private readonly List<Buff> _buffs = new List<Buff>();

        public event Action<Buff> BuffExpired;

        public IReadOnlyList<Buff> Active => _buffs;

        /// <summary>Adds a buff. If one of the same kind is already active, it is replaced by a buff
        /// with the full new duration and the stronger of the two powers.</summary>
        public void Apply(Buff buff)
        {
            if (buff == null) throw new ArgumentNullException(nameof(buff));
            for (int i = 0; i < _buffs.Count; i++)
            {
                if (_buffs[i].Kind == buff.Kind)
                {
                    int power = Math.Max(_buffs[i].Power, buff.Power);
                    _buffs[i] = new Buff(buff.Kind, buff.DurationMs, power);
                    return;
                }
            }
            _buffs.Add(buff);
        }

        /// <summary>Advances time. Buffs that run out are removed and reported through BuffExpired.</summary>
        public void Tick(int elapsedMs)
        {
            if (elapsedMs < 0) throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            foreach (Buff b in _buffs)
            {
                b.RemainingMs -= elapsedMs;
                if (b.Expired)
                {
                    _buffs.Remove(b);
                    BuffExpired?.Invoke(b);
                }
            }
        }

        public bool Has(BuffKind kind)
        {
            foreach (Buff b in _buffs)
            {
                if (b.Kind == kind)
                {
                    return true;
                }
            }
            return false;
        }

        public int PowerOf(BuffKind kind)
        {
            foreach (Buff b in _buffs)
            {
                if (b.Kind == kind)
                {
                    return b.Power;
                }
            }
            return 0;
        }

        /// <summary>Movement speed factor: 1.0 with no Speed buff, 1.25 with a 25% one.</summary>
        public float SpeedMultiplier()
        {
            return 1f + PowerOf(BuffKind.Speed) / 100f;
        }

        /// <summary>Damage after the Shield buff: a 30% shield takes 30% off, rounded down, at least 1 left.</summary>
        public int ReduceDamage(int damage)
        {
            if (damage <= 0)
            {
                return 0;
            }
            int shield = Math.Min(PowerOf(BuffKind.Shield), 100);
            int reduced = damage * (100 - shield) / 100;
            return Math.Max(1, reduced);
        }

        public void Clear()
        {
            _buffs.Clear();
        }
    }
}
