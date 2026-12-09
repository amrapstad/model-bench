using System;
using System.Linq;

namespace Game.Core
{
    public static class Names
    {
        // Typical mistake: cuts to 16 characters but leaves a trailing space.
        public static string Normalize(string name)
        {
            if (name == null) return "Player";
            var kept = new string(name.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray());
            var words = kept.Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => char.ToUpperInvariant(w[0]) + w.Substring(1).ToLowerInvariant());
            var result = string.Join(" ", words);
            if (result.Length > 16) result = result.Substring(0, 16);
            return result.Length == 0 ? "Player" : result;
        }
    }
}
