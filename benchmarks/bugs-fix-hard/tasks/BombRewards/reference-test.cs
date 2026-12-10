using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BombRewardRegressionTests
    {
        [Test]
        public void EnemyKilledByBombCountsAsKill()
        {
            var player = new Player();
            player.Bag.Add(ItemType.Bomb);
            var run = new RunLoop(new RunState(player, TowerBuilder.FromText("bat |\n")));
            run.Execute("bomb");
            Assert.AreEqual(1, run.State.Kills);
        }
    }
}
