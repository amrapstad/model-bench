using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class TowerTests
    {
        [Test]
        public void Default_HasSixFloorsAndBossOnTop()
        {
            Tower tower = TowerBuilder.Default();
            Assert.AreEqual(6, tower.Height);
            Assert.IsTrue(tower.Floor(6).IsBoss);
            Assert.IsFalse(tower.Floor(5).IsBoss);
        }

        [Test]
        public void FromText_ParsesEnemiesAndPickups()
        {
            Tower tower = TowerBuilder.FromText("# test\nslime, bat | coins 5, potion\n\n | gem\n");
            Assert.AreEqual(2, tower.Height);
            Floor first = tower.Floor(1);
            Assert.AreEqual(EnemyKind.Slime, first.Enemies[0].Kind);
            Assert.AreEqual(EnemyKind.Bat, first.Enemies[1].Kind);
            Assert.IsTrue(first.Pickups[0].IsCoins);
            Assert.AreEqual(5, first.Pickups[0].Amount);
            Assert.AreEqual(ItemType.Potion, first.Pickups[1].Item);
            Assert.IsTrue(tower.Floor(2).IsCleared);
        }

        [Test]
        public void FromText_BadLine_SaysWhere()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("slime | coins 2\norc |\n"));
            StringAssert.StartsWith("Line 2:", e.Message);
        }

        [Test]
        public void FromText_Empty_Throws()
        {
            Assert.Throws<FormatException>(() => TowerBuilder.FromText("# nothing\n"));
        }

        [Test]
        public void Tower_FloorOutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TowerBuilder.Default().Floor(7));
        }

        [Test]
        public void Tower_RejectsMisnumberedFloors()
        {
            var floors = new[] { new Floor(1, null, null), new Floor(3, null, null) };
            Assert.Throws<ArgumentException>(() => new Tower(floors));
        }

        [Test]
        public void Floor_TakePickupsEmptiesIt()
        {
            var floor = new Floor(1, null, new[] { Pickup.Coins(3) });
            Assert.AreEqual(1, floor.TakePickups().Count);
            Assert.AreEqual(0, floor.Pickups.Count);
        }
    }
}
