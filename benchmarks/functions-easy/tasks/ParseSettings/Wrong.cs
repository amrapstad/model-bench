using System.Collections.Generic;
using System.Globalization;

namespace Game.Core
{
    public static class Settings
    {
        // Typical mistake: keys stay case-sensitive.
        public static Dictionary<string, int> Parse(string text)
        {
            var result = new Dictionary<string, int>();
            if (string.IsNullOrEmpty(text)) return result;
            foreach (var pair in text.Split(';'))
            {
                var parts = pair.Split('=');
                if (parts.Length != 2) continue;
                var key = parts[0].Trim();
                if (key.Length == 0) continue;
                if (!int.TryParse(parts[1].Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                    continue;
                result[key] = value;
            }
            return result;
        }
    }
}
