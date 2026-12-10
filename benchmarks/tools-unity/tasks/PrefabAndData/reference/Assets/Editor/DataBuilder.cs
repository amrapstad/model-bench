using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class DataBuilder
{
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Data");
        Directory.CreateDirectory("Assets/Prefabs");
        AssetDatabase.DeleteAsset("Assets/Data/Enemies.asset");
        var table = ScriptableObject.CreateInstance<EnemyTable>();
        table.entries = new List<EnemyEntry>
        {
            new EnemyEntry { id = "slime", hp = 6, damage = 2 },
            new EnemyEntry { id = "bat", hp = 4, damage = 3 },
            new EnemyEntry { id = "goblin", hp = 10, damage = 4 },
        };
        AssetDatabase.CreateAsset(table, "Assets/Data/Enemies.asset");

        var go = new GameObject("Goblin");
        go.AddComponent<SpriteRenderer>().color = new Color(0.4f, 0.8f, 0.3f, 1f);
        go.AddComponent<CircleCollider2D>().radius = 0.45f;
        go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        var enemy = go.AddComponent<Enemy>();
        enemy.table = table;
        enemy.enemyId = "goblin";
        PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Goblin.prefab");
        Object.DestroyImmediate(go);
        AssetDatabase.SaveAssets();
    }
}
