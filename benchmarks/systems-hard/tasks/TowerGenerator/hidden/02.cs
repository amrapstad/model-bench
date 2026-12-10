using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class GeneratorHidden
    {
        private static string Kinds(Floor f)
        {
            return string.Join(",", f.Enemies.Select(e => e.Kind));
        }

        [Test]
        public void Generate_MakesRequestedFloors()
        {
            Tower t = new TowerGenerator(DifficultyRules.Normal).Generate(42, 12);
            Assert.AreEqual(12, t.Height);
            for (int n = 1; n <= 12; n++)
            {
                Assert.AreEqual(n, t.Floor(n).Number);
                Assert.AreEqual(DifficultyRules.Normal.EnemyCount(n), t.Floor(n).Enemies.Count, $"floor {n}");
                Assert.AreEqual(DifficultyRules.Normal.IsBossFloor(n), t.Floor(n).IsBoss, $"floor {n}");
            }
        }

        [Test]
        public void Generate_OnlyAllowedEnemies()
        {
            foreach (var rules in new[] { DifficultyRules.Normal, DifficultyRules.Hard })
            {
                var gen = new TowerGenerator(rules);
                for (int seed = 0; seed < 20; seed++)
                {
                    Tower t = gen.Generate(seed, 25);
                    foreach (Floor f in t.Floors)
                    {
                        var allowed = rules.AllowedEnemies(f.Number);
                        Assert.IsTrue(f.Enemies.All(e => allowed.Contains(e.Kind)), $"{rules.Name} seed {seed} floor {f.Number}");
                    }
                }
            }
        }

        [Test]
        public void Generate_EveryAllowedKindAppears()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            var seen = new HashSet<EnemyKind>();
            for (int seed = 1; seed <= 50; seed++)
            {
                foreach (Enemy e in gen.GenerateFloor(seed, 12).Enemies) seen.Add(e.Kind);
            }
            CollectionAssert.AreEquivalent(new[] { EnemyKind.Bat, EnemyKind.Goblin, EnemyKind.Skeleton, EnemyKind.Golem }, seen);
        }

        [Test]
        public void Seed_SameSeedSameTower()
        {
            Tower a = new TowerGenerator(DifficultyRules.Hard).Generate(1234, 30);
            Tower b = new TowerGenerator(DifficultyRules.Hard).Generate(1234, 30);
            for (int n = 1; n <= 30; n++) Assert.AreEqual(Kinds(a.Floor(n)), Kinds(b.Floor(n)), $"floor {n}");
        }

        [Test]
        public void Seed_FloorDoesNotDependOnTowerSize()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            Tower small = gen.Generate(7, 4);
            gen.Generate(99, 50);
            Tower big = gen.Generate(7, 40);
            for (int n = 1; n <= 4; n++) Assert.AreEqual(Kinds(small.Floor(n)), Kinds(big.Floor(n)));
            Assert.AreEqual(Kinds(big.Floor(33)), Kinds(gen.GenerateFloor(7, 33)));
        }

        [Test]
        public void Seed_DifferentSeedsDiffer()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            Tower a = gen.Generate(1, 20);
            Tower b = gen.Generate(2, 20);
            Assert.IsFalse(Enumerable.Range(1, 20).All(n => Kinds(a.Floor(n)) == Kinds(b.Floor(n))));
        }

        [Test]
        public void Seed_NegativeAndLargeSeedsWork()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            Assert.AreEqual(10, gen.Generate(-5, 10).Height);
            Assert.AreEqual(10, gen.Generate(int.MaxValue, 10).Height);
            Assert.AreEqual(Kinds(gen.GenerateFloor(int.MinValue, 3)), Kinds(gen.GenerateFloor(int.MinValue, 3)));
        }

        [Test]
        public void Generate_NewObjectsEachTime()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            Floor a = gen.GenerateFloor(5, 1);
            Floor b = gen.GenerateFloor(5, 1);
            a.Enemies[0].TakeDamage(100);
            Assert.IsTrue(b.Enemies[0].IsAlive);
        }

        [Test]
        public void Generate_BadArgumentsThrow()
        {
            Assert.Throws<ArgumentNullException>(() => new TowerGenerator(null));
            var gen = new TowerGenerator(DifficultyRules.Hard);
            Assert.AreSame(DifficultyRules.Hard, gen.Rules);
            Assert.Throws<ArgumentOutOfRangeException>(() => gen.Generate(1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => gen.Generate(1, 101));
            Assert.Throws<ArgumentOutOfRangeException>(() => gen.GenerateFloor(1, 0));
            Assert.AreEqual(100, gen.Generate(1, 100).Height);
        }
    }
}
