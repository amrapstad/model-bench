using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Game.Core
{
    /// <summary>
    /// Turns a Profile into save-file text and back. The format is one "key=value" per line:
    /// <code>
    /// coins=120
    /// best=3400
    /// runs=7
    /// items=gem:2,potion:1
    /// scores=3400,2100,900
    /// </code>
    /// "items" lists stashed item names with counts; "scores" is the score board, best first.
    /// Either may be empty ("items=").
    /// </summary>
    public static class SaveSerializer
    {
        public static string Write(Profile profile)
        {
            var sb = new StringBuilder();
            sb.Append("coins=").Append(profile.Coins).Append('\n');
            sb.Append("best=").Append(profile.BestScore).Append('\n');
            sb.Append("runs=").Append(profile.RunsPlayed).Append('\n');
            sb.Append("items=")
              .Append(string.Join(",", profile.StashedItems().Select(kv => $"{Items.Name(kv.Key)}:{kv.Value}")))
              .Append('\n');
            sb.Append("scores=").Append(string.Join(",", profile.Scores.Scores)).Append('\n');
            return sb.ToString();
        }

        /// <summary>Reads save text. Lines it doesn't understand are skipped.</summary>
        public static Profile Read(string text)
        {
            var profile = new Profile();
            if (string.IsNullOrEmpty(text))
            {
                return profile;
            }
            foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                int eq = raw.IndexOf('=');
                if (eq < 0)
                {
                    continue;
                }
                string key = raw.Substring(0, eq).Trim();
                string value = raw.Substring(eq + 1).Trim();
                switch (key)
                {
                    case "coins": profile.Coins = ToInt(value); break;
                    case "best": profile.BestScore = ToInt(value); break;
                    case "runs": profile.RunsPlayed = ToInt(value); break;
                    case "items": ReadItems(profile, value); break;
                    case "scores": profile.Scores = new ScoreBoard(ReadScores(value)); break;
                }
            }
            return profile;
        }

        private static int ToInt(string value)
        {
            return int.TryParse(value, out int n) ? n : 0;
        }

        private static void ReadItems(Profile profile, string value)
        {
            foreach (string part in value.Split(',').Where(p => p.Trim().Length > 0))
            {
                string[] pair = part.Split(':');
                if (pair.Length == 2 && Items.TryParse(pair[0], out ItemType type) && int.TryParse(pair[1], out int count) && count >= 0)
                {
                    profile.SetStash(type, count);
                }
            }
        }

        private static IEnumerable<int> ReadScores(string value)
        {
            foreach (string part in value.Split(',').Where(p => p.Trim().Length > 0))
            {
                if (int.TryParse(part, out int score) && score >= 0)
                {
                    yield return score;
                }
            }
        }
    }
}
