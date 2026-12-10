using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class TurnHiddenTests
    {
        [Test]
        public void TurnFix_UnknownCommandUsesNoTurn()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime |\n")));
            var events = run.Execute("fihgt");
            Assert.AreEqual(RunEventKind.Error, events.Single().Kind);
            Assert.AreEqual(0, run.State.Turns);
            run.Execute("");
            Assert.AreEqual(0, run.State.Turns);
        }

        [Test]
        public void TurnFix_TyposDoNotLowerTheScore()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            RunLoop run = session.StartRun(TowerBuilder.FromText("slime | coins 2, gem\n"));
            for (int i = 0; i < 20; i++)
            {
                run.Execute("clmb");
            }
            run.Execute("fight");
            run.Execute("pick");
            run.Execute("climb");
            Assert.AreEqual(3, run.State.Turns);
            Assert.AreEqual(613, session.FinishRun());
        }

        [Test]
        public void TurnFix_RealCommandsStillCount()
        {
            var run = new RunLoop(new RunState(new Player(), TowerBuilder.FromText("slime |\n |\n")));
            run.Execute("xyz");
            run.Execute("f");
            run.Execute("up");
            Assert.AreEqual(2, run.State.Turns);
        }
    }
}
