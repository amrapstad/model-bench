using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Game.Core
{
    public sealed class AchievementTracker
    {
        private readonly List<Achievement> _all;
        private readonly Dictionary<string, Achievement> _byId = new Dictionary<string, Achievement>();
        private readonly List<string> _unlocked = new List<string>();
        private readonly ProgressState _state = new ProgressState();

        public AchievementTracker(IEnumerable<Achievement> achievements)
        {
            _all = (achievements ?? throw new ArgumentNullException(nameof(achievements))).ToList();
            foreach (Achievement a in _all)
            {
                if (_byId.ContainsKey(a.Id)) throw new ArgumentException($"Duplicate achievement '{a.Id}'");
                _byId[a.Id] = a;
            }
        }

        public event Action<Achievement> Unlocked;

        public IReadOnlyList<string> UnlockedIds => _unlocked;

        public bool IsUnlocked(string id)
        {
            Find(id);
            return _unlocked.Contains(id);
        }

        public double Progress(string id)
        {
            Achievement a = Find(id);
            return _unlocked.Contains(id) ? 1.0 : Math.Min(1.0, Math.Max(0.0, a.Condition.Progress(_state)));
        }

        public void ItemCollected(string itemId)
        {
            _state.Items[itemId] = _state.ItemCount(itemId) + 1;
            Check();
        }

        public void RunFinished(RunResult run)
        {
            if (run == null) throw new ArgumentNullException(nameof(run));
            _state.BestHeight = Math.Max(_state.BestHeight, run.MaxHeight);
            _state.Streak = run.ReachedTop ? _state.Streak + 1 : 0;
            Check();
        }

        /// <summary>Lines: "best N", "streak N", "item COUNT ID", "unlocked ID".</summary>
        public string Export()
        {
            var sb = new StringBuilder();
            sb.Append("best ").Append(_state.BestHeight).Append('\n');
            sb.Append("streak ").Append(_state.Streak).Append('\n');
            foreach (var kv in _state.Items) sb.Append("item ").Append(kv.Value).Append(' ').Append(kv.Key).Append('\n');
            foreach (string id in _unlocked) sb.Append("unlocked ").Append(id).Append('\n');
            return sb.ToString();
        }

        public static AchievementTracker Import(string data, IEnumerable<Achievement> achievements)
        {
            var tracker = new AchievementTracker(achievements);
            if (string.IsNullOrEmpty(data)) return tracker;
            foreach (string line in data.Split('\n'))
            {
                if (line.Length == 0) continue;
                int space = line.IndexOf(' ');
                if (space < 0) throw new FormatException($"Bad line '{line}'");
                string kind = line.Substring(0, space);
                string rest = line.Substring(space + 1);
                switch (kind)
                {
                    case "best": tracker._state.BestHeight = Number(rest); break;
                    case "streak": tracker._state.Streak = Number(rest); break;
                    case "item":
                        int sep = rest.IndexOf(' ');
                        if (sep < 0) throw new FormatException($"Bad line '{line}'");
                        tracker._state.Items[rest.Substring(sep + 1)] = Number(rest.Substring(0, sep));
                        break;
                    case "unlocked":
                        if (tracker._byId.ContainsKey(rest) && !tracker._unlocked.Contains(rest)) tracker._unlocked.Add(rest);
                        break;
                    default: throw new FormatException($"Bad line '{line}'");
                }
            }
            return tracker;
        }

        private static int Number(string text)
        {
            if (!int.TryParse(text, out int n) || n < 0) throw new FormatException($"Bad number '{text}'");
            return n;
        }

        private Achievement Find(string id)
        {
            if (id != null && _byId.TryGetValue(id, out Achievement a)) return a;
            throw new KeyNotFoundException($"Unknown achievement '{id}'");
        }

        private void Check()
        {
            foreach (Achievement a in _all)
            {
                if (_unlocked.Contains(a.Id) || a.Condition.Progress(_state) < 1.0) continue;
                _unlocked.Add(a.Id);
                Unlocked?.Invoke(a);
            }
        }
    }
}
