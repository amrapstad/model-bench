using System;
using System.Collections.Generic;
using System.Linq;

namespace Game
{
    public enum QuestState
    {
        Active,
        Completed,
        Failed,
    }

    public sealed class Quest
    {
        public Quest(string id, string title, int target, int rewardCoins)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("id is required", nameof(id));
            if (target < 1) throw new ArgumentOutOfRangeException(nameof(target));
            if (rewardCoins < 0) throw new ArgumentOutOfRangeException(nameof(rewardCoins));
            Id = id;
            Title = title ?? id;
            Target = target;
            RewardCoins = rewardCoins;
        }

        public string Id { get; }
        public string Title { get; }
        public int Target { get; }
        public int RewardCoins { get; }
        public int Progress { get; internal set; }
        public QuestState State { get; internal set; }

        /// <summary>Progress as a whole percentage, rounded down: 1 of 3 is 33.</summary>
        public int PercentDone => (int)(100.0 * Progress / Target);
    }

    /// <summary>The player's quests. Each quest counts up to its target and then completes.</summary>
    public sealed class QuestLog
    {
        private readonly Dictionary<string, Quest> _quests = new Dictionary<string, Quest>();

        public event Action<Quest> Completed;

        public int Count => _quests.Count;

        public void Add(Quest quest)
        {
            if (quest == null) throw new ArgumentNullException(nameof(quest));
            if (_quests.ContainsKey(quest.Id)) throw new InvalidOperationException($"quest {quest.Id} is already in the log");
            _quests.Add(quest.Id, quest);
        }

        /// <summary>The quest with this id, or null if there is none.</summary>
        public Quest Find(string id)
        {
            if (id == null)
            {
                return null;
            }
            return _quests.TryGetValue(id, out Quest q) ? q : null;
        }

        /// <summary>Adds progress to an active quest and completes it when the target is reached.
        /// Returns false for an unknown id or a quest that is no longer active.</summary>
        public bool AddProgress(string id, int amount)
        {
            if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));
            Quest q = Find(id);
            if (q == null || q.State != QuestState.Active)
            {
                return false;
            }
            q.Progress = Math.Min(q.Target, q.Progress + amount);
            if (q.Progress >= q.Target)
            {
                q.State = QuestState.Completed;
                Completed?.Invoke(q);
            }
            return true;
        }

        public bool Fail(string id)
        {
            Quest q = Find(id);
            if (q == null || q.State != QuestState.Active)
            {
                return false;
            }
            q.State = QuestState.Failed;
            return true;
        }

        /// <summary>Removes every completed or failed quest. Returns how many were removed.</summary>
        public int ClearFinished()
        {
            List<string> finished = _quests.Values
                .Where(q => q.State != QuestState.Active)
                .Select(q => q.Id)
                .ToList();
            foreach (string id in finished)
            {
                _quests.Remove(id);
            }
            return finished.Count;
        }

        /// <summary>Coins from all completed quests.</summary>
        public int TotalReward()
        {
            int sum = 0;
            foreach (Quest q in _quests.Values)
            {
                if (q.State == QuestState.Completed)
                {
                    sum += q.RewardCoins;
                }
            }
            return sum;
        }

        /// <summary>Active quests, most nearly done first; ties by id.</summary>
        public IReadOnlyList<Quest> ActiveByProgress()
        {
            return _quests.Values
                .Where(q => q.State == QuestState.Active)
                .OrderByDescending(q => (double)q.Progress / q.Target)
                .ThenBy(q => q.Id, StringComparer.Ordinal)
                .ToList();
        }
    }
}
