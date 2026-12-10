using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    /// <summary>
    /// Builds a hand-made tower from text. One line per floor, bottom first:
    /// <code>
    /// # comment
    /// slime, bat | coins 5, potion
    /// dragon | gem
    /// </code>
    /// Left of "|" are the enemies, right of it the pickups; either side may be empty.
    /// A floor with a dragon is a boss floor.
    /// </summary>
    public static class TowerBuilder
    {
        public const string DefaultLayout =
            "slime | coins 3\n" +
            "slime, bat | coins 4, potion\n" +
            "goblin, bat | coins 6\n" +
            "goblin, skeleton | coins 8, bomb\n" +
            "skeleton, skeleton | potion\n" +
            "dragon | gem\n";

        public static Tower Default()
        {
            return FromText(DefaultLayout);
        }

        public static Tower FromText(string layout)
        {
            if (layout == null)
            {
                throw new ArgumentNullException(nameof(layout));
            }
            var floors = new List<Floor>();
            string[] lines = layout.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }
                try
                {
                    floors.Add(ParseFloor(floors.Count + 1, line));
                }
                catch (FormatException e)
                {
                    throw new FormatException($"Line {i + 1}: {e.Message}", e);
                }
            }
            if (floors.Count == 0)
            {
                throw new FormatException("The layout has no floors");
            }
            return new Tower(floors);
        }

        private static Floor ParseFloor(int number, string line)
        {
            string[] halves = line.Split('|');
            if (halves.Length != 2)
            {
                throw new FormatException("expected exactly one '|' between enemies and pickups");
            }
            var enemies = Parts(halves[0]).Select(name => new Enemy(EnemyStats.Parse(name))).ToList();
            var pickups = Parts(halves[1]).Select(ParsePickup).ToList();
            return new Floor(number, enemies, pickups, enemies.Any(e => e.IsBoss));
        }

        private static IEnumerable<string> Parts(string text)
        {
            return text.Split(',').Select(p => p.Trim()).Where(p => p.Length > 0);
        }

        private static Pickup ParsePickup(string text)
        {
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words[0].Equals("coins", StringComparison.OrdinalIgnoreCase))
            {
                if (words.Length != 2 || !int.TryParse(words[1], out int amount) || amount < 1)
                {
                    throw new FormatException($"bad coins pickup '{text}'");
                }
                return Pickup.Coins(amount);
            }
            if (words.Length != 1)
            {
                throw new FormatException($"bad pickup '{text}'");
            }
            return Pickup.OfItem(Items.Parse(words[0]));
        }
    }
}
