using System.Collections.Generic;

namespace Game.Core
{
    public static class Climbs
    {
        public static int Count(IList<int> heights)
        {
            if (heights == null || heights.Count == 0) return 0;
            int streaks = 0, length = 1;
            for (int i = 1; i <= heights.Count; i++)
            {
                if (i < heights.Count && heights[i] > heights[i - 1]) { length++; continue; }
                if (length >= 3) streaks++;
                length = 1;
            }
            return streaks;
        }
    }
}
