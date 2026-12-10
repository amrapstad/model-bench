using System;
using System.Collections.Generic;
using System.Text;

namespace Game.Core
{
    /// <summary>Format: first line "coins=N", then one line per slot: "id*quantity" or "-" for empty.</summary>
    public static class ShopSave
    {
        public const string Key = "shop";

        public static void Save(IStorage storage, Wallet wallet, Inventory inventory)
        {
            var sb = new StringBuilder();
            sb.Append("coins=").Append(wallet.Coins).Append('\n');
            for (int i = 0; i < inventory.SlotCount; i++)
            {
                string id = inventory.SlotItem(i);
                sb.Append(id == null ? "-" : $"{inventory.SlotQuantity(i)}*{id}").Append('\n');
            }
            storage.Write(Key, sb.ToString());
        }

        public static bool Load(IStorage storage, Wallet wallet, Inventory inventory)
        {
            string text = storage.Read(Key);
            if (text == null) return false;
            string[] lines = text.Split('\n');
            wallet.Set(int.Parse(lines[0].Substring("coins=".Length)));
            inventory.Clear();
            for (int i = 1; i < lines.Length && i - 1 < inventory.SlotCount; i++)
            {
                string line = lines[i];
                if (line.Length == 0 || line == "-") continue;
                int star = line.IndexOf('*');
                int quantity = int.Parse(line.Substring(0, star));
                string id = line.Substring(star + 1);
                if (inventory.Catalog.Contains(id)) inventory.SetSlot(i - 1, id, quantity);
            }
            return true;
        }
    }
}
