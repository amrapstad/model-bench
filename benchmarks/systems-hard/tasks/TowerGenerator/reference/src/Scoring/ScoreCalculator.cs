using System;

namespace Game.Core
{
    /// <summary>
    /// Score for a finished (or abandoned) run:
    ///   100 per floor cleared + 10 per kill + 1 per coin earned + 500 for winning,
    ///   minus 2 per turn beyond the par of 10 turns per floor of the tower.
    /// Never below 0. Generated towers then multiply by their rules' ScoreMultiplier, rounded down.
    /// </summary>
    public static class ScoreCalculator
    {
        public const int PerFloor = 100;
        public const int PerKill = 10;
        public const int WinBonus = 500;
        public const int ParTurnsPerFloor = 10;
        public const int PerExtraTurn = 2;

        public static int Calculate(RunState run)
        {
            if (run == null)
            {
                throw new ArgumentNullException(nameof(run));
            }
            int score = run.FloorsCleared * PerFloor + run.Kills * PerKill + run.CoinsEarned;
            if (run.Status == RunStatus.Won)
            {
                score += WinBonus;
            }
            int par = run.Tower.Height * ParTurnsPerFloor;
            score -= Math.Max(0, run.Turns - par) * PerExtraTurn;
            score = Math.Max(0, score);
            if (run.Rules != null)
            {
                score = (int)Math.Floor(score * run.Rules.ScoreMultiplier);
            }
            return score;
        }
    }
}
