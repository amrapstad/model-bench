using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class SaveVersionTests
    {
        [Test]
        public void SaveDocument_ParsesVersion2()
        {
            Assert.AreEqual(2, SaveDocument.Parse("version=2\ncoins=1\n").Version);
        }

        [Test]
        public void SaveDocument_RejectsDuplicates()
        {
            var e = Assert.Throws<SaveFormatException>(() => SaveDocument.Parse("a=1\na=2\n"));
            Assert.AreEqual(2, e.Line);
        }

        [Test]
        public void SaveMigrator_UpgradesVersion1()
        {
            var doc = SaveMigrator.Upgrade(SaveDocument.Parse("best=5\n"));
            Assert.AreEqual(3, doc.Version);
            Assert.AreEqual("5", doc.Get("bestScore"));
        }

        [Test]
        public void SaveSerializer_RoundTripsStats()
        {
            var p = new Profile { TotalKills = 4 };
            Assert.AreEqual(4, SaveSerializer.Read(SaveSerializer.Write(p)).TotalKills);
        }

        [Test]
        public void SaveManager_BacksUpOldFiles()
        {
            var storage = new MemorySaveStorage();
            storage.Write("p", "coins=2\n");
            new SaveManager(storage, "p").Load();
            Assert.AreEqual("coins=2\n", storage.Read("p.v1.bak"));
        }
    }
}
