using System.Collections.Generic;

namespace Game.Core
{
    public class Inventory
    {
        readonly Dictionary<string, (Item item, int quantity)> slots = new Dictionary<string, (Item, int)>();

        public int Kinds => slots.Count;

        public void Add(Item item, int quantity)
        {
            if (slots.TryGetValue(item.Name, out var slot))
                slots[item.Name] = (slot.item, slot.quantity + quantity);
            else
                slots[item.Name] = (item, quantity);
        }

        public bool Remove(string name, int quantity)
        {
            if (!slots.TryGetValue(name, out var slot) || slot.quantity < quantity) return false;
            if (slot.quantity == quantity) slots.Remove(name);
            else slots[name] = (slot.item, slot.quantity - quantity);
            return true;
        }

        public int Count(string name) => slots.TryGetValue(name, out var slot) ? slot.quantity : 0;
    }
}
