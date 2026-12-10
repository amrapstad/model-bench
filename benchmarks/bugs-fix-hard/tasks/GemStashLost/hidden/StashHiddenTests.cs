using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class StashHiddenTests
    {
        private static GameSession SessionWithStash(MemorySaveStorage storage, int gems)
        {
            var profile = new Profile();
            profile.SetStash(ItemType.Gem, gems);
            new SaveManager(storage).Save(profile);
            return new GameSession(new SaveManager(storage));
        }

        private static void PlayOneFloor(GameSession session, string layout)
        {
            RunLoop run = session.StartRun(TowerBuilder.FromText(layout));
            run.Execute("fight");
            run.Execute("pick");
            run.Execute("climb");
            session.FinishRun();
        }

        [Test]
        public void StashFix_GemsAddToSavedStash()
        {
            var storage = new MemorySaveStorage();
            GameSession session = SessionWithStash(storage, 4);
            PlayOneFloor(session, "slime | gem\n");
            Assert.AreEqual(5, session.Profile.Stash(ItemType.Gem));
            Assert.AreEqual(5, new SaveManager(storage).Load().Stash(ItemType.Gem));
        }

        [Test]
        public void StashFix_TwoRunsInOneSessionAddUp()
        {
            var storage = new MemorySaveStorage();
            var session = new GameSession(new SaveManager(storage));
            PlayOneFloor(session, "slime | gem\n");
            PlayOneFloor(session, "bat | gem\n");
            Assert.AreEqual(2, new SaveManager(storage).Load().Stash(ItemType.Gem));
        }

        [Test]
        public void StashFix_RunWithoutGemsKeepsStash()
        {
            var storage = new MemorySaveStorage();
            GameSession session = SessionWithStash(storage, 3);
            PlayOneFloor(session, "slime | coins 2\n");
            Assert.AreEqual(3, new SaveManager(storage).Load().Stash(ItemType.Gem));
        }
    }
}
