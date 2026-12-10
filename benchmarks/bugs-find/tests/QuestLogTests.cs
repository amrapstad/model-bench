using System;
using System.Linq;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class QuestLogTests
    {
        [Test]
        public void ProgressCompletesAtTarget()
        {
            var log = new QuestLog();
            int done = 0;
            log.Completed += q => done++;
            log.Add(new Quest("rats", "Kill rats", 3, 10));
            Assert.IsTrue(log.AddProgress("rats", 2));
            Assert.AreEqual(66, log.Find("rats").PercentDone);
            Assert.IsTrue(log.AddProgress("rats", 5));
            Assert.AreEqual(QuestState.Completed, log.Find("rats").State);
            Assert.AreEqual(3, log.Find("rats").Progress);
            Assert.AreEqual(1, done);
            Assert.IsFalse(log.AddProgress("rats", 1));
        }

        [Test]
        public void UnknownAndNullIds()
        {
            var log = new QuestLog();
            Assert.IsNull(log.Find(null));
            Assert.IsFalse(log.AddProgress("nope", 1));
            Assert.IsFalse(log.Fail(null));
        }

        [Test]
        public void ClearFinishedAndRewards()
        {
            var log = new QuestLog();
            log.Add(new Quest("a", null, 1, 5));
            log.Add(new Quest("b", null, 1, 7));
            log.Add(new Quest("c", null, 2, 9));
            log.AddProgress("a", 1);
            log.AddProgress("b", 1);
            log.AddProgress("c", 1);
            Assert.AreEqual(12, log.TotalReward());
            log.Fail("c");
            Assert.AreEqual(3, log.ClearFinished());
            Assert.AreEqual(0, log.Count);
        }

        [Test]
        public void ActiveOrder()
        {
            var log = new QuestLog();
            log.Add(new Quest("x", null, 4, 0));
            log.Add(new Quest("y", null, 2, 0));
            log.Add(new Quest("w", null, 4, 0));
            log.AddProgress("y", 1);
            log.AddProgress("x", 2);
            log.AddProgress("w", 2);
            CollectionAssert.AreEqual(new[] { "w", "x", "y" }, log.ActiveByProgress().Select(q => q.Id).ToArray());
        }
    }
}
