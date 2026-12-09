using System;

namespace Game.Core
{
    public static class RunClock
    {
        public static string Format(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0) return "0:00.0";
            long tenths = (long)Math.Floor(seconds * 10 + 1e-9);
            long whole = tenths / 10;
            if (whole >= 3600)
                return $"{whole / 3600}:{whole / 60 % 60:00}:{whole % 60:00}";
            return $"{whole / 60}:{whole % 60:00}.{tenths % 10}";
        }
    }
}
