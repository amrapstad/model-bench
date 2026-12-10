using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class GeneratorTests
    {
        [Test]
        public void DifficultyRules_BossEveryFifthFloor()
        {
            Assert.IsTrue(DifficultyRules.Normal.IsBossFloor(5));
            Assert.IsFalse(DifficultyRules.Normal.IsBossFloor(4));
        }

        [Test]
        public void TowerGenerator_IsDeterministic()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            Floor a = gen.GenerateFloor(3, 4);
            Floor b = gen.GenerateFloor(3, 4);
            Assert.AreEqual(a.Enemies.Count, b.Enemies.Count);
            for (int i = 0; i < a.Enemies.Count; i++) Assert.AreEqual(a.Enemies[i].Kind, b.Enemies[i].Kind);
        }

        [Test]
        public void TowerGenerator_BossFloorHasGem()
        {
            Floor f = new TowerGenerator(DifficultyRules.Hard).GenerateFloor(1, 4);
            Assert.AreEqual(ItemType.Gem, f.Pickups[0].Item);
        }
    }
}
