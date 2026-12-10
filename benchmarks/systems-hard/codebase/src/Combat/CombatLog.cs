using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>What happened in one fight.</summary>
    public sealed class CombatLog
    {
        private readonly List<string> _lines = new List<string>();

        public int Rounds { get; internal set; }
        public int DamageDealt { get; internal set; }
        public int DamageTaken { get; internal set; }
        public bool PlayerWon { get; internal set; }

        /// <summary>True when the fight hit the round limit with both sides alive.</summary>
        public bool Stalemate { get; internal set; }

        public IReadOnlyList<string> Lines => _lines;

        internal void Add(string line)
        {
            _lines.Add(line);
        }
    }
}
