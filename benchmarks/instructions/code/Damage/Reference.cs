using System;

namespace Game.Core
{
    public static class Combat
    {
        public static int Damage(int attack, int defense, bool critical, string element, string weakness)
        {
            if (defense < 0) defense = 0;
            double damage = attack - defense / 2;
            if (critical) damage = Math.Round(damage * 1.5, MidpointRounding.AwayFromZero);
            bool match = element != null && weakness != null
                         && !string.Equals(element, "none", StringComparison.OrdinalIgnoreCase)
                         && string.Equals(element, weakness, StringComparison.OrdinalIgnoreCase);
            if (match) damage *= 2;
            damage = Math.Min(damage, 999);
            return (int)Math.Max(damage, 1);
        }
    }
}
