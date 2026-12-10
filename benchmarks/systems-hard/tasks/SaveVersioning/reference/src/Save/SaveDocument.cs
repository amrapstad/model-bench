using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Game.Core
{
    /// <summary>
    /// A save file as ordered key=value pairs plus its version. Version 1 files have no version
    /// line; version 2 and 3 files start with "version=N"; version 3 files end with "checksum=N".
    /// </summary>
    public sealed class SaveDocument
    {
        private readonly List<string> _keys = new List<string>();
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        public SaveDocument(int version)
        {
            if (version < 1 || version > 3) throw new ArgumentOutOfRangeException(nameof(version));
            Version = version;
        }

        public int Version { get; }
        public IReadOnlyList<string> Keys => _keys;

        public string Get(string key)
        {
            return key != null && _values.TryGetValue(key, out string v) ? v : null;
        }

        public void Set(string key, string value)
        {
            if (string.IsNullOrEmpty(key) || key.Contains('=') || key.Contains('\n') || key.Contains('\r') ||
                key == "version" || key == "checksum")
                throw new ArgumentException($"Bad key '{key}'", nameof(key));
            if (value == null || value.Contains('\n') || value.Contains('\r'))
                throw new ArgumentException("Bad value", nameof(value));
            if (!_values.ContainsKey(key)) _keys.Add(key);
            _values[key] = value;
        }

        public bool Remove(string key)
        {
            if (key == null || !_values.Remove(key)) return false;
            _keys.Remove(key);
            return true;
        }

        public string ToText()
        {
            var sb = new StringBuilder();
            if (Version > 1) sb.Append("version=").Append(Version).Append('\n');
            foreach (string k in _keys) sb.Append(k).Append('=').Append(_values[k]).Append('\n');
            if (Version == 3)
            {
                long sum = Checksum(sb.ToString());
                sb.Append("checksum=").Append(sum).Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>h = (h * 31 + c) mod 1000000007 over every character, starting at 0.</summary>
        public static long Checksum(string text)
        {
            long h = 0;
            foreach (char c in text) h = (h * 31 + c) % 1000000007L;
            return h;
        }

        public static SaveDocument Parse(string text)
        {
            if (text == null || text.Trim().Length == 0) throw new SaveFormatException("The save file is empty");
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            var filled = Enumerable.Range(0, lines.Length).Where(i => lines[i].Trim().Length > 0).ToList();
            var pairs = new List<(int line, string key, string value)>();
            foreach (int i in filled)
            {
                int eq = lines[i].IndexOf('=');
                if (eq < 0) throw new SaveFormatException("Expected key=value", i + 1);
                string key = lines[i].Substring(0, eq).Trim();
                if (key.Length == 0) throw new SaveFormatException("Missing key", i + 1);
                pairs.Add((i + 1, key, lines[i].Substring(eq + 1).Trim()));
            }
            int version = 1;
            int start = 0;
            if (pairs[0].key == "version")
            {
                if (pairs[0].value != "2" && pairs[0].value != "3")
                    throw new SaveFormatException($"Unsupported save version '{pairs[0].value}'", pairs[0].line);
                version = int.Parse(pairs[0].value);
                start = 1;
            }
            var doc = new SaveDocument(version);
            int end = pairs.Count;
            if (version == 3)
            {
                var last = pairs[pairs.Count - 1];
                if (last.key != "checksum") throw new SaveFormatException("Missing checksum");
                int lastIndex = last.line - 1;
                string before = string.Join("\n", lines.Take(lastIndex)) + "\n";
                if (last.value != Checksum(before).ToString()) throw new SaveFormatException("Wrong checksum", last.line);
                end = pairs.Count - 1;
            }
            for (int p = start; p < end; p++)
            {
                var (line, key, value) = pairs[p];
                if (key == "version") throw new SaveFormatException("'version' must be the first line", line);
                if (key == "checksum") throw new SaveFormatException(version == 3 ? "'checksum' must be the last line" : "Unexpected checksum", line);
                if (doc._values.ContainsKey(key)) throw new SaveFormatException($"Duplicate key '{key}'", line);
                doc._keys.Add(key);
                doc._values[key] = value;
            }
            return doc;
        }
    }
}
