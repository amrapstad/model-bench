using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public static class NameRules
    {
        // Typical mistakes: char.IsLetter accepts letters like É, and reserved is always checked.
        public static List<string> Check(string name)
        {
            name ??= "";
            var errors = new List<string>();
            if (name.Length < 3) errors.Add("too_short");
            if (name.Length > 16) errors.Add("too_long");
            if (name.Any(c => !char.IsLetterOrDigit(c) && c != '_')) errors.Add("bad_char");
            if (name.Length > 0 && !char.IsLetter(name[0])) errors.Add("bad_start");
            if (name.Contains("__")) errors.Add("double_underscore");
            if (new[] { "admin", "mod", "system" }.Contains(name.ToLowerInvariant().TrimEnd('!'))) errors.Add("reserved");
            return errors;
        }
    }
}
