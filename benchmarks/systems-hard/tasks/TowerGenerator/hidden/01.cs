using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class DifficultyHidden
    {
        [Test]
        public void Rules_InstancesAndNames()
        {
            Assert.AreSame(DifficultyRules.Normal, DifficultyRules.Normal);
            Assert.AreEqual("normal", DifficultyRules.Normal.Name);
            Assert.AreEqual("hard", DifficultyRules.Hard.Name);
            Assert.AreEqual(5, DifficultyRules.Normal.BossEvery);
            Assert.AreEqual(4, DifficultyRules.Hard.BossEvery);
            Assert.AreEqual(1.0, DifficultyRules.Normal.ScoreMultiplier);
            Assert.AreEqual(1.5, DifficultyRules.Hard.ScoreMultiplier);
        }

        [Test]
        public void Boss_FloorsAreMultiples()
        {
            var normal = Enumerable.Range(1, 20).Where(DifficultyRules.Normal.IsBossFloor).ToArray();
            var hard = Enumerable.Range(1, 20).Where(DifficultyRules.Hard.IsBossFloor).ToArray();
            CollectionAssert.AreEqual(new[] { 5, 10, 15, 20 }, normal);
            CollectionAssert.AreEqual(new[] { 4, 8, 12, 16, 20 }, hard);
        }

        [Test]
        public void Count_Normal()
        {
            var r = DifficultyRules.Normal;
            CollectionAssert.AreEqual(new[] { 1, 2, 2, 3, 1, 4, 4, 5, 5, 1, 6, 6, 6, 6, 1, 6 },
                Enumerable.Range(1, 16).Select(r.EnemyCount).ToArray());
        }

        [Test]
        public void Count_Hard()
        {
            var r = DifficultyRules.Hard;
            CollectionAssert.AreEqual(new[] { 2, 3, 3, 1, 4, 5, 5, 1, 6, 7, 7, 1, 8, 8, 8, 1, 8 },
                Enumerable.Range(1, 17).Select(r.EnemyCount).ToArray());
        }

        [Test]
        public void Allowed_NormalEarlyFloors()
        {
            var r = DifficultyRules.Normal;
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat }, r.AllowedEnemies(1));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat }, r.AllowedEnemies(2));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin }, r.AllowedEnemies(3));
        }

        [Test]
        public void Allowed_NormalLateFloors()
        {
            var r = DifficultyRules.Normal;
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton }, r.AllowedEnemies(6));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton }, r.AllowedEnemies(9));
            CollectionAssert.AreEqual(new[] { EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton, EnemyKind.Golem }, r.AllowedEnemies(11));
            CollectionAssert.AreEqual(new[] { EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton, EnemyKind.Golem }, r.AllowedEnemies(99));
        }

        [Test]
        public void Allowed_Hard()
        {
            var r = DifficultyRules.Hard;
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat }, r.AllowedEnemies(1));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin }, r.AllowedEnemies(2));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton }, r.AllowedEnemies(5));
            CollectionAssert.AreEqual(new[] { EnemyKind.Slime, EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton }, r.AllowedEnemies(7));
            CollectionAssert.AreEqual(new[] { EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton, EnemyKind.Golem }, r.AllowedEnemies(9));
        }

        [Test]
        public void Allowed_BossFloorsOnlyDragon()
        {
            CollectionAssert.AreEqual(new[] { EnemyKind.Dragon }, DifficultyRules.Normal.AllowedEnemies(10));
            CollectionAssert.AreEqual(new[] { EnemyKind.Dragon }, DifficultyRules.Hard.AllowedEnemies(4));
            Assert.IsFalse(DifficultyRules.Normal.AllowedEnemies(9).Contains(EnemyKind.Dragon));
        }

        [Test]
        public void Rules_FloorBelowOneThrows()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => DifficultyRules.Normal.IsBossFloor(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => DifficultyRules.Normal.EnemyCount(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => DifficultyRules.Hard.AllowedEnemies(0));
        }
    }
}
