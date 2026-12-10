using System;

namespace Game.Core
{
    public enum ItemType
    {
        Potion,
        Bomb,
        Key,
        Gem,
    }

    public static class Items
    {
        public const int PotionHeal = 15;
        public const int BombDamage = 15;

        /// <summary>The lower-case name used in text: "potion", "bomb", "key", "gem".</summary>
        public static string Name(ItemType type)
        {
            return type.ToString().ToLowerInvariant();
        }

        /// <summary>Parses an item name, ignoring case and surrounding spaces.</summary>
        public static ItemType Parse(string name)
        {
            if (TryParse(name, out ItemType type))
            {
                return type;
            }
            throw new FormatException($"Unknown item '{name}'");
        }

        public static bool TryParse(string name, out ItemType type)
        {
            type = default;
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            foreach (ItemType t in Enum.GetValues(typeof(ItemType)))
            {
                if (string.Equals(Name(t), name.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    type = t;
                    return true;
                }
            }
            return false;
        }
    }
}
