Write a Unity editor script `Assets/Editor/SceneBuilder.cs` with a class `SceneBuilder` that has a
`public static void Build()` method. When run, `Build()` must create a new scene from scratch and
save it as `Assets/Scenes/Level1.unity`, containing exactly these four root objects:

| Object | Position | Components and settings |
|---|---|---|
| `Main Camera` | (0, 1, -10) | tag `MainCamera`; `Camera`: orthographic, orthographic size 6 |
| `Ground` | (0, -4, 0) | `BoxCollider2D` with size (24, 1) |
| `Player` | (-8, 0, 0) | tag `Player`; `Rigidbody2D` with gravity scale 3 and rotation frozen (`freezeRotation`); `BoxCollider2D` with size (0.8, 1.6) |
| `Goal` | (10, -3, 0) | `CircleCollider2D`, a trigger, radius 0.5 |

`Build()` must also add the scene to the Build Settings scene list (enabled). It must work when run
again (replace the scene, don't add a second Build Settings entry).
