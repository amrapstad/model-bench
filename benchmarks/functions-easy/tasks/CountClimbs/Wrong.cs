using System.Collections.Generic;

namespace Game.Core
{
    public static class Climbs
    {
        // Typical mistake: counts every rising window of 3 instead of whole streaks.
        public static int Count(IList<int> heights)
        {
            if (heights == null) return 0;
            int count = 0;
            for (int i = 2; i < heights.Count; i++)
                if (heights[i] > heights[i - 1] && heights[i - 1] > heights[i - 2]) count++;
            return count;
        }
    }
}
