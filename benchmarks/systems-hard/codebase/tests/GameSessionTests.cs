using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class GameSessionTests
    {
        [Test]
        public void FinishRun_BanksAndSaves()
        {
            var storage = new MemorySaveStorage();
            var session = new GameSession(new SaveManager(storage));
            RunLoop run = session.StartRun(TowerBuilder.FromText("slime | coins 2, gem\n"));
            Assert.AreEqual(1, run.State.Player.Bag.Count(ItemType.Potion));
            run.Execute("fight");
            run.Execute("pick");
            run.Execute("climb");
            int score = session.FinishRun();
            Assert.AreEqual(613, score);
            Assert.IsNull(session.Run);

            Profile saved = new SaveManager(storage).Load();
            Assert.AreEqual(1, saved.RunsPlayed);
            Assert.AreEqual(3, saved.Coins);
            Assert.AreEqual(613, saved.BestScore);
            Assert.AreEqual(1, saved.Stash(ItemType.Gem));
            CollectionAssert.AreEqual(new[] { 613 }, saved.Scores.Scores);
        }

        [Test]
        public void Session_LoadsSavedProfile()
        {
            var storage = new MemorySaveStorage();
            new SaveManager(storage).Save(new Profile { Coins = 40, RunsPlayed = 2 });
            var session = new GameSession(new SaveManager(storage));
            Assert.AreEqual(40, session.Profile.Coins);
        }

        [Test]
        public void FinishRun_WhileRunning_Throws()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            session.StartRun(TowerBuilder.Default());
            Assert.Throws<InvalidOperationException>(() => session.FinishRun());
            Assert.Throws<InvalidOperationException>(() => session.StartRun(TowerBuilder.Default()));
        }

        [Test]
        public void TwoRuns_BestScoreKept()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            session.StartRun(TowerBuilder.FromText("slime |\n")).Execute("quit");
            int first = session.FinishRun();
            RunLoop run = session.StartRun(TowerBuilder.FromText("slime |\n"));
            run.Execute("fight");
            run.Execute("climb");
            int second = session.FinishRun();
            Assert.Greater(second, first);
            Assert.AreEqual(second, session.Profile.BestScore);
            Assert.AreEqual(2, session.Profile.RunsPlayed);
        }
    }
}
