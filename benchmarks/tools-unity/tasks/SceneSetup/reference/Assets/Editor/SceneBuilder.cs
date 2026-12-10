using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneBuilder
{
    private const string Path = "Assets/Scenes/Level1.unity";

    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        var camera = cam.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        cam.transform.position = new Vector3(0, 1, -10);

        var ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0, -4, 0);
        ground.AddComponent<BoxCollider2D>().size = new Vector2(24, 1);

        var player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(-8, 0, 0);
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        player.AddComponent<BoxCollider2D>().size = new Vector2(0.8f, 1.6f);

        var goal = new GameObject("Goal");
        goal.transform.position = new Vector3(10, -3, 0);
        var circle = goal.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 0.5f;

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, Path);
        var list = EditorBuildSettings.scenes.Where(s => s.path != Path).ToList();
        list.Add(new EditorBuildSettingsScene(Path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
