using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>What the game keeps between runs.</summary>
    public sealed class Profile
    {
        private readonly Dictionary<ItemType, int> _stash = new Dictionary<ItemType, int>();

        /// <summary>Coins banked from finished runs.</summary>
        public int Coins { get; set; }

        public int BestScore { get; set; }
        public int RunsPlayed { get; set; }

        /// <summary>Enemies defeated over all runs.</summary>
        public int TotalKills { get; set; }

        /// <summary>Floors cleared over all runs.</summary>
        public int TotalFloors { get; set; }

        public ScoreBoard Scores { get; set; } = new ScoreBoard();

        /// <summary>Save-file entries this version of the game doesn't know, kept so they aren't lost.</summary>
        public List<KeyValuePair<string, string>> Extra { get; } = new List<KeyValuePair<string, string>>();

        /// <summary>Items kept between runs (gems brought home, for example).</summary>
        public int Stash(ItemType type)
        {
            return _stash.TryGetValue(type, out int n) ? n : 0;
        }

        public void SetStash(ItemType type, int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            if (count == 0)
            {
                _stash.Remove(type);
            }
            else
            {
                _stash[type] = count;
            }
        }

        /// <summary>Every stashed item type with its count, in ItemType order.</summary>
        public IReadOnlyList<KeyValuePair<ItemType, int>> StashedItems()
        {
            return _stash.OrderBy(kv => kv.Key).ToList();
        }
    }
}
