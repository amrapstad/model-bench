using System.Linq;
using System.Text;

namespace Game.Core
{
    /// <summary>Text descriptions for the player.</summary>
    public static class Renderer
    {
        /// <summary>
        /// Describes the current floor, one fact per line:
        /// "Floor 2 of 6", "Enemies: Slime (6/6 HP), Bat (4/4 HP)" or "Enemies: none",
        /// "Pickups: coins 4, potion" or "Pickups: none", "You: 30/30 HP, level 1, 0 coins",
        /// "Bag: potion x1". A boss floor adds "Boss floor!" after the first line.
        /// </summary>
        public static string Describe(RunState state)
        {
            Floor floor = state.CurrentFloor;
            var sb = new StringBuilder();
            sb.Append($"Floor {floor.Number} of {state.Tower.Height}\n");
            if (floor.IsBoss)
            {
                sb.Append("Boss floor!\n");
            }
            var enemies = floor.AliveEnemies.Select(e => e.ToString()).ToList();
            sb.Append("Enemies: ").Append(enemies.Count == 0 ? "none" : string.Join(", ", enemies)).Append('\n');
            var pickups = floor.Pickups.Select(p => p.ToString()).ToList();
            sb.Append("Pickups: ").Append(pickups.Count == 0 ? "none" : string.Join(", ", pickups)).Append('\n');
            Player p = state.Player;
            sb.Append($"You: {p.Hp}/{p.MaxHp} HP, level {p.Level}, {p.Coins} coins\n");
            sb.Append($"Bag: {p.Bag}");
            if (state.Seed.HasValue)
            {
                sb.Append($"\nSeed: {state.Seed.Value} ({state.Rules.Name})");
            }
            return sb.ToString();
        }
    }
}
