Make enemy data and an enemy prefab in this Unity project.

1. Runtime scripts in `Assets/Scripts/` (no namespace):
   - `EnemyTable.cs`: `public class EnemyTable : ScriptableObject` with a field `public List<EnemyEntry> entries`.
     `EnemyEntry` is a `[Serializable] public class` with fields `public string id`, `public int hp`,
     `public int damage`.
   - `Enemy.cs`: `public class Enemy : MonoBehaviour` with fields `public EnemyTable table` and
     `public string enemyId`.
2. An editor script `Assets/Editor/DataBuilder.cs` with a class `DataBuilder` and a
   `public static void Build()` method that creates (or replaces):
   - `Assets/Data/Enemies.asset`: an `EnemyTable` with exactly these entries, in this order:
     `slime` (hp 6, damage 2), `bat` (hp 4, damage 3), `goblin` (hp 10, damage 4).
   - `Assets/Prefabs/Goblin.prefab`: a root object named `Goblin` with a `SpriteRenderer` whose color is
     (0.4, 0.8, 0.3, 1), a `CircleCollider2D` with radius 0.45, a `Rigidbody2D` with body type Kinematic,
     and an `Enemy` component whose `table` is the `Enemies.asset` above and whose `enemyId` is `goblin`.
