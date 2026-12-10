using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class GemStashRegressionTests
    {
        [Test]
        public void FinishedRunAddsGemsToExistingStash()
        {
            var storage = new MemorySaveStorage();
            var profile = new Profile();
            profile.SetStash(ItemType.Gem, 4);
            new SaveManager(storage).Save(profile);
            var session = new GameSession(new SaveManager(storage));
            RunLoop run = session.StartRun(TowerBuilder.FromText(" | gem\n"));
            run.Execute("pick");
            run.Execute("climb");
            session.FinishRun();
            Assert.AreEqual(5, session.Profile.Stash(ItemType.Gem));
        }
    }
}
