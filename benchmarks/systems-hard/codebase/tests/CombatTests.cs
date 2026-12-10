using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class CombatTests
    {
        [Test]
        public void Damage_IsAtLeastOne()
        {
            Assert.AreEqual(3, CombatResolver.Damage(5, 2));
            Assert.AreEqual(1, CombatResolver.Damage(2, 9));
        }

        [Test]
        public void Fight_PlayerBeatsSlime()
        {
            var player = new Player();
            var slime = new Enemy(EnemyKind.Slime);
            CombatLog log = CombatResolver.Fight(player, slime);
            Assert.IsTrue(log.PlayerWon);
            Assert.AreEqual(2, log.Rounds);          // 5 + 5 damage against 6 HP
            Assert.AreEqual(6, log.DamageDealt);
            Assert.AreEqual(1, log.DamageTaken);     // the slime hits once for 2 - 2 -> 1
            Assert.AreEqual(Player.StartHp - 1, player.Hp);
        }

        [Test]
        public void Fight_DragonBeatsNewPlayer()
        {
            var player = new Player();
            CombatLog log = CombatResolver.Fight(player, new Enemy(EnemyKind.Dragon));
            Assert.IsFalse(log.PlayerWon);
            Assert.IsFalse(player.IsAlive);
        }

        [Test]
        public void Bomb_IgnoresDefense()
        {
            var golem = new Enemy(EnemyKind.Golem);
            Assert.AreEqual(Items.BombDamage, CombatResolver.Bomb(golem));
            Assert.AreEqual(24 - Items.BombDamage, golem.Hp);
        }
    }
}
