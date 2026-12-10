using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BagTests
    {
        [Test]
        public void Add_CapsAtMax()
        {
            var bag = new Bag();
            Assert.AreEqual(Bag.MaxPerType, bag.Add(ItemType.Potion, 20));
            Assert.AreEqual(0, bag.Add(ItemType.Potion));
            Assert.AreEqual(Bag.MaxPerType, bag.Count(ItemType.Potion));
        }

        [Test]
        public void Remove_NotEnough_ChangesNothing()
        {
            var bag = new Bag();
            bag.Add(ItemType.Bomb, 2);
            Assert.IsFalse(bag.Remove(ItemType.Bomb, 3));
            Assert.AreEqual(2, bag.Count(ItemType.Bomb));
            Assert.IsTrue(bag.Remove(ItemType.Bomb, 2));
            Assert.AreEqual(0, bag.Count(ItemType.Bomb));
        }

        [Test]
        public void All_InTypeOrder()
        {
            var bag = new Bag();
            bag.Add(ItemType.Gem);
            bag.Add(ItemType.Potion, 2);
            var all = bag.All();
            Assert.AreEqual(ItemType.Potion, all[0].Key);
            Assert.AreEqual(ItemType.Gem, all[1].Key);
            Assert.AreEqual("potion x2, gem x1", bag.ToString());
        }

        [Test]
        public void Items_ParseAndName()
        {
            Assert.AreEqual(ItemType.Gem, Items.Parse(" Gem"));
            Assert.AreEqual("bomb", Items.Name(ItemType.Bomb));
            Assert.IsFalse(Items.TryParse("sword", out _));
        }
    }
}
