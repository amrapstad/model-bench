using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public static class NameRules
    {
        static bool AsciiLetter(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        public static List<string> Check(string name)
        {
            name ??= "";
            var errors = new List<string>();
            if (name.Length < 3) errors.Add("too_short");
            if (name.Length > 16) errors.Add("too_long");
            if (name.Any(c => !AsciiLetter(c) && !(c >= '0' && c <= '9') && c != '_')) errors.Add("bad_char");
            if (name.Length > 0 && !AsciiLetter(name[0])) errors.Add("bad_start");
            if (name.Contains("__")) errors.Add("double_underscore");
            if (errors.Count == 0 && new[] { "admin", "mod", "system" }.Contains(name.ToLowerInvariant()))
                errors.Add("reserved");
            return errors;
        }
    }
}
