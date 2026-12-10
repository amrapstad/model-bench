using System;

namespace Game.Core
{
    /// <summary>
    /// Turn-based fights. Each round the player hits first; a hit deals attack minus defense,
    /// but always at least 1.
    /// </summary>
    public static class CombatResolver
    {
        public const int MaxRounds = 50;

        public static int Damage(int attack, int defense)
        {
            return Math.Max(1, attack - defense);
        }

        public static CombatLog Fight(Player player, Enemy enemy)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }
            if (enemy == null)
            {
                throw new ArgumentNullException(nameof(enemy));
            }
            var log = new CombatLog();
            while (player.IsAlive && enemy.IsAlive && log.Rounds < MaxRounds)
            {
                log.Rounds++;
                int dealt = enemy.TakeDamage(Damage(player.Attack, enemy.Defense));
                log.DamageDealt += dealt;
                log.Add($"You hit the {enemy.Name} for {dealt}.");
                if (!enemy.IsAlive)
                {
                    break;
                }
                int taken = player.TakeDamage(Damage(enemy.Attack, player.Defense));
                log.DamageTaken += taken;
                log.Add($"The {enemy.Name} hits you for {taken}.");
            }
            log.PlayerWon = player.IsAlive && !enemy.IsAlive;
            log.Stalemate = player.IsAlive && enemy.IsAlive;
            log.Add(log.PlayerWon ? $"The {enemy.Name} is defeated." :
                    log.Stalemate ? $"You and the {enemy.Name} are both exhausted." : "You fall.");
            return log;
        }

        /// <summary>A bomb deals fixed damage that ignores defense. Returns the damage dealt.</summary>
        public static int Bomb(Enemy enemy)
        {
            if (enemy == null)
            {
                throw new ArgumentNullException(nameof(enemy));
            }
            return enemy.TakeDamage(Items.BombDamage);
        }
    }
}
