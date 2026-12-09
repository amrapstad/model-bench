using System;

namespace Game.Core
{
    public enum RunEnd { Died, Won, Quit }

    public static class Rewards
    {
        public static int Coins(int floorsReached, bool tookDamage, RunEnd end, DayOfWeek day, int earnedToday)
        {
            throw new NotImplementedException();
        }
    }
}
