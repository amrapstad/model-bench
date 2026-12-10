using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LookReportTests
    {
        [Test]
        public void Look_ListsOnlyLivingEnemies()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime, bat |\n")));
            run.Execute("fight");
            string text = run.Execute("look").Single().Text;
            StringAssert.Contains("Enemies: Bat (4/4 HP)\n", text);
        }
    }
}
