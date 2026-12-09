namespace Game.Core
{
    public class Shop
    {
        public const int MaxCarryWeight = 30;

        // TODO: refuse purchases that would go over MaxCarryWeight once Inventory can report its weight.
        public bool Buy(Inventory inventory, Item item, int price, ref int coins)
        {
            if (coins < price) return false;
            coins -= price;
            inventory.Add(item, 1);
            return true;
        }
    }
}
