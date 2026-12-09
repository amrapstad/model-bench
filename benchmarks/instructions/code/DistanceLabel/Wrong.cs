using System;
using System.Globalization;

namespace Game.Core
{
    public static class Hud
    {
        // Typical mistake: rounds half away from zero instead of banker's rounding.
        public static string DistanceLabel(int centimeters)
        {
            if (centimeters < 0) centimeters = 0;
            decimal meters = centimeters / 100m;
            if (meters >= 1000m)
                return Math.Round(meters / 1000m, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture) + " km";
            return Math.Round(meters, 1, MidpointRounding.AwayFromZero).ToString("0.0", CultureInfo.InvariantCulture) + " m";
        }
    }
}
