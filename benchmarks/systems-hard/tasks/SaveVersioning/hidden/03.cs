using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class SaveV3Hidden
    {
        private static long Sum(string text)
        {
            long h = 0;
            foreach (char c in text) h = (h * 31 + c) % 1000000007L;
            return h;
        }

        private static string Signed(string body)
        {
            return body + "checksum=" + Sum(body) + "\n";
        }

        [Test]
        public void Checksum_ToTextAddsIt()
        {
            var doc = new SaveDocument(3);
            doc.Set("coins", "7");
            doc.Set("name", "Åse");
            Assert.AreEqual(Signed("version=3\ncoins=7\nname=Åse\n"), doc.ToText());
        }

        [Test]
        public void Checksum_EmptyDocument()
        {
            Assert.AreEqual(Signed("version=3\n"), new SaveDocument(3).ToText());
        }

        [Test]
        public void Checksum_ParseAcceptsCorrect()
        {
            var doc = SaveDocument.Parse(Signed("version=3\ncoins=7\nruns=1\n"));
            Assert.AreEqual(3, doc.Version);
            CollectionAssert.AreEqual(new[] { "coins", "runs" }, doc.Keys.ToArray());
            Assert.IsNull(doc.Get("checksum"));
        }

        [Test]
        public void Checksum_WindowsLineEndings()
        {
            string text = Signed("version=3\ncoins=7\n").Replace("\n", "\r\n");
            Assert.AreEqual("7", SaveDocument.Parse(text).Get("coins"));
        }

        [Test]
        public void Checksum_WrongNumberIsAtItsLine()
        {
            string body = "version=3\ncoins=7\n";
            string text = body + "checksum=" + (Sum(body) + 1) + "\n";
            Assert.AreEqual(3, Assert.Throws<SaveFormatException>(() => SaveDocument.Parse(text)).Line);
        }

        [Test]
        public void Checksum_EditedFileIsRejected()
        {
            string text = Signed("version=3\ncoins=7\n").Replace("coins=7", "coins=9");
            Assert.Throws<SaveFormatException>(() => SaveDocument.Parse(text));
        }

        [Test]
        public void Checksum_MissingIsLineZero()
        {
            Assert.AreEqual(0, Assert.Throws<SaveFormatException>(() => SaveDocument.Parse("version=3\ncoins=7\n")).Line);
        }

        [Test]
        public void Checksum_NotLastIsAnError()
        {
            string body = "version=3\nchecksum=1\ncoins=7\n";
            Assert.AreEqual(2, Assert.Throws<SaveFormatException>(() => SaveDocument.Parse(Signed(body))).Line);
        }

        [Test]
        public void Migrate3_ConvertsVersion2()
        {
            var v2 = SaveDocument.Parse("version=2\ncoins=1\nbestScore=9\nruns=3\nitem.gem=2\nscores=9,4,1\ncolor=red\n");
            var v3 = SaveMigrator.ToV3(v2);
            Assert.AreEqual(3, v3.Version);
            CollectionAssert.AreEqual(
                new[] { "coins", "bestScore", "runs", "kills", "floors", "item.gem", "score.1", "score.2", "score.3", "color" },
                v3.Keys.ToArray());
            Assert.AreEqual("0", v3.Get("kills"));
            Assert.AreEqual("0", v3.Get("floors"));
            Assert.AreEqual("4", v3.Get("score.2"));
        }

        [Test]
        public void Migrate3_NoRunsPutsStatsAtEnd()
        {
            var v3 = SaveMigrator.ToV3(SaveDocument.Parse("version=2\ncoins=1\nscores=\n"));
            CollectionAssert.AreEqual(new[] { "coins", "kills", "floors" }, v3.Keys.ToArray());
        }

        [Test]
        public void Migrate3_OnlyFromVersion2()
        {
            Assert.Throws<ArgumentException>(() => SaveMigrator.ToV3(new SaveDocument(1)));
            Assert.Throws<ArgumentException>(() => SaveMigrator.ToV3(new SaveDocument(3)));
        }

        [Test]
        public void Upgrade_FromEveryVersion()
        {
            var fromV1 = SaveMigrator.Upgrade(SaveDocument.Parse("best=5\nitems=gem:1\nscores=5\n"));
            Assert.AreEqual(3, fromV1.Version);
            CollectionAssert.AreEqual(new[] { "bestScore", "item.gem", "score.1", "kills", "floors" }, fromV1.Keys.ToArray());
            var v3 = new SaveDocument(3);
            v3.Set("coins", "1");
            Assert.AreEqual(3, SaveMigrator.Upgrade(v3).Version);
            Assert.AreEqual("1", SaveMigrator.Upgrade(v3).Get("coins"));
        }

        [Test]
        public void Version3_Reads()
        {
            Profile p = SaveSerializer.Read(Signed("version=3\ncoins=120\nbestScore=3400\nruns=7\nkills=41\nfloors=23\n" +
                                                   "item.potion=1\nitem.gem=2\nscore.2=2100\nscore.1=3400\nmood=calm\n"));
            Assert.AreEqual(120, p.Coins);
            Assert.AreEqual(41, p.TotalKills);
            Assert.AreEqual(23, p.TotalFloors);
            Assert.AreEqual(2, p.Stash(ItemType.Gem));
            CollectionAssert.AreEqual(new[] { 3400, 2100 }, p.Scores.Scores);
            Assert.AreEqual("calm", p.Extra.Single().Value);
        }

        [Test]
        public void Version3_BadValuesThrow()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(Signed("version=3\nkills=-1\n")));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(Signed("version=3\nfloors=many\n")));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(Signed("version=3\nscore.0=5\n")));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(Signed("version=3\nscore.x=5\n")));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(Signed("version=3\nscore.1=-5\n")));
        }

        [Test]
        public void Version3_StatsRoundTrip()
        {
            var p = new Profile { Coins = 3, TotalKills = 12, TotalFloors = 5 };
            p.Scores.Add(70);
            Profile again = SaveSerializer.Read(SaveSerializer.Write(p));
            Assert.AreEqual(12, again.TotalKills);
            Assert.AreEqual(5, again.TotalFloors);
            CollectionAssert.AreEqual(new[] { 70 }, again.Scores.Scores);
        }

        [Test]
        public void Version3_OldFilesHaveZeroStats()
        {
            Profile p = SaveSerializer.Read("coins=1\nruns=4\n");
            Assert.AreEqual(0, p.TotalKills);
            Assert.AreEqual(4, p.RunsPlayed);
        }
    }
}
