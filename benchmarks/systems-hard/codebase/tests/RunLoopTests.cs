using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class RunLoopTests
    {
        private static RunLoop NewRun(string layout)
        {
            var player = new Player();
            player.Bag.Add(ItemType.Potion);
            return new RunLoop(new RunState(player, TowerBuilder.FromText(layout)));
        }

        [Test]
        public void Command_ParsesSynonyms()
        {
            Assert.AreEqual(CommandType.Fight, Command.Parse(" Attack ").Type);
            Assert.AreEqual(CommandType.Climb, Command.Parse("up").Type);
            Assert.AreEqual(CommandType.Unknown, Command.Parse("dance").Type);
        }

        [Test]
        public void Climb_BlockedByEnemies()
        {
            RunLoop run = NewRun("slime | coins 2\nbat |\n");
            var events = run.Execute("climb");
            Assert.AreEqual(RunEventKind.Error, events.Single().Kind);
            Assert.AreEqual(0, run.State.Turns);
        }

        [Test]
        public void FightPickClimb_Works()
        {
            RunLoop run = NewRun("slime | coins 2\nbat |\n");
            Assert.IsTrue(run.Execute("fight").Any(e => e.Kind == RunEventKind.Kill));
            Assert.IsTrue(run.Execute("pick").Any(e => e.Kind == RunEventKind.Pickup));
            Assert.AreEqual(RunEventKind.Climb, run.Execute("climb").Single().Kind);
            Assert.AreEqual(2, run.State.FloorNumber);
            Assert.AreEqual(3, run.State.Turns);
            Assert.AreEqual(1, run.State.Kills);
            Assert.AreEqual(1 + 2, run.State.CoinsEarned);   // slime reward + pickup
        }

        [Test]
        public void ClimbingFromTop_WinsRun()
        {
            RunLoop run = NewRun(" | \n");
            Assert.AreEqual(RunEventKind.Won, run.Execute("climb").Single().Kind);
            Assert.AreEqual(RunStatus.Won, run.State.Status);
            Assert.AreEqual(1, run.State.FloorsCleared);
            Assert.AreEqual(RunEventKind.Error, run.Execute("look").Single().Kind);
        }

        [Test]
        public void Pick_GuardedByEnemies()
        {
            RunLoop run = NewRun("goblin | potion\n");
            Assert.AreEqual(RunEventKind.Error, run.Execute("take").Single().Kind);
        }

        [Test]
        public void Potion_UsesOneFromBag()
        {
            RunLoop run = NewRun("slime |\n");
            run.State.Player.TakeDamage(10);
            Assert.AreEqual(RunEventKind.Heal, run.Execute("drink").Single().Kind);
            Assert.AreEqual(0, run.State.Player.Bag.Count(ItemType.Potion));
            Assert.AreEqual(RunEventKind.Error, run.Execute("potion").Single().Kind);
        }

        [Test]
        public void Bomb_NeedsABomb()
        {
            RunLoop run = NewRun("golem |\n");
            Assert.AreEqual(RunEventKind.Error, run.Execute("bomb").Single().Kind);
            run.State.Player.Bag.Add(ItemType.Bomb);
            Assert.AreEqual(RunEventKind.Fight, run.Execute("bomb").Single().Kind);
            Assert.AreEqual(24 - Items.BombDamage, run.State.CurrentFloor.Enemies[0].Hp);
        }

        [Test]
        public void Dying_EndsRun()
        {
            RunLoop run = NewRun("dragon |\n");
            Assert.IsTrue(run.Execute("fight").Any(e => e.Kind == RunEventKind.Died));
            Assert.AreEqual(RunStatus.Died, run.State.Status);
        }

        [Test]
        public void Look_DoesNotUseTurn()
        {
            RunLoop run = NewRun("slime, bat | coins 4\n");
            string text = run.Execute("look").Single().Text;
            StringAssert.StartsWith("Floor 1 of 1\n", text);
            StringAssert.Contains("Enemies: Slime (6/6 HP), Bat (4/4 HP)", text);
            StringAssert.Contains("Pickups: coins 4", text);
            Assert.AreEqual(0, run.State.Turns);
        }

        [Test]
        public void Look_ShowsBossFloor()
        {
            RunLoop run = NewRun("dragon | gem\n");
            StringAssert.StartsWith("Floor 1 of 1\nBoss floor!\n", run.Execute("look").Single().Text);
        }

        [Test]
        public void Quit_EndsRun()
        {
            RunLoop run = NewRun("slime |\n");
            run.Execute("q");
            Assert.AreEqual(RunStatus.Quit, run.State.Status);
            Assert.AreEqual(1, run.State.Turns);
        }
    }
}
