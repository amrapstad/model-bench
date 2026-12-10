using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class EntityTests
    {
        [Test]
        public void TakeDamage_StopsAtZero()
        {
            var slime = new Enemy(EnemyKind.Slime);
            Assert.AreEqual(6, slime.TakeDamage(10));
            Assert.AreEqual(0, slime.Hp);
            Assert.IsFalse(slime.IsAlive);
        }

        [Test]
        public void Heal_StopsAtMax()
        {
            var player = new Player();
            player.TakeDamage(5);
            Assert.AreEqual(5, player.Heal(100));
            Assert.AreEqual(player.MaxHp, player.Hp);
        }

        [Test]
        public void Heal_DeadStayDead()
        {
            var bat = new Enemy(EnemyKind.Bat);
            bat.TakeDamage(100);
            Assert.AreEqual(0, bat.Heal(5));
            Assert.IsFalse(bat.IsAlive);
        }

        [Test]
        public void Player_LevelsUpAndHeals()
        {
            var player = new Player();
            player.TakeDamage(10);
            Assert.AreEqual(1, player.AddXp(25));
            Assert.AreEqual(2, player.Level);
            Assert.AreEqual(5, player.Xp);
            Assert.AreEqual(Player.StartHp + 5, player.MaxHp);
            Assert.AreEqual(player.MaxHp, player.Hp);
            Assert.AreEqual(Player.StartAttack + 1, player.Attack);
        }

        [Test]
        public void Player_SeveralLevelsAtOnce()
        {
            var player = new Player();
            Assert.AreEqual(2, player.AddXp(20 + 40));
            Assert.AreEqual(3, player.Level);
        }

        [Test]
        public void Player_CannotOverspend()
        {
            var player = new Player();
            player.AddCoins(5);
            Assert.IsFalse(player.TrySpendCoins(6));
            Assert.IsTrue(player.TrySpendCoins(5));
            Assert.AreEqual(0, player.Coins);
        }

        [Test]
        public void Enemy_UsesTemplate()
        {
            var golem = new Enemy(EnemyKind.Golem);
            Assert.AreEqual(24, golem.MaxHp);
            Assert.AreEqual(8, golem.CoinReward);
            Assert.IsFalse(golem.IsBoss);
            Assert.IsTrue(new Enemy(EnemyKind.Dragon).IsBoss);
        }

        [Test]
        public void EnemyKind_ParseIgnoresCase()
        {
            Assert.AreEqual(EnemyKind.Skeleton, EnemyStats.Parse(" SKELETON "));
            Assert.Throws<System.FormatException>(() => EnemyStats.Parse("orc"));
        }
    }
}
