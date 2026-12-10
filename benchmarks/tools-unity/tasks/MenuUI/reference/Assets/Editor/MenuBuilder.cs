using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MenuBuilder
{
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var menu = new GameObject("Menu", typeof(RectTransform), typeof(VerticalLayoutGroup));
        menu.transform.SetParent(canvasGo.transform, false);
        var rt = menu.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400, 500);
        var layout = menu.GetComponent<VerticalLayoutGroup>();
        layout.spacing = 24;
        layout.childAlignment = TextAnchor.MiddleCenter;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        foreach (var (name, label) in new[] { ("PlayButton", "Play"), ("OptionsButton", "Options"), ("QuitButton", "Quit") })
        {
            var b = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            b.transform.SetParent(menu.transform, false);
            b.GetComponent<LayoutElement>().preferredHeight = 80;
            var t = new GameObject("Text", typeof(RectTransform), typeof(Text));
            t.transform.SetParent(b.transform, false);
            var text = t.GetComponent<Text>();
            text.text = label;
            text.font = font;
            text.alignment = TextAnchor.MiddleCenter;
        }
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }
}
