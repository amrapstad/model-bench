using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LookHiddenTests
    {
        [Test]
        public void LookFix_ClearedFloorSaysNone()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime | coins 2\n")));
            run.Execute("fight");
            StringAssert.Contains("Enemies: none\n", run.Execute("look").Single().Text);
        }

        [Test]
        public void LookFix_DescribeSkipsDead()
        {
            var state = new RunState(new Player(), TowerBuilder.FromText("bat, slime, bat |\n"));
            state.CurrentFloor.Enemies[1].TakeDamage(100);
            StringAssert.Contains("Enemies: Bat (4/4 HP), Bat (4/4 HP)\n", Renderer.Describe(state));
        }

        [Test]
        public void LookFix_FreshFloorListsAll()
        {
            var state = new RunState(new Player(), TowerBuilder.FromText("slime, bat |\n"));
            StringAssert.Contains("Enemies: Slime (6/6 HP), Bat (4/4 HP)\n", Renderer.Describe(state));
        }
    }
}
