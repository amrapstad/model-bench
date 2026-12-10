// Copied into the project only while grading. Runs the agent's editor method, then the task's hidden
// checker (Bench.TaskCheck.Check), and writes the results to /out/checks.json.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Bench
{
    public sealed class BenchChecks
    {
        private readonly List<string> _items = new List<string>();

        public bool Add(string name, bool passed, string detail = "")
        {
            _items.Add("{\"name\":\"" + Esc(name) + "\",\"passed\":" + (passed ? "true" : "false")
                       + ",\"detail\":\"" + Esc(passed ? "" : detail) + "\"}");
            return passed;
        }

        public string ToJson() => "[" + string.Join(",", _items) + "]";

        private static string Esc(string s) =>
            (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "").Replace("\t", " ");
    }

    public static class BenchRunner
    {
        public static void Run()
        {
            var checks = new BenchChecks();
            string method = Arg("-benchMethod");
            if (!string.IsNullOrEmpty(method))
            {
                string error = Invoke(method);
                checks.Add($"{method}() runs without errors", error == null, error);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            try
            {
                Type check = FindType("Bench.TaskCheck");
                check.GetMethod("Check").Invoke(null, new object[] { checks });
            }
            catch (Exception e)
            {
                checks.Add("checker ran", false, (e.InnerException ?? e).ToString());
            }
            File.WriteAllText("/out/checks.json", checks.ToJson());
            EditorApplication.Exit(0);
        }

        private static string Arg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        public static Type FindType(string fullName) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName)).FirstOrDefault(t => t != null);

        private static string Invoke(string full)
        {
            int dot = full.LastIndexOf('.');
            string typeName = full.Substring(0, dot), name = full.Substring(dot + 1);
            Type t = FindType(typeName);
            if (t == null)
            {
                return $"class {typeName} not found (is it in an Editor folder and does it compile?)";
            }
            MethodInfo m = t.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null, Type.EmptyTypes, null);
            if (m == null)
            {
                return $"no static method {name}() without parameters in {typeName}";
            }
            try
            {
                m.Invoke(null, null);
                return null;
            }
            catch (TargetInvocationException e)
            {
                return (e.InnerException ?? e).ToString();
            }
        }

        // ------------------------------------------------------------ helpers for checkers

        public static GameObject Find(UnityEngine.SceneManagement.Scene scene, string path)
        {
            string[] parts = path.Split('/');
            GameObject current = scene.GetRootGameObjects().FirstOrDefault(g => g.name == parts[0]);
            for (int i = 1; current != null && i < parts.Length; i++)
            {
                Transform child = current.transform.Find(parts[i]);
                current = child != null ? child.gameObject : null;
            }
            return current;
        }

        public static bool Near(float a, float b) => Mathf.Abs(a - b) < 0.001f;
        public static bool Near(Vector2 a, Vector2 b) => Near(a.x, b.x) && Near(a.y, b.y);
        public static bool Near(Vector3 a, Vector3 b) => Near(a.x, b.x) && Near(a.y, b.y) && Near(a.z, b.z);
    }
}
