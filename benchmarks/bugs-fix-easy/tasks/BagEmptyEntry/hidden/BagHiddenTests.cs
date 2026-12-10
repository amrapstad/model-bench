using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BagHiddenTests
    {
        [Test]
        public void BagFix_AllSkipsUsedUpTypes()
        {
            var bag = new Bag();
            bag.Add(ItemType.Bomb, 3);
            bag.Add(ItemType.Key);
            bag.Remove(ItemType.Bomb, 3);
            var all = bag.All();
            Assert.AreEqual(1, all.Count);
            Assert.AreEqual(ItemType.Key, all[0].Key);
        }

        [Test]
        public void BagFix_EmptyAgainAfterUsingEverything()
        {
            var bag = new Bag();
            bag.Add(ItemType.Potion);
            bag.Remove(ItemType.Potion);
            Assert.AreEqual("empty", bag.ToString());
            Assert.AreEqual(0, bag.All().Count);
        }

        [Test]
        public void BagFix_PartialRemoveKeepsTheRest()
        {
            var bag = new Bag();
            bag.Add(ItemType.Potion, 3);
            bag.Remove(ItemType.Potion, 2);
            Assert.AreEqual("potion x1", bag.ToString());
        }

        [Test]
        public void BagFix_RunPotionLeavesBagEmpty()
        {
            var player = new Player();
            player.Bag.Add(ItemType.Potion);
            player.TakeDamage(10);
            var run = new RunLoop(new RunState(player, TowerBuilder.FromText("slime |\n")));
            run.Execute("potion");
            Assert.AreEqual("empty", player.Bag.ToString());
            Assert.IsFalse(player.Bag.All().Any());
        }
    }
}
