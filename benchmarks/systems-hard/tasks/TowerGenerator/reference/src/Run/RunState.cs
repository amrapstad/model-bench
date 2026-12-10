using System;

namespace Game.Core
{
    /// <summary>Everything about the run in progress.</summary>
    public sealed class RunState
    {
        public RunState(Player player, Tower tower)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Tower = tower ?? throw new ArgumentNullException(nameof(tower));
            FloorNumber = 1;
            Status = RunStatus.InProgress;
        }

        /// <summary>A run in a generated tower: remembers the seed and the rules it was made with.</summary>
        public RunState(Player player, Tower tower, int seed, DifficultyRules rules)
            : this(player, tower)
        {
            Seed = seed;
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        /// <summary>The seed of a generated tower, or null for a hand-made one.</summary>
        public int? Seed { get; }

        /// <summary>The rules of a generated tower, or null for a hand-made one.</summary>
        public DifficultyRules Rules { get; }

        public Player Player { get; }
        public Tower Tower { get; }

        /// <summary>The floor the player is on (1 = bottom).</summary>
        public int FloorNumber { get; internal set; }

        /// <summary>Commands that did something (errors and "look" are not counted).</summary>
        public int Turns { get; internal set; }

        public int Kills { get; internal set; }

        /// <summary>Coins picked up or won from enemies during this run.</summary>
        public int CoinsEarned { get; internal set; }

        public RunStatus Status { get; internal set; }
        public Floor CurrentFloor => Tower.Floor(FloorNumber);
        public bool IsOver => Status != RunStatus.InProgress;

        /// <summary>Floors fully behind the player: all of them after a win, else those below the current one.</summary>
        public int FloorsCleared => Status == RunStatus.Won ? Tower.Height : FloorNumber - 1;
    }
}
