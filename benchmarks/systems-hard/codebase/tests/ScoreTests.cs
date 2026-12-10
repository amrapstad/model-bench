using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class ScoreTests
    {
        [Test]
        public void Calculate_WonRun()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime | coins 2\n")));
            run.Execute("fight");
            run.Execute("pick");
            run.Execute("climb");
            // 1 floor * 100 + 1 kill * 10 + 3 coins + 500 win bonus
            Assert.AreEqual(613, ScoreCalculator.Calculate(run.State));
        }

        [Test]
        public void Calculate_SlowRunLosesPoints()
        {
            var state = new RunState(new Player(), TowerBuilder.FromText("slime |\n"));
            var run = new RunLoop(state);
            for (int i = 0; i < 9; i++)
            {
                run.Execute("drink");   // errors: no turn used
            }
            Assert.AreEqual(0, state.Turns);
            state.Player.Bag.Add(ItemType.Potion, 9);
            for (int i = 0; i < 9; i++)
            {
                run.Execute("drink");
            }
            run.Execute("fight");
            run.Execute("climb");
            // 11 turns against a par of 10: 100 + 10 + 1 + 500 - 2
            Assert.AreEqual(609, ScoreCalculator.Calculate(state));
        }

        [Test]
        public void Calculate_NeverNegative()
        {
            var state = new RunState(new Player(), TowerBuilder.FromText("slime |\n"));
            state.Player.Bag.Add(ItemType.Potion, 9);
            var run = new RunLoop(state);
            for (int i = 0; i < 9; i++)
            {
                run.Execute("drink");
            }
            run.Execute("quit");
            Assert.AreEqual(0, ScoreCalculator.Calculate(state));
        }

        [Test]
        public void ScoreBoard_KeepsBestTen()
        {
            var board = new ScoreBoard();
            for (int i = 1; i <= 12; i++)
            {
                board.Add(i * 10);
            }
            Assert.AreEqual(10, board.Scores.Count);
            Assert.AreEqual(120, board.Best);
            Assert.AreEqual(30, board.Scores[9]);
            Assert.AreEqual(0, board.Add(5));
            Assert.AreEqual(1, board.Add(500));
        }

        [Test]
        public void ScoreBoard_TieGoesBelow()
        {
            var board = new ScoreBoard(new[] { 50, 30 });
            Assert.AreEqual(3, board.Add(30));
        }
    }
}
