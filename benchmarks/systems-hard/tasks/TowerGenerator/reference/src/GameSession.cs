using System;

namespace Game.Core
{
    /// <summary>
    /// Ties runs to the saved profile. Start a run, play it through Run, then FinishRun to bank the
    /// result: coins go to the profile, gems in the bag go to the stash, the score goes on the board,
    /// and the profile is saved.
    /// </summary>
    public sealed class GameSession
    {
        public const int StartingPotions = 1;

        private readonly SaveManager _saves;

        public GameSession(SaveManager saves)
        {
            _saves = saves ?? throw new ArgumentNullException(nameof(saves));
            Profile = _saves.Load();
        }

        public Profile Profile { get; }

        /// <summary>The run in progress, or null between runs.</summary>
        public RunLoop Run { get; private set; }

        public RunLoop StartRun(Tower tower)
        {
            return Start(new RunState(NewPlayer(), tower));
        }

        /// <summary>Starts a run in a tower generated from the seed with the given rules.</summary>
        public RunLoop StartGeneratedRun(int seed, int floors, DifficultyRules rules)
        {
            Tower tower = new TowerGenerator(rules).Generate(seed, floors);
            return Start(new RunState(NewPlayer(), tower, seed, rules));
        }

        private RunLoop Start(RunState state)
        {
            if (Run != null)
            {
                throw new InvalidOperationException("A run is already in progress");
            }
            Run = new RunLoop(state);
            return Run;
        }

        private static Player NewPlayer()
        {
            var player = new Player();
            player.Bag.Add(ItemType.Potion, StartingPotions);
            return player;
        }

        /// <summary>Banks the finished run and returns its score.</summary>
        public int FinishRun()
        {
            if (Run == null)
            {
                throw new InvalidOperationException("No run in progress");
            }
            RunState state = Run.State;
            if (!state.IsOver)
            {
                throw new InvalidOperationException("The run is still going; quit it first");
            }
            int score = ScoreCalculator.Calculate(state);
            Profile.RunsPlayed++;
            Profile.Coins += state.Player.Coins;
            int gems = state.Player.Bag.Count(ItemType.Gem);
            if (gems > 0)
            {
                Profile.SetStash(ItemType.Gem, Profile.Stash(ItemType.Gem) + gems);
            }
            Profile.Scores.Add(score);
            Profile.BestScore = Math.Max(Profile.BestScore, score);
            _saves.Save(Profile);
            Run = null;
            return score;
        }
    }
}
