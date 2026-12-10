using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Bench
{
    public static class TaskCheck
    {
        private const string Path = "Assets/Scenes/Level1.unity";

        public static void Check(BenchChecks c)
        {
            bool exists = System.IO.File.Exists(Path);
            c.Add("Assets/Scenes/Level1.unity exists", exists, "no scene file there");
            if (!exists)
            {
                return;
            }
            var scene = EditorSceneManager.OpenScene(Path, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects().Select(g => g.name).OrderBy(n => n).ToArray();
            c.Add("exactly the four root objects", roots.SequenceEqual(new[] { "Goal", "Ground", "Main Camera", "Player" }),
                  "roots are: " + string.Join(", ", roots));

            GameObject cam = BenchRunner.Find(scene, "Main Camera");
            Camera camera = cam != null ? cam.GetComponent<Camera>() : null;
            c.Add("camera: orthographic, size 6, tagged MainCamera, at (0,1,-10)",
                  camera != null && camera.orthographic && BenchRunner.Near(camera.orthographicSize, 6f)
                  && cam.CompareTag("MainCamera") && BenchRunner.Near(cam.transform.position, new Vector3(0, 1, -10)),
                  camera == null ? "no Camera on Main Camera" : $"orthographic {camera.orthographic}, size {camera.orthographicSize}, tag {cam.tag}, position {cam.transform.position}");

            GameObject ground = BenchRunner.Find(scene, "Ground");
            BoxCollider2D gbox = ground != null ? ground.GetComponent<BoxCollider2D>() : null;
            c.Add("ground: BoxCollider2D (24, 1) at (0,-4,0)",
                  gbox != null && BenchRunner.Near(gbox.size, new Vector2(24, 1)) && BenchRunner.Near(ground.transform.position, new Vector3(0, -4, 0)),
                  gbox == null ? "no BoxCollider2D on Ground" : $"size {gbox.size}, position {ground.transform.position}");

            GameObject player = BenchRunner.Find(scene, "Player");
            Rigidbody2D body = player != null ? player.GetComponent<Rigidbody2D>() : null;
            BoxCollider2D pbox = player != null ? player.GetComponent<BoxCollider2D>() : null;
            c.Add("player at (-8,0,0), tagged Player", player != null && player.CompareTag("Player")
                  && BenchRunner.Near(player.transform.position, new Vector3(-8, 0, 0)),
                  player == null ? "no Player" : $"tag {player.tag}, position {player.transform.position}");
            c.Add("player Rigidbody2D: gravity scale 3", body != null && BenchRunner.Near(body.gravityScale, 3f),
                  body == null ? "no Rigidbody2D" : $"gravity scale {body.gravityScale}");
            c.Add("player rotation frozen", body != null && body.freezeRotation, "freezeRotation is off");
            c.Add("player BoxCollider2D (0.8, 1.6)", pbox != null && BenchRunner.Near(pbox.size, new Vector2(0.8f, 1.6f)),
                  pbox == null ? "no BoxCollider2D" : $"size {pbox.size}");

            GameObject goal = BenchRunner.Find(scene, "Goal");
            CircleCollider2D circle = goal != null ? goal.GetComponent<CircleCollider2D>() : null;
            c.Add("goal: trigger CircleCollider2D radius 0.5 at (10,-3,0)",
                  circle != null && circle.isTrigger && BenchRunner.Near(circle.radius, 0.5f)
                  && BenchRunner.Near(goal.transform.position, new Vector3(10, -3, 0)),
                  circle == null ? "no CircleCollider2D on Goal" : $"trigger {circle.isTrigger}, radius {circle.radius}, position {goal.transform.position}");

            var entries = EditorBuildSettings.scenes.Where(s => s.path == Path).ToArray();
            c.Add("in Build Settings once, enabled", entries.Length == 1 && entries[0].enabled,
                  $"{entries.Length} Build Settings entries for the scene");
        }
    }
}
