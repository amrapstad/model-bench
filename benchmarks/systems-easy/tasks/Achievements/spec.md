# Achievements

Build an achievement system for a tower-climbing game. Achievements have conditions (height
reached, runs in a row, items collected, or several of those together); a tracker follows the
player's progress, unlocks achievements, raises an event for each unlock, and can be saved and
restored. Nothing ever unlocks twice.

## Public API (the hidden tests use exactly this)

```csharp
namespace Game.Core
{
    public sealed class RunResult
    {
        public RunResult(int maxHeight, bool reachedTop);
        public int MaxHeight { get; }
        public bool ReachedTop { get; }
    }

    public interface ICondition { }

    public sealed class HeightCondition : ICondition { public HeightCondition(int meters); }
    public sealed class StreakCondition : ICondition { public StreakCondition(int runs); }
    public sealed class ItemsCondition : ICondition { public ItemsCondition(string itemId, int count); }
    public sealed class AllOfCondition : ICondition { public AllOfCondition(params ICondition[] parts); }

    public sealed class Achievement
    {
        public Achievement(string id, string title, ICondition condition);
        public string Id { get; }
        public string Title { get; }
        public ICondition Condition { get; }
    }

    public sealed class AchievementTracker
    {
        public AchievementTracker(IEnumerable<Achievement> achievements);
        public event Action<Achievement> Unlocked;
        public IReadOnlyList<string> UnlockedIds { get; }
        public bool IsUnlocked(string id);
        public double Progress(string id);
        public void ItemCollected(string itemId);
        public void RunFinished(RunResult run);
        public string Export();
        public static AchievementTracker Import(string data, IEnumerable<Achievement> achievements);
    }
}
```

`ICondition` may get any members you need; the hidden tests only use the constructors above.

## Requirements

### Building blocks
1. `RunResult`: `maxHeight` below 0 throws `ArgumentOutOfRangeException`.
2. `HeightCondition(meters)` and `StreakCondition(runs)` need a number of 1 or more;
   `ItemsCondition` needs a non-empty `itemId` (`ArgumentException`) and `count` of 1 or more.
   Bad numbers throw `ArgumentOutOfRangeException`.
3. `AllOfCondition` needs at least one part (`ArgumentException`); no part may be null
   (`ArgumentNullException`).
4. `Achievement`: `id` must not be null or empty (`ArgumentException`), `condition` must not be
   null (`ArgumentNullException`).
5. The tracker throws `ArgumentException` when two achievements share an id.

### What each condition means
6. **Height**: met when the best `MaxHeight` of any single finished run is at least `meters`.
   Progress = best height / meters.
7. **Streak**: met when the player finished `runs` runs in a row with `ReachedTop` true. A run that
   didn't reach the top resets the streak to 0. Progress = current streak / runs.
8. **Items**: met when the total number of `itemId` collected over all runs (each
   `ItemCollected(itemId)` call adds 1) is at least `count`. Item ids are case-sensitive.
   Progress = collected / count.
9. **All of**: met when every part is met. Progress = the average of the parts' progress.
10. Progress is always between 0 and 1 (cut off at 1). Once an achievement is unlocked its
    progress is 1 forever, even if, for example, the streak later breaks.

### Unlocking
11. Conditions are checked after every `ItemCollected` and every `RunFinished` call, so an items
    achievement can unlock in the middle of a run.
12. An achievement unlocks the first time its condition is met: it is added to the end of
    `UnlockedIds` and `Unlocked` is raised with it. It never unlocks (or raises the event) again.
13. When one call unlocks several achievements, they unlock in the order they were given to the tracker.
14. `IsUnlocked` and `Progress` throw `KeyNotFoundException` for an unknown achievement id.
15. `RunFinished(null)` throws `ArgumentNullException`.

### Saving
16. `Export()` returns text holding the full state: best height, current streak, the count of every
    item collected (any item id, also ones no achievement uses yet) and the unlocked ids in order.
    You choose the format.
17. `Import(data, achievements)` builds a tracker with that state. It raises no events, not even for
    achievements whose conditions the restored state already meets; those unlock (with an event) at
    the next `ItemCollected` or `RunFinished` call.
18. `Import` with null or empty `data` gives a fresh tracker. Unlocked ids in the data that aren't
    among `achievements` are ignored. Data that can't be read throws `FormatException`.
19. Item ids may contain any characters except line breaks (for example `"gold coin"`, `"key:red"`,
    `"a=b,c"`), and must survive `Export`/`Import` unchanged.
