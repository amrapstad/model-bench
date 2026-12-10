using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Hidden
{
    public class PickupsHidden
    {
        private static string Describe(Floor f)
        {
            return string.Join(",", f.Enemies.Select(e => e.Kind)) + "|" + string.Join(",", f.Pickups.Select(p => p.ToString()));
        }

        [Test]
        public void Pickups_BossFloorHasOnlyGem()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            for (int seed = 0; seed < 30; seed++)
            {
                Floor f = gen.GenerateFloor(seed, 10);
                Assert.AreEqual(1, f.Pickups.Count);
                Assert.IsFalse(f.Pickups[0].IsCoins);
                Assert.AreEqual(ItemType.Gem, f.Pickups[0].Item);
            }
        }

        [Test]
        public void Pickups_CoinsFirstAndInRange()
        {
            var gen = new TowerGenerator(DifficultyRules.Hard);
            for (int seed = 0; seed < 30; seed++)
            {
                foreach (Floor f in gen.Generate(seed, 30).Floors.Where(f => !f.IsBoss))
                {
                    Assert.IsTrue(f.Pickups[0].IsCoins, $"floor {f.Number}");
                    Assert.That(f.Pickups[0].Amount, Is.InRange(f.Number, 3 * f.Number), $"floor {f.Number}");
                    Assert.AreEqual(1, f.Pickups.Count(p => p.IsCoins));
                }
            }
        }

        [Test]
        public void Pickups_CoinAmountsVary()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            var amounts = Enumerable.Range(0, 60).Select(s => gen.GenerateFloor(s, 6).Pickups[0].Amount).Distinct().ToList();
            Assert.Greater(amounts.Count, 6);
            Assert.Contains(6, Enumerable.Range(0, 400).Select(s => gen.GenerateFloor(s, 6).Pickups[0].Amount).ToList());
            Assert.Contains(18, Enumerable.Range(0, 400).Select(s => gen.GenerateFloor(s, 6).Pickups[0].Amount).ToList());
        }

        [Test]
        public void Pickups_PotionBeforeEveryBoss()
        {
            foreach (var rules in new[] { DifficultyRules.Normal, DifficultyRules.Hard })
            {
                var gen = new TowerGenerator(rules);
                for (int seed = 0; seed < 30; seed++)
                {
                    for (int n = rules.BossEvery - 1; n < 40; n += rules.BossEvery)
                    {
                        Floor f = gen.GenerateFloor(seed, n);
                        Assert.AreEqual(1, f.Pickups.Count(p => !p.IsCoins && p.Item == ItemType.Potion), $"{rules.Name} floor {n}");
                    }
                }
            }
        }

        [Test]
        public void Pickups_PotionsSometimesElsewhere()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            int with = 0, total = 0;
            for (int seed = 0; seed < 100; seed++)
            {
                foreach (int n in new[] { 1, 2, 3, 6, 7, 8 })
                {
                    total++;
                    if (gen.GenerateFloor(seed, n).Pickups.Any(p => !p.IsCoins && p.Item == ItemType.Potion)) with++;
                }
            }
            Assert.That(with, Is.InRange(total * 15 / 100, total * 45 / 100));
        }

        [Test]
        public void Pickups_BombsFromFloorThree()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            int bombs = 0, total = 0;
            for (int seed = 0; seed < 100; seed++)
            {
                Assert.IsFalse(gen.GenerateFloor(seed, 1).Pickups.Any(p => !p.IsCoins && p.Item == ItemType.Bomb));
                Assert.IsFalse(gen.GenerateFloor(seed, 2).Pickups.Any(p => !p.IsCoins && p.Item == ItemType.Bomb));
                foreach (int n in new[] { 3, 6, 7, 8, 11 })
                {
                    total++;
                    if (gen.GenerateFloor(seed, n).Pickups.Any(p => !p.IsCoins && p.Item == ItemType.Bomb)) bombs++;
                }
            }
            Assert.That(bombs, Is.InRange(total * 8 / 100, total * 35 / 100));
        }

        [Test]
        public void Pickups_OrderCoinsPotionBomb()
        {
            var gen = new TowerGenerator(DifficultyRules.Normal);
            for (int seed = 0; seed < 100; seed++)
            {
                Floor f = gen.GenerateFloor(seed, 7);
                var names = f.Pickups.Select(p => p.ToString()).ToList();
                Assert.That(names.Count, Is.InRange(1, 3));
                var order = names.Select(n => n.StartsWith("coins") ? 0 : n == "potion" ? 1 : n == "bomb" ? 2 : 9).ToList();
                CollectionAssert.IsOrdered(order);
                Assert.IsFalse(order.Contains(9));
                Assert.AreEqual(order.Count, order.Distinct().Count());
            }
        }

        [Test]
        public void Pickups_AreDeterministic()
        {
            var gen = new TowerGenerator(DifficultyRules.Hard);
            Tower a = gen.Generate(77, 25);
            Tower b = new TowerGenerator(DifficultyRules.Hard).Generate(77, 12);
            for (int n = 1; n <= 12; n++) Assert.AreEqual(Describe(a.Floor(n)), Describe(b.Floor(n)));
        }
    }
}
