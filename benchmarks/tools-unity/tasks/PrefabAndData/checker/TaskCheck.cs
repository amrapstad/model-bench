using UnityEditor;
using UnityEngine;

namespace Bench
{
    public static class TaskCheck
    {
        public static void Check(BenchChecks c)
        {
            Object table = AssetDatabase.LoadMainAssetAtPath("Assets/Data/Enemies.asset");
            c.Add("Assets/Data/Enemies.asset is an EnemyTable", table != null && table.GetType().Name == "EnemyTable",
                  table == null ? "no asset there" : $"it is a {table.GetType().Name}");
            if (table != null && table.GetType().Name == "EnemyTable")
            {
                var so = new SerializedObject(table);
                SerializedProperty entries = so.FindProperty("entries");
                string got = "";
                if (entries != null && entries.isArray)
                {
                    for (int i = 0; i < entries.arraySize; i++)
                    {
                        SerializedProperty e = entries.GetArrayElementAtIndex(i);
                        got += $"{e.FindPropertyRelative("id")?.stringValue}:{e.FindPropertyRelative("hp")?.intValue}:{e.FindPropertyRelative("damage")?.intValue};";
                    }
                }
                c.Add("entries are slime, bat, goblin with the right values", got == "slime:6:2;bat:4:3;goblin:10:4;",
                      entries == null ? "no 'entries' field" : "entries are " + got);
            }
            else
            {
                c.Add("entries are slime, bat, goblin with the right values", false, "no EnemyTable asset");
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Goblin.prefab");
            c.Add("Assets/Prefabs/Goblin.prefab exists, root named Goblin", prefab != null && prefab.name == "Goblin",
                  prefab == null ? "no prefab there" : $"root is named {prefab.name}");
            if (prefab == null)
            {
                return;
            }
            var sprite = prefab.GetComponent<SpriteRenderer>();
            c.Add("SpriteRenderer color (0.4, 0.8, 0.3, 1)", sprite != null && Mathf.Abs(sprite.color.r - 0.4f) < 0.002f
                  && Mathf.Abs(sprite.color.g - 0.8f) < 0.002f && Mathf.Abs(sprite.color.b - 0.3f) < 0.002f && Mathf.Abs(sprite.color.a - 1f) < 0.002f,
                  sprite == null ? "no SpriteRenderer" : $"color {sprite.color}");
            var circle = prefab.GetComponent<CircleCollider2D>();
            c.Add("CircleCollider2D radius 0.45", circle != null && BenchRunner.Near(circle.radius, 0.45f),
                  circle == null ? "no CircleCollider2D" : $"radius {circle.radius}");
            var body = prefab.GetComponent<Rigidbody2D>();
            c.Add("Rigidbody2D is Kinematic", body != null && body.bodyType == RigidbodyType2D.Kinematic,
                  body == null ? "no Rigidbody2D" : $"body type {body.bodyType}");
            Component enemy = null;
            foreach (var mb in prefab.GetComponents<MonoBehaviour>())
            {
                if (mb != null && mb.GetType().Name == "Enemy")
                {
                    enemy = mb;
                }
            }
            c.Add("has an Enemy component", enemy != null, "no Enemy component");
            if (enemy != null)
            {
                var so = new SerializedObject(enemy);
                SerializedProperty t = so.FindProperty("table"), id = so.FindProperty("enemyId");
                c.Add("Enemy.table is Enemies.asset", t != null && table != null && t.objectReferenceValue == table,
                      t == null ? "no 'table' field" : $"table is {(t.objectReferenceValue ? AssetDatabase.GetAssetPath(t.objectReferenceValue) : "empty")}");
                c.Add("Enemy.enemyId is goblin", id != null && id.stringValue == "goblin", id == null ? "no 'enemyId' field" : $"enemyId is {id.stringValue}");
            }
        }
    }
}
