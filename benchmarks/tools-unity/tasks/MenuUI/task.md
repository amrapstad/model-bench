Write a Unity editor script `Assets/Editor/MenuBuilder.cs` with a class `MenuBuilder` and a
`public static void Build()` method that creates a new scene and saves it as
`Assets/Scenes/MainMenu.unity`, with a main menu made with uGUI (`UnityEngine.UI`, not TextMeshPro):

- A root object `EventSystem` with an `EventSystem` and a `StandaloneInputModule`.
- A root object `Canvas` with a `Canvas` in Screen Space - Overlay mode, a `CanvasScaler` set to
  Scale With Screen Size with reference resolution 1920 × 1080, and a `GraphicRaycaster`.
- Inside the canvas, an object `Menu` whose RectTransform is anchored to the center (anchor min and max
  both (0.5, 0.5)) with size 400 × 500, and a `VerticalLayoutGroup` with spacing 24 and child
  alignment Middle Center.
- Inside `Menu`, three buttons in this order: `PlayButton`, `OptionsButton`, `QuitButton`. Each has an
  `Image`, a `Button` and a `LayoutElement` with preferred height 80, and a child object `Text` with a
  `UnityEngine.UI.Text` showing `Play`, `Options` and `Quit`.
