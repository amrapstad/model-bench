using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BagRegressionTests
    {
        [Test]
        public void RemovingAllOfATypeDropsItFromAll()
        {
            var bag = new Bag();
            bag.Add(ItemType.Potion);
            bag.Remove(ItemType.Potion);
            Assert.AreEqual(0, bag.All().Count);
            Assert.AreEqual("empty", bag.ToString());
        }
    }
}
