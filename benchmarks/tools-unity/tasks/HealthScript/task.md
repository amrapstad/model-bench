Add a health component with EditMode tests to this Unity project.

1. `Assets/Scripts/Health.cs`: `public class Health : MonoBehaviour` (no namespace) with
   - `public int maxHealth = 100;`
   - `public int Current { get; private set; }`
   - `public bool IsDead` (true when `Current` is 0)
   - `public event System.Action Died;`
   - `public void ResetHealth()`: sets `Current` to `maxHealth`. `Awake()` calls it. (EditMode tests don't
     run `Awake`, so tests call `ResetHealth()` themselves.)
   - `public void TakeDamage(int amount)`: a negative amount throws `System.ArgumentOutOfRangeException`.
     `Current` never goes below 0. `Died` is raised once, when `Current` reaches 0. Damage to a dead
     object does nothing.
   - `public void Heal(int amount)`: a negative amount throws `System.ArgumentOutOfRangeException`.
     `Current` never goes above `maxHealth`. Healing a dead object does nothing.
2. An assembly definition `Assets/Scripts/Game.asmdef` named `Game` for the scripts.
3. EditMode tests in `Assets/Tests/EditMode/` (NUnit, Unity Test Framework): an assembly definition
   `Game.Tests.asmdef` set up for editor tests that references `Game`, and at least 3 tests of `Health`
   in `HealthTests.cs`.

The tests are run with Unity's test runner in EditMode, together with hidden tests.
