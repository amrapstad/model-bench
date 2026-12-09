using System;

namespace Game.Core
{
    public static class Scoring
    {
        // Typical mistake: rounds to the nearest whole number instead of down.
        public static int HeightScore(int meters, int combo)
        {
            if (meters <= 0) return 0;
            if (combo < 0) combo = 0;
            double multiplier = combo >= 20 ? 3 : combo >= 10 ? 2 : combo >= 5 ? 1.5 : 1;
            double points = Math.Round((long)meters * 7 * multiplier, MidpointRounding.AwayFromZero);
            return (int)Math.Min(points, 99999);
        }
    }
}
