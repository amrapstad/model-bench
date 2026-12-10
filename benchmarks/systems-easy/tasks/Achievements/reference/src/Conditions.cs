using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What the tracker knows, for conditions to look at.</summary>
    public sealed class ProgressState
    {
        internal readonly Dictionary<string, int> Items = new Dictionary<string, int>(StringComparer.Ordinal);

        public int BestHeight { get; internal set; }
        public int Streak { get; internal set; }

        public int ItemCount(string id)
        {
            return Items.TryGetValue(id, out int n) ? n : 0;
        }
    }

    public interface ICondition
    {
        /// <summary>Progress between 0 and 1; 1 means met.</summary>
        double Progress(ProgressState state);
    }

    public sealed class HeightCondition : ICondition
    {
        private readonly int _meters;

        public HeightCondition(int meters)
        {
            if (meters < 1) throw new ArgumentOutOfRangeException(nameof(meters));
            _meters = meters;
        }

        public double Progress(ProgressState state) => Math.Min(1.0, (double)state.BestHeight / _meters);
    }

    public sealed class StreakCondition : ICondition
    {
        private readonly int _runs;

        public StreakCondition(int runs)
        {
            if (runs < 1) throw new ArgumentOutOfRangeException(nameof(runs));
            _runs = runs;
        }

        public double Progress(ProgressState state) => Math.Min(1.0, (double)state.Streak / _runs);
    }

    public sealed class ItemsCondition : ICondition
    {
        private readonly string _itemId;
        private readonly int _count;

        public ItemsCondition(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId)) throw new ArgumentException("itemId is required", nameof(itemId));
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            _itemId = itemId;
            _count = count;
        }

        public double Progress(ProgressState state) => Math.Min(1.0, (double)state.ItemCount(_itemId) / _count);
    }

    public sealed class AllOfCondition : ICondition
    {
        private readonly ICondition[] _parts;

        public AllOfCondition(params ICondition[] parts)
        {
            if (parts == null || parts.Length == 0) throw new ArgumentException("At least one part is needed", nameof(parts));
            if (parts.Any(p => p == null)) throw new ArgumentNullException(nameof(parts));
            _parts = parts.ToArray();
        }

        public double Progress(ProgressState state) => _parts.Average(p => p.Progress(state));
    }
}
