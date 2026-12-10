using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>The best scores, highest first, at most Capacity of them.</summary>
    public sealed class ScoreBoard
    {
        public const int Capacity = 10;

        private readonly List<int> _scores = new List<int>();

        public ScoreBoard()
        {
        }

        public ScoreBoard(IEnumerable<int> scores)
        {
            foreach (int s in scores ?? Enumerable.Empty<int>())
            {
                Add(s);
            }
        }

        public IReadOnlyList<int> Scores => _scores;

        /// <summary>The highest score, or 0 when empty.</summary>
        public int Best => _scores.Count == 0 ? 0 : _scores[0];

        /// <summary>
        /// Adds a score. Returns its rank (1 = best), or 0 if it didn't make the board.
        /// A score equal to an existing one goes below it.
        /// </summary>
        public int Add(int score)
        {
            if (score < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(score));
            }
            int index = 0;
            while (index < _scores.Count && _scores[index] >= score)
            {
                index++;
            }
            if (index >= Capacity)
            {
                return 0;
            }
            _scores.Insert(index, score);
            if (_scores.Count > Capacity)
            {
                _scores.RemoveAt(_scores.Count - 1);
            }
            return index + 1;
        }
    }
}
