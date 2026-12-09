using System;

namespace Game.Core
{
    public static class Combat
    {
        // Typical mistakes: the minimum of 1 is applied before the multipliers, and "none" matches "none".
        public static int Damage(int attack, int defense, bool critical, string element, string weakness)
        {
            if (defense < 0) defense = 0;
            double damage = Math.Max(attack - defense / 2, 1);
            if (critical) damage = Math.Round(damage * 1.5, MidpointRounding.AwayFromZero);
            if (string.Equals(element, weakness, StringComparison.OrdinalIgnoreCase)) damage *= 2;
            return (int)Math.Min(damage, 999);
        }
    }
}
