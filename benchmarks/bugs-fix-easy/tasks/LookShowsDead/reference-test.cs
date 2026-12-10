using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LookRegressionTests
    {
        [Test]
        public void DescribeLeavesOutDefeatedEnemies()
        {
            var state = new RunState(new Player(), TowerBuilder.FromText("slime |\n"));
            state.CurrentFloor.Enemies[0].TakeDamage(100);
            StringAssert.Contains("Enemies: none", Renderer.Describe(state));
        }
    }
}
