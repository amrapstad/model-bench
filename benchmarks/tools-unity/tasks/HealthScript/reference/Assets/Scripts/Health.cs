using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    public int Current { get; private set; }
    public bool IsDead => Current == 0;
    public event Action Died;

    private void Awake()
    {
        ResetHealth();
    }

    public void ResetHealth()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (IsDead) return;
        Current = Math.Max(0, Current - amount);
        if (Current == 0) Died?.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (IsDead) return;
        Current = Math.Min(maxHealth, Current + amount);
    }
}
