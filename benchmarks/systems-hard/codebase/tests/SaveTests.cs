using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class SaveTests
    {
        private static Profile Sample()
        {
            var profile = new Profile { Coins = 120, BestScore = 3400, RunsPlayed = 7 };
            profile.SetStash(ItemType.Gem, 2);
            profile.SetStash(ItemType.Potion, 1);
            profile.Scores = new ScoreBoard(new[] { 900, 3400, 2100 });
            return profile;
        }

        [Test]
        public void RoundTrip_KeepsEverything()
        {
            Profile loaded = SaveSerializer.Read(SaveSerializer.Write(Sample()));
            Assert.AreEqual(120, loaded.Coins);
            Assert.AreEqual(3400, loaded.BestScore);
            Assert.AreEqual(7, loaded.RunsPlayed);
            Assert.AreEqual(2, loaded.Stash(ItemType.Gem));
            Assert.AreEqual(1, loaded.Stash(ItemType.Potion));
            CollectionAssert.AreEqual(new[] { 3400, 2100, 900 }, loaded.Scores.Scores);
        }

        [Test]
        public void RoundTrip_EmptyProfile()
        {
            Profile loaded = SaveSerializer.Read(SaveSerializer.Write(new Profile()));
            Assert.AreEqual(0, loaded.Coins);
            Assert.AreEqual(0, loaded.Scores.Scores.Count);
            Assert.AreEqual(0, loaded.StashedItems().Count);
        }

        [Test]
        public void Read_ClassicFile()
        {
            Profile loaded = SaveSerializer.Read("coins=55\nbest=800\nruns=3\nitems=gem:4\nscores=800,120\n");
            Assert.AreEqual(55, loaded.Coins);
            Assert.AreEqual(800, loaded.BestScore);
            Assert.AreEqual(3, loaded.RunsPlayed);
            Assert.AreEqual(4, loaded.Stash(ItemType.Gem));
            CollectionAssert.AreEqual(new[] { 800, 120 }, loaded.Scores.Scores);
        }

        [Test]
        public void Read_WindowsLineEndings()
        {
            Profile loaded = SaveSerializer.Read("coins=9\r\nbest=10\r\nruns=1\r\nitems=\r\nscores=10\r\n");
            Assert.AreEqual(9, loaded.Coins);
            Assert.AreEqual(10, loaded.BestScore);
        }

        [Test]
        public void Manager_NothingSaved_GivesNewProfile()
        {
            var manager = new SaveManager(new MemorySaveStorage());
            Assert.AreEqual(0, manager.Load().RunsPlayed);
        }

        [Test]
        public void Manager_SaveThenLoad()
        {
            var storage = new MemorySaveStorage();
            new SaveManager(storage).Save(Sample());
            Assert.IsTrue(storage.Exists(SaveManager.DefaultKey));
            Assert.AreEqual(3400, new SaveManager(storage).Load().BestScore);
        }
    }
}
