using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BombHiddenTests
    {
        private static RunLoop RunWithBombs(string layout, int bombs)
        {
            var player = new Player();
            player.Bag.Add(ItemType.Bomb, bombs);
            return new RunLoop(new RunState(player, TowerBuilder.FromText(layout)));
        }

        [Test]
        public void BombFix_KillingBombGivesReward()
        {
            RunLoop run = RunWithBombs("slime |\n", 1);
            var events = run.Execute("bomb");
            Assert.AreEqual(1, run.State.Kills);
            Assert.AreEqual(1, run.State.Player.Coins);
            Assert.AreEqual(1, run.State.CoinsEarned);
            Assert.IsTrue(events.Any(e => e.Kind == RunEventKind.Kill));
        }

        [Test]
        public void BombFix_SurvivorGivesNothing()
        {
            RunLoop run = RunWithBombs("dragon |\n", 1);
            var events = run.Execute("bomb");
            Assert.AreEqual(0, run.State.Kills);
            Assert.AreEqual(0, run.State.Player.Coins);
            Assert.AreEqual(1, run.State.Player.Level);
            Assert.IsFalse(events.Any(e => e.Kind == RunEventKind.Kill));
        }

        [Test]
        public void BombFix_BombedFloorScoresLikeFoughtFloor()
        {
            RunLoop bombed = RunWithBombs("goblin | coins 2\n", 1);
            bombed.Execute("bomb");
            bombed.Execute("pick");
            bombed.Execute("climb");
            Assert.AreEqual(100 + 10 + 3 + 2 + 500, ScoreCalculator.Calculate(bombed.State));
        }
    }
}
