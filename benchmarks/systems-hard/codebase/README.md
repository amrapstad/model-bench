# Tower (text edition)

A small text version of a tower-climbing game. The player climbs floor by floor, fights the
enemies on each floor, picks up coins and items, and tries to reach the top.

- `src/` is the game library (project `Game.Core`, namespace `Game.Core`).
- `tests/` holds the NUnit tests (project `Game.Tests`).

## Map of the code

| Folder | What's there |
|---|---|
| `src/Entities` | `Entity`, `Player` (levels, coins, bag), `Enemy`, `EnemyKind` + `EnemyStats` |
| `src/Items` | `ItemType`, `Items` (names, potion/bomb numbers), `Bag` |
| `src/World` | `Floor`, `Pickup`, `Tower`, `TowerBuilder` (hand-made towers from text) |
| `src/Combat` | `CombatResolver` (fights, bombs), `CombatLog` |
| `src/Run` | `Command` (text commands), `RunLoop` (the rules), `RunState`, `RunEvent`, `Renderer` |
| `src/Scoring` | `ScoreCalculator`, `ScoreBoard` |
| `src/Save` | `Profile`, `SaveSerializer` (the save-file text), `SaveManager`, `ISaveStorage` |
| `src` | `Rng` (deterministic random numbers), `GameSession` (runs + profile) |

## Rules in one paragraph

Each floor's enemies must be defeated before the player can pick up what lies there or climb.
Climbing from the top floor wins. Score = 100 per floor cleared + 10 per kill + 1 per coin
earned + 500 for a win, minus 2 per turn beyond 10 turns per floor. After a run, coins and gems
are banked in the profile and the profile is saved.
