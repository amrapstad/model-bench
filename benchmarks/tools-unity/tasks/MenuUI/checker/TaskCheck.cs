using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Bench
{
    public static class TaskCheck
    {
        private const string Path = "Assets/Scenes/MainMenu.unity";

        public static void Check(BenchChecks c)
        {
            bool exists = System.IO.File.Exists(Path);
            c.Add("Assets/Scenes/MainMenu.unity exists", exists, "no scene file there");
            if (!exists)
            {
                return;
            }
            var scene = EditorSceneManager.OpenScene(Path, OpenSceneMode.Single);
            GameObject es = BenchRunner.Find(scene, "EventSystem");
            c.Add("EventSystem with StandaloneInputModule", es != null && es.GetComponent<EventSystem>() != null
                  && es.GetComponent<StandaloneInputModule>() != null, "missing EventSystem root object or its components");
            GameObject canvasGo = BenchRunner.Find(scene, "Canvas");
            Canvas canvas = canvasGo != null ? canvasGo.GetComponent<Canvas>() : null;
            c.Add("Canvas in Screen Space - Overlay with a GraphicRaycaster", canvas != null
                  && canvas.renderMode == RenderMode.ScreenSpaceOverlay && canvasGo.GetComponent<GraphicRaycaster>() != null,
                  canvas == null ? "no Canvas root object" : $"render mode {canvas.renderMode}");
            CanvasScaler scaler = canvasGo != null ? canvasGo.GetComponent<CanvasScaler>() : null;
            c.Add("CanvasScaler: Scale With Screen Size, 1920 x 1080", scaler != null
                  && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize
                  && BenchRunner.Near(scaler.referenceResolution, new Vector2(1920, 1080)),
                  scaler == null ? "no CanvasScaler" : $"{scaler.uiScaleMode}, {scaler.referenceResolution}");
            GameObject menu = BenchRunner.Find(scene, "Canvas/Menu");
            RectTransform rt = menu != null ? menu.GetComponent<RectTransform>() : null;
            c.Add("Menu anchored to the center, 400 x 500", rt != null && BenchRunner.Near(rt.anchorMin, new Vector2(0.5f, 0.5f))
                  && BenchRunner.Near(rt.anchorMax, new Vector2(0.5f, 0.5f)) && BenchRunner.Near(rt.sizeDelta, new Vector2(400, 500)),
                  rt == null ? "no Canvas/Menu" : $"anchors {rt.anchorMin}-{rt.anchorMax}, size {rt.sizeDelta}");
            VerticalLayoutGroup layout = menu != null ? menu.GetComponent<VerticalLayoutGroup>() : null;
            c.Add("VerticalLayoutGroup: spacing 24, Middle Center", layout != null && BenchRunner.Near(layout.spacing, 24f)
                  && layout.childAlignment == TextAnchor.MiddleCenter,
                  layout == null ? "no VerticalLayoutGroup on Menu" : $"spacing {layout.spacing}, alignment {layout.childAlignment}");
            string[] names = { "PlayButton", "OptionsButton", "QuitButton" };
            string[] texts = { "Play", "Options", "Quit" };
            string[] children = menu != null ? Enumerable.Range(0, menu.transform.childCount).Select(i => menu.transform.GetChild(i).name).ToArray() : new string[0];
            c.Add("three buttons in order", children.SequenceEqual(names), "Menu's children: " + string.Join(", ", children));
            bool buttonsOk = true, textOk = true, heightOk = true;
            string detail = "";
            for (int i = 0; i < names.Length; i++)
            {
                Transform b = menu != null ? menu.transform.Find(names[i]) : null;
                if (b == null || b.GetComponent<Button>() == null || b.GetComponent<Image>() == null)
                {
                    buttonsOk = false;
                    detail += $"{names[i]} lacks Button or Image; ";
                }
                LayoutElement le = b != null ? b.GetComponent<LayoutElement>() : null;
                if (le == null || !BenchRunner.Near(le.preferredHeight, 80f))
                {
                    heightOk = false;
                }
                Transform t = b != null ? b.Find("Text") : null;
                Text text = t != null ? t.GetComponent<Text>() : null;
                if (text == null || text.text != texts[i])
                {
                    textOk = false;
                    detail += $"{names[i]}/Text shows {(text == null ? "nothing" : text.text)}; ";
                }
            }
            c.Add("each button has an Image and a Button", buttonsOk, detail);
            c.Add("each button has a LayoutElement with preferred height 80", heightOk, "a LayoutElement is missing or has another height");
            c.Add("button texts are Play, Options, Quit", textOk, detail);
        }
    }
}
