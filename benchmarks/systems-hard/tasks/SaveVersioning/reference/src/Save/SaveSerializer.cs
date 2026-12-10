using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>
    /// Turns a Profile into save-file text and back. Writes version 3; reads versions 1, 2 and 3
    /// (older ones are migrated with SaveMigrator).
    /// </summary>
    public static class SaveSerializer
    {
        public const int CurrentVersion = 3;

        public static string Write(Profile profile)
        {
            var doc = new SaveDocument(CurrentVersion);
            doc.Set("coins", profile.Coins.ToString());
            doc.Set("bestScore", profile.BestScore.ToString());
            doc.Set("runs", profile.RunsPlayed.ToString());
            doc.Set("kills", profile.TotalKills.ToString());
            doc.Set("floors", profile.TotalFloors.ToString());
            foreach (var kv in profile.StashedItems()) doc.Set("item." + Items.Name(kv.Key), kv.Value.ToString());
            for (int i = 0; i < profile.Scores.Scores.Count; i++) doc.Set($"score.{i + 1}", profile.Scores.Scores[i].ToString());
            foreach (var kv in profile.Extra) doc.Set(kv.Key, kv.Value);
            return doc.ToText();
        }

        public static Profile Read(string text)
        {
            SaveDocument doc = SaveMigrator.Upgrade(SaveDocument.Parse(text));
            var profile = new Profile();
            var scores = new List<int>();
            foreach (string key in doc.Keys)
            {
                string value = doc.Get(key);
                switch (key)
                {
                    case "coins": profile.Coins = Number(key, value); break;
                    case "bestScore": profile.BestScore = Number(key, value); break;
                    case "runs": profile.RunsPlayed = Number(key, value); break;
                    case "kills": profile.TotalKills = Number(key, value); break;
                    case "floors": profile.TotalFloors = Number(key, value); break;
                    default:
                        if (key.StartsWith("item."))
                        {
                            if (!Items.TryParse(key.Substring(5), out ItemType type) || key.Substring(5).Trim() != key.Substring(5))
                                throw new SaveFormatException($"Unknown item in '{key}'");
                            profile.SetStash(type, Number(key, value));
                        }
                        else if (key.StartsWith("score."))
                        {
                            if (!int.TryParse(key.Substring(6), out int rank) || rank < 1)
                                throw new SaveFormatException($"Bad score key '{key}'");
                            scores.Add(Number(key, value));
                        }
                        else
                        {
                            profile.Extra.Add(new KeyValuePair<string, string>(key, value));
                        }
                        break;
                }
            }
            profile.Scores = new ScoreBoard(scores);
            return profile;
        }

        private static int Number(string key, string value)
        {
            if (!int.TryParse(value, out int n) || n < 0 || value.Trim() != value || value.StartsWith("+"))
                throw new SaveFormatException($"'{key}' must be a whole number of 0 or more, not '{value}'");
            return n;
        }
    }
}
