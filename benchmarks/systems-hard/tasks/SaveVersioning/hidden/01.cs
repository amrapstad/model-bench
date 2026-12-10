using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class SaveStrictHidden
    {
        private static int LineOf(string text)
        {
            return Assert.Throws<SaveFormatException>(() => SaveDocument.Parse(text)).Line;
        }

        [Test]
        public void Document_SetGetRemoveKeepOrder()
        {
            var doc = new SaveDocument(1);
            doc.Set("b", "1");
            doc.Set("a", "2");
            doc.Set("b", "3");
            CollectionAssert.AreEqual(new[] { "b", "a" }, doc.Keys.ToArray());
            Assert.AreEqual("3", doc.Get("b"));
            Assert.IsNull(doc.Get("zzz"));
            Assert.IsTrue(doc.Remove("b"));
            Assert.IsFalse(doc.Remove("b"));
            CollectionAssert.AreEqual(new[] { "a" }, doc.Keys.ToArray());
        }

        [Test]
        public void Document_BadKeysAndValuesThrow()
        {
            var doc = new SaveDocument(2);
            Assert.Throws<ArgumentException>(() => doc.Set("", "1"));
            Assert.Throws<ArgumentException>(() => doc.Set(null, "1"));
            Assert.Throws<ArgumentException>(() => doc.Set("a=b", "1"));
            Assert.Throws<ArgumentException>(() => doc.Set("a\nb", "1"));
            Assert.Throws<ArgumentException>(() => doc.Set("version", "2"));
            Assert.Throws<ArgumentException>(() => doc.Set("checksum", "2"));
            Assert.Throws<ArgumentException>(() => doc.Set("a", null));
            Assert.Throws<ArgumentException>(() => doc.Set("a", "x\ny"));
            Assert.DoesNotThrow(() => doc.Set("a", "x=y"));
        }

        [Test]
        public void Document_VersionMustBeOneToThree()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SaveDocument(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SaveDocument(4));
            Assert.AreEqual(2, new SaveDocument(2).Version);
        }

        [Test]
        public void Document_ToTextVersion1And2()
        {
            var v1 = new SaveDocument(1);
            v1.Set("coins", "5");
            v1.Set("note", "a=b");
            Assert.AreEqual("coins=5\nnote=a=b\n", v1.ToText());
            var v2 = new SaveDocument(2);
            v2.Set("coins", "5");
            Assert.AreEqual("version=2\ncoins=5\n", v2.ToText());
            Assert.AreEqual("version=2\n", new SaveDocument(2).ToText());
        }

        [Test]
        public void Parse_Version1()
        {
            var doc = SaveDocument.Parse("coins = 5\r\n\r\n  runs=2  \nnote=x=y\n");
            Assert.AreEqual(1, doc.Version);
            CollectionAssert.AreEqual(new[] { "coins", "runs", "note" }, doc.Keys.ToArray());
            Assert.AreEqual("5", doc.Get("coins"));
            Assert.AreEqual("2", doc.Get("runs"));
            Assert.AreEqual("x=y", doc.Get("note"));
        }

        [Test]
        public void Parse_Version2()
        {
            var doc = SaveDocument.Parse("\nversion=2\ncoins=1\n");
            Assert.AreEqual(2, doc.Version);
            CollectionAssert.AreEqual(new[] { "coins" }, doc.Keys.ToArray());
            Assert.AreEqual("version=2\ncoins=1\n", doc.ToText());
        }

        [Test]
        public void Parse_EmptyTextIsLineZero()
        {
            Assert.AreEqual(0, LineOf(""));
            Assert.AreEqual(0, LineOf(" \n\n  "));
            Assert.AreEqual(0, Assert.Throws<SaveFormatException>(() => SaveDocument.Parse(null)).Line);
        }

        [Test]
        public void Parse_LineWithoutEqualsSign()
        {
            Assert.AreEqual(3, LineOf("coins=1\n\nhello\nruns=2\n"));
            Assert.AreEqual(2, LineOf("coins=1\r\nhello\r\n"));
        }

        [Test]
        public void Parse_EmptyKey()
        {
            Assert.AreEqual(2, LineOf("coins=1\n =5\n"));
        }

        [Test]
        public void Parse_UnsupportedVersion()
        {
            Assert.AreEqual(1, LineOf("version=4\ncoins=1\n"));
            Assert.AreEqual(2, LineOf("\nversion=abc\n"));
            Assert.AreEqual(1, LineOf("version=1\ncoins=1\n"));
            Assert.AreEqual(1, LineOf("version=0\n"));
        }

        [Test]
        public void Parse_VersionNotFirst()
        {
            Assert.AreEqual(2, LineOf("coins=1\nversion=2\n"));
            Assert.AreEqual(3, LineOf("version=2\ncoins=1\nversion=2\n"));
        }

        [Test]
        public void Parse_DuplicateKey()
        {
            Assert.AreEqual(4, LineOf("coins=1\nruns=2\n\ncoins=3\n"));
        }

        [Test]
        public void Parse_ChecksumInOldVersions()
        {
            Assert.AreEqual(2, LineOf("coins=1\nchecksum=5\n"));
            Assert.AreEqual(3, LineOf("version=2\ncoins=1\nchecksum=5\n"));
        }

        [Test]
        public void Parse_ErrorMessageIsNotEmpty()
        {
            var e = Assert.Throws<SaveFormatException>(() => SaveDocument.Parse("oops\n"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(e.Message));
        }

        [Test]
        public void Strict_BadNumbersThrow()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("coins=abc\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("coins=-1\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("best=1.5\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("runs=\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("runs=99999999999\n"));
        }

        [Test]
        public void Strict_BadItemsThrow()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("items=sword:1\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("items=gem:x\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("items=gem:-2\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("items=gem\n"));
        }

        [Test]
        public void Strict_BadScoresThrow()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("scores=10,abc\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("scores=10,-5\n"));
        }

        [Test]
        public void Strict_StructureErrorsReachRead()
        {
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("coins=1\ncoins=2\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read("not a save file\n"));
            Assert.Throws<SaveFormatException>(() => SaveSerializer.Read(""));
        }

        [Test]
        public void Strict_GoodFileStillReads()
        {
            Profile p = SaveSerializer.Read("coins=3\nbest=50\nruns=2\nitems=gem:2, potion:0\nscores=50,7\n");
            Assert.AreEqual(3, p.Coins);
            Assert.AreEqual(50, p.BestScore);
            Assert.AreEqual(2, p.Stash(ItemType.Gem));
            Assert.AreEqual(0, p.Stash(ItemType.Potion));
            CollectionAssert.AreEqual(new[] { 50, 7 }, p.Scores.Scores);
        }

        [Test]
        public void Strict_MissingKeysDefault()
        {
            Profile p = SaveSerializer.Read("runs=4\n");
            Assert.AreEqual(4, p.RunsPlayed);
            Assert.AreEqual(0, p.Coins);
            Assert.AreEqual(0, p.Scores.Scores.Count);
        }
    }
}
