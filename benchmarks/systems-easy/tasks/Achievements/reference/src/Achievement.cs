using System;

namespace Game.Core
{
    public sealed class RunResult
    {
        public RunResult(int maxHeight, bool reachedTop)
        {
            if (maxHeight < 0) throw new ArgumentOutOfRangeException(nameof(maxHeight));
            MaxHeight = maxHeight;
            ReachedTop = reachedTop;
        }

        public int MaxHeight { get; }
        public bool ReachedTop { get; }
    }

    public sealed class Achievement
    {
        public Achievement(string id, string title, ICondition condition)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("id is required", nameof(id));
            Id = id;
            Title = title;
            Condition = condition ?? throw new ArgumentNullException(nameof(condition));
        }

        public string Id { get; }
        public string Title { get; }
        public ICondition Condition { get; }
    }
}
