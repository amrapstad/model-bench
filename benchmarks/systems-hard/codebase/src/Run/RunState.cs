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
