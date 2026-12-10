using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class SaveUpgradeHidden
    {
        private static long Sum(string text)
        {
            long h = 0;
            foreach (char c in text) h = (h * 31 + c) % 1000000007L;
            return h;
        }

        [Test]
        public void Format_WriteIsExactVersion3()
        {
            var p = new Profile { Coins = 120, BestScore = 3400, RunsPlayed = 7, TotalKills = 41, TotalFloors = 23 };
            p.SetStash(ItemType.Gem, 2);
            p.SetStash(ItemType.Potion, 1);
            p.Scores = new ScoreBoard(new[] { 2100, 3400 });
            p.Extra.Add(new KeyValuePair<string, string>("lang", "en"));
            string body = "version=3\ncoins=120\nbestScore=3400\nruns=7\nkills=41\nfloors=23\n" +
                          "item.potion=1\nitem.gem=2\nscore.1=3400\nscore.2=2100\nlang=en\n";
            Assert.AreEqual(body + "checksum=" + Sum(body) + "\n", SaveSerializer.Write(p));
            Assert.AreEqual(3, SaveSerializer.CurrentVersion);
        }

        [Test]
        public void Upgrade_OldFileGetsBackupAndRewrite()
        {
            var storage = new MemorySaveStorage();
            const string old = "coins=55\nbest=800\nruns=3\nitems=gem:4\nscores=800,120\n";
            storage.Write("profile.sav", old);
            var manager = new SaveManager(storage);
            Profile p = manager.Load();
            Assert.AreEqual(55, p.Coins);
            Assert.AreEqual("profile.sav.v1.bak", manager.BackupKey(1));
            Assert.AreEqual(old, storage.Read("profile.sav.v1.bak"));
            string now = storage.Read("profile.sav");
            StringAssert.StartsWith("version=3\n", now);
            Assert.AreEqual(800, SaveSerializer.Read(now).BestScore);
        }

        [Test]
        public void Upgrade_Version2BackupName()
        {
            var storage = new MemorySaveStorage();
            storage.Write("slot2", "version=2\ncoins=4\n");
            new SaveManager(storage, "slot2").Load();
            Assert.AreEqual("version=2\ncoins=4\n", storage.Read("slot2.v2.bak"));
            StringAssert.StartsWith("version=3\n", storage.Read("slot2"));
        }

        [Test]
        public void Upgrade_ExistingBackupNotOverwritten()
        {
            var storage = new MemorySaveStorage();
            storage.Write("profile.sav.v1.bak", "keep me");
            storage.Write("profile.sav", "coins=1\n");
            new SaveManager(storage).Load();
            Assert.AreEqual("keep me", storage.Read("profile.sav.v1.bak"));
            StringAssert.StartsWith("version=3\n", storage.Read("profile.sav"));
        }

        [Test]
        public void Upgrade_CurrentFileWritesNothing()
        {
            var storage = new MemorySaveStorage();
            var manager = new SaveManager(storage);
            manager.Save(new Profile { Coins = 8 });
            string before = storage.Read("profile.sav");
            Assert.AreEqual(8, manager.Load().Coins);
            Assert.AreEqual(before, storage.Read("profile.sav"));
            Assert.AreEqual(1, storage.Keys.Count);
        }

        [Test]
        public void Upgrade_CorruptFileChangesNothing()
        {
            var storage = new MemorySaveStorage();
            storage.Write("profile.sav", "coins=1\ncoins=2\n");
            Assert.Throws<SaveFormatException>(() => new SaveManager(storage).Load());
            Assert.AreEqual("coins=1\ncoins=2\n", storage.Read("profile.sav"));
            Assert.AreEqual(1, storage.Keys.Count);
            storage.Write("profile.sav", "coins=-4\n");
            Assert.Throws<SaveFormatException>(() => new SaveManager(storage).Load());
            Assert.AreEqual(1, storage.Keys.Count);
        }

        [Test]
        public void Upgrade_NothingSavedWritesNothing()
        {
            var storage = new MemorySaveStorage();
            Assert.AreEqual(0, new SaveManager(storage).Load().Coins);
            Assert.AreEqual(0, storage.Keys.Count);
        }

        [Test]
        public void Stats_FinishRunCountsKillsAndFloors()
        {
            var storage = new MemorySaveStorage();
            var session = new GameSession(new SaveManager(storage));
            RunLoop run = session.StartRun(TowerBuilder.FromText("slime, bat |\nslime |\ngolem |\n"));
            run.Execute("fight");
            run.Execute("fight");
            run.Execute("climb");
            run.Execute("fight");
            run.Execute("climb");
            run.Execute("quit");
            session.FinishRun();
            Assert.AreEqual(3, session.Profile.TotalKills);
            Assert.AreEqual(2, session.Profile.TotalFloors);
            Profile saved = new SaveManager(storage).Load();
            Assert.AreEqual(3, saved.TotalKills);
            Assert.AreEqual(2, saved.TotalFloors);
        }

        [Test]
        public void Stats_AddUpOverRuns()
        {
            var session = new GameSession(new SaveManager(new MemorySaveStorage()));
            for (int i = 0; i < 2; i++)
            {
                RunLoop run = session.StartRun(TowerBuilder.FromText("slime |\n"));
                run.Execute("fight");
                run.Execute("climb");
                session.FinishRun();
            }
            Assert.AreEqual(2, session.Profile.TotalKills);
            Assert.AreEqual(2, session.Profile.TotalFloors);
        }

        [Test]
        public void Upgrade_KeepsUnknownDataThroughLoad()
        {
            var storage = new MemorySaveStorage();
            storage.Write("profile.sav", "coins=5\nfriend=ana\n");
            new SaveManager(storage).Load();
            Profile again = new SaveManager(storage).Load();
            Assert.AreEqual("ana", again.Extra.Single(kv => kv.Key == "friend").Value);
        }
    }
}
