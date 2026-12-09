using System;

namespace Game.Core
{
    public enum RunEnd { Died, Won, Quit }

    public static class Rewards
    {
        public static int Coins(int floorsReached, bool tookDamage, RunEnd end, DayOfWeek day, int earnedToday)
        {
            if (floorsReached < 0) floorsReached = 0;
            int coins = floorsReached * 10;
            if (end == RunEnd.Quit) coins /= 2;
            else if (!tookDamage && floorsReached >= 3) coins += 50;
            if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday) coins *= 2;
            int room = Math.Max(0, 500 - earnedToday);
            return Math.Min(coins, room);
        }
    }
}
