using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class GeneratedRunHidden
    {
        private static Tower Small()
        {
            return TowerBuilder.FromText("slime | coins 2\n");
        }

        [Test]
        public void RunState_HandMadeHasNoSeed()
        {
            var s = new RunState(new Player(), Small());
            Assert.IsNull(s.Seed);
            Assert.IsNull(s.Rules);
        }

        [Test]
        public void RunState_RemembersSeedAndRules()
        {
            var s = new RunState(new Player(), Small(), 42, DifficultyRules.Hard);
            Assert.AreEqual(42, s.Seed);
            Assert.AreSame(DifficultyRules.Hard, s.Rules);
            Assert.Throws<ArgumentNullException>(() => new RunState(new Player(), Small(), 1, null));
        }

        [Test]
        public void Session_StartGeneratedRun()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            RunLoop run = session.StartGeneratedRun(9, 8, DifficultyRules.Normal);
            Assert.AreEqual(8, run.State.Tower.Height);
            Assert.AreEqual(9, run.State.Seed);
            Assert.AreSame(DifficultyRules.Normal, run.State.Rules);
            Assert.AreEqual(1, run.State.Player.Bag.Count(ItemType.Potion));
            var expected = new TowerGenerator(DifficultyRules.Normal).GenerateFloor(9, 3);
            CollectionAssert.AreEqual(expected.Enemies.Select(e => e.Kind), run.State.Tower.Floor(3).Enemies.Select(e => e.Kind));
            Assert.Throws<InvalidOperationException>(() => session.StartGeneratedRun(1, 3, DifficultyRules.Normal));
        }

        [Test]
        public void Session_FinishGeneratedRun()
        {
            var storage = new MemorySaveStorage();
            var session = new GameSession(new SaveManager(storage));
            session.StartGeneratedRun(3, 5, DifficultyRules.Hard).Execute("quit");
            Assert.AreEqual(0, session.FinishRun());
            Assert.AreEqual(1, new SaveManager(storage).Load().RunsPlayed);
        }

        [Test]
        public void Score_HardMultipliesAndRoundsDown()
        {
            var plain = new RunState(new Player(), Small());
            var hard = new RunState(new Player(), Small(), 5, DifficultyRules.Hard);
            foreach (var s in new[] { plain, hard })
            {
                var run = new RunLoop(s);
                run.Execute("fight");
                run.Execute("pick");
                run.Execute("climb");
            }
            Assert.AreEqual(613, ScoreCalculator.Calculate(plain));
            Assert.AreEqual(919, ScoreCalculator.Calculate(hard));      // 613 * 1.5 = 919.5
        }

        [Test]
        public void Score_NormalUnchanged()
        {
            var s = new RunState(new Player(), Small(), 5, DifficultyRules.Normal);
            var run = new RunLoop(s);
            run.Execute("fight");
            run.Execute("climb");
            Assert.AreEqual(611, ScoreCalculator.Calculate(s));
        }

        [Test]
        public void Score_MultiplierAfterPenalty()
        {
            var s = new RunState(new Player(), Small(), 5, DifficultyRules.Hard);
            s.Player.Bag.Add(ItemType.Potion, 9);
            var run = new RunLoop(s);
            for (int i = 0; i < 9; i++) run.Execute("drink");
            run.Execute("fight");
            run.Execute("climb");
            // (100 + 10 + 1 + 500 - 2) * 1.5 = 913.5
            Assert.AreEqual(913, ScoreCalculator.Calculate(s));
        }

        [Test]
        public void Look_ShowsSeedLast()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            RunLoop run = session.StartGeneratedRun(42, 6, DifficultyRules.Hard);
            string text = run.Execute("look").Single().Text;
            StringAssert.StartsWith("Floor 1 of 6\n", text);
            Assert.AreEqual("Seed: 42 (hard)", text.Split('\n').Last());
        }

        [Test]
        public void Look_HandMadeUnchanged()
        {
            var run = new RunLoop(new RunState(new Player(), Small()));
            string text = run.Execute("look").Single().Text;
            Assert.IsFalse(text.Contains("Seed"));
            StringAssert.EndsWith("Bag: empty", text);
        }
    }
}
