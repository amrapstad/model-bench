Implement `Climbs.Count(IList<int> heights)`, which counts the climbing streaks in a run's height log.

- A climbing streak is a run of **consecutive** values where each value is strictly higher than the one before it.
- Only streaks of **3 or more values** count, and each streak counts once, however long it is (count maximal streaks, not every window of 3).
- Equal values break a streak.
- A null or empty list gives 0.

Examples: `[1,2,3]` → 1, `[1,2,3,4,5]` → 1, `[1,2,3,1,2,3]` → 2, `[1,2,2,3,4]` → 1.
