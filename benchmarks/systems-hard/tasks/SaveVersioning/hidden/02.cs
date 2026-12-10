using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class SaveV2Hidden
    {
        [Test]
        public void Migrate2_RenamesAndSplits()
        {
            var v1 = SaveDocument.Parse("coins=120\nbest=3400\nruns=7\nitems=potion:1, gem : 2\nscores=3400,2100\n");
            var v2 = SaveMigrator.ToV2(v1);
            Assert.AreEqual(2, v2.Version);
            CollectionAssert.AreEqual(new[] { "coins", "bestScore", "runs", "item.potion", "item.gem", "scores" }, v2.Keys.ToArray());
            Assert.AreEqual("3400", v2.Get("bestScore"));
            Assert.AreEqual("2", v2.Get("item.gem"));
            Assert.AreEqual("3400,2100", v2.Get("scores"));
            Assert.AreEqual(1, v1.Version);
        }

        [Test]
        public void Migrate2_EmptyItemsVanish()
        {
            var v2 = SaveMigrator.ToV2(SaveDocument.Parse("coins=1\nitems=\nruns=2\n"));
            CollectionAssert.AreEqual(new[] { "coins", "runs" }, v2.Keys.ToArray());
        }

        [Test]
        public void Migrate2_UnknownKeysStayInPlace()
        {
            var v2 = SaveMigrator.ToV2(SaveDocument.Parse("color=blue\nbest=5\nmusic=off\n"));
            CollectionAssert.AreEqual(new[] { "color", "bestScore", "music" }, v2.Keys.ToArray());
            Assert.AreEqual("blue", v2.Get("color"));
        }

        [Test]
        public void Migrate2_OnlyFromVersion1()
        {
            Assert.Throws<ArgumentException>(() => SaveMigrator.ToV2(new SaveDocument(2)));
        }

        [Test]
        public void Migrate2_BadItemEntryThrows()
        {
            Assert.Throws<SaveFormatException>(() => SaveMigrator.ToV2(SaveDocument.Parse("items=gem\n")));
            Assert.Throws<SaveFormatException>(() => SaveMigrator.ToV2(SaveDocument.Parse("items=:3\n")));
            Assert.Throws<SaveFormatException>(() => SaveMigrator.ToV2(SaveDocument.Parse("items=gem:1:2\n")));
        }

        [Test]
        public void Version2_Reads()
        {
            Profile p = SaveSerializer.Read("version=2\ncoins=9\nbestScore=800\nruns=3\nitem.gem=4\nscores=800,20\n");
            Assert.AreEqual(9, p.Coins);
            Assert.AreEqual(800, p.BestScore);
            Assert.AreEqual(3, p.RunsPlayed);
            Assert.AreEqual(4, p.Stash(ItemType.Gem));
            CollectionAssert.AreEqual(new[] { 800, 20 }, p.Scores.Scores);
        }

        [Test]
        public void Version2_BadValuesThrow()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("version=2\nbestScore=x\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("version=2\nitem.sword=1\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("version=2\nitem.gem=-1\n"));
        }

        [Test]
        public void Extra_UnknownKeysKeptInOrder()
        {
            Profile p = SaveSerializer.Read("coins=1\ncolor=blue\nruns=2\nmusic=off\n");
            CollectionAssert.AreEqual(
                new[] { new KeyValuePair<string, string>("color", "blue"), new KeyValuePair<string, string>("music", "off") },
                p.Extra);
        }

        [Test]
        public void Extra_SurvivesWriteAndRead()
        {
            Profile p = SaveSerializer.Read("version=2\ncoins=4\nlang=nb-NO\nrunes=a,b=c\n");
            Profile again = SaveSerializer.Read(SaveSerializer.Write(p));
            Assert.AreEqual(4, again.Coins);
            CollectionAssert.AreEqual(p.Extra, again.Extra);
        }

        [Test]
        public void Extra_NewProfileHasNone()
        {
            Assert.AreEqual(0, new Profile().Extra.Count);
            Assert.AreEqual(0, SaveSerializer.Read(SaveSerializer.Write(new Profile())).Extra.Count);
        }

        [Test]
        public void Extra_AddedInCodeIsWritten()
        {
            var p = new Profile { Coins = 2 };
            p.Extra.Add(new KeyValuePair<string, string>("seenIntro", "yes"));
            StringAssert.Contains("seenIntro=yes\n", SaveSerializer.Write(p));
        }

        [Test]
        public void Version2_OldFileRoundTripLosesNothing()
        {
            Profile p = SaveSerializer.Read("coins=55\nbest=800\nruns=3\nitems=gem:4,bomb:1\nscores=800,120\nfriend=ana\n");
            Profile again = SaveSerializer.Read(SaveSerializer.Write(p));
            Assert.AreEqual(55, again.Coins);
            Assert.AreEqual(800, again.BestScore);
            Assert.AreEqual(1, again.Stash(ItemType.Bomb));
            CollectionAssert.AreEqual(new[] { 800, 120 }, again.Scores.Scores);
            Assert.AreEqual("ana", again.Extra.Single(kv => kv.Key == "friend").Value);
        }
    }
}
