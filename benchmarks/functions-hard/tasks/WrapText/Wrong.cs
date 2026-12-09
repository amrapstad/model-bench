using System;
using System.Collections.Generic;

namespace Game.Core
{
    public static class TextWrap
    {
        // Typical mistake: the last piece of a split word is closed off instead of staying open.
        public static List<string> Wrap(string text, int width)
        {
            if (width < 1) throw new ArgumentOutOfRangeException(nameof(width));
            var lines = new List<string>();
            if (text == null) return lines;
            foreach (var para in text.Replace("\r\n", "\n").Split('\n'))
            {
                var words = para.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0) { lines.Add(""); continue; }
                string cur = "";
                foreach (var w in words)
                {
                    if (w.Length > width)
                    {
                        if (cur.Length > 0) { lines.Add(cur); cur = ""; }
                        for (int i = 0; i < w.Length; i += width) lines.Add(w.Substring(i, Math.Min(width, w.Length - i)));
                    }
                    else if (cur.Length == 0) cur = w;
                    else if (cur.Length + 1 + w.Length <= width) cur += " " + w;
                    else { lines.Add(cur); cur = w; }
                }
                if (cur.Length > 0) lines.Add(cur);
            }
            return lines;
        }
    }
}
