using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class TypoRegressionTests
    {
        [Test]
        public void MistypedCommandDoesNotCountAsATurn()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime |\n")));
            run.Execute("figth");
            Assert.AreEqual(0, run.State.Turns);
        }
    }
}
