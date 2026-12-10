using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class BagReportTests
    {
        [Test]
        public void Bag_UsingTheLastPotionsLeavesNoEntry()
        {
            var bag = new Bag();
            bag.Add(ItemType.Potion, 2);
            bag.Add(ItemType.Gem);
            Assert.IsTrue(bag.Remove(ItemType.Potion, 2));
            Assert.AreEqual("gem x1", bag.ToString());
        }
    }
}
