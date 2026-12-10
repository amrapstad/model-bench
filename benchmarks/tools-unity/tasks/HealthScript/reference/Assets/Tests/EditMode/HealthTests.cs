using NUnit.Framework;
using UnityEngine;

public class HealthTests
{
    private static Health Make(int max)
    {
        var h = new GameObject("h").AddComponent<Health>();
        h.maxHealth = max;
        h.ResetHealth();
        return h;
    }

    [Test]
    public void StartsFull() => Assert.AreEqual(30, Make(30).Current);

    [Test]
    public void DamageLowersHealth()
    {
        var h = Make(30);
        h.TakeDamage(12);
        Assert.AreEqual(18, h.Current);
    }

    [Test]
    public void DiesAtZero()
    {
        var h = Make(3);
        bool died = false;
        h.Died += () => died = true;
        h.TakeDamage(3);
        Assert.IsTrue(died && h.IsDead);
    }
}
