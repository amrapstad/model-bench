using System;
using System.Linq;

namespace Game.Core
{
    /// <summary>Moves save documents up one version at a time without losing data.</summary>
    public static class SaveMigrator
    {
        public static SaveDocument ToV2(SaveDocument v1)
        {
            if (v1 == null) throw new ArgumentNullException(nameof(v1));
            if (v1.Version != 1) throw new ArgumentException("Expected a version 1 document", nameof(v1));
            var v2 = new SaveDocument(2);
            foreach (string key in v1.Keys)
            {
                string value = v1.Get(key);
                if (key == "best")
                {
                    v2.Set("bestScore", value);
                }
                else if (key == "items")
                {
                    foreach (string part in value.Split(',').Select(p => p.Trim()).Where(p => p.Length > 0))
                    {
                        string[] pair = part.Split(':');
                        if (pair.Length != 2 || pair[0].Trim().Length == 0)
                            throw new SaveFormatException($"Bad item entry '{part}'");
                        v2.Set("item." + pair[0].Trim(), pair[1].Trim());
                    }
                }
                else
                {
                    v2.Set(key, value);
                }
            }
            return v2;
        }

        public static SaveDocument ToV3(SaveDocument v2)
        {
            if (v2 == null) throw new ArgumentNullException(nameof(v2));
            if (v2.Version != 2) throw new ArgumentException("Expected a version 2 document", nameof(v2));
            var v3 = new SaveDocument(3);
            bool statsAdded = false;
            foreach (string key in v2.Keys)
            {
                string value = v2.Get(key);
                if (key == "scores")
                {
                    var scores = value.Split(',').Select(p => p.Trim()).Where(p => p.Length > 0).ToList();
                    for (int i = 0; i < scores.Count; i++) v3.Set($"score.{i + 1}", scores[i]);
                    continue;
                }
                v3.Set(key, value);
                if (key == "runs")
                {
                    v3.Set("kills", "0");
                    v3.Set("floors", "0");
                    statsAdded = true;
                }
            }
            if (!statsAdded)
            {
                v3.Set("kills", "0");
                v3.Set("floors", "0");
            }
            return v3;
        }

        public static SaveDocument Upgrade(SaveDocument doc)
        {
            if (doc == null) throw new ArgumentNullException(nameof(doc));
            if (doc.Version == 1) doc = ToV2(doc);
            if (doc.Version == 2) doc = ToV3(doc);
            return doc;
        }
    }
}
