using System;

namespace Game
{
    public sealed class Health
    {
        public Health(int max)
        {
            if (max < 1) throw new ArgumentOutOfRangeException(nameof(max));
            Max = max;
            Current = max;
        }

        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDead => Current == 0;

        /// <summary>Raised with (current, max) after every change.</summary>
        public event Action<int, int> Changed;

        /// <summary>Raised once, when Current reaches 0.</summary>
        public event Action Died;

        public void Damage(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || amount == 0)
            {
                return;
            }
            Current = Math.Max(0, Current - amount);
            Changed?.Invoke(Current, Max);
            if (Current == 0)
            {
                Died?.Invoke();
            }
        }

        public void Heal(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || amount == 0 || Current == Max)
            {
                return;
            }
            Current = Math.Min(Max, Current + amount);
            Changed?.Invoke(Current, Max);
        }
    }

    /// <summary>What a health bar draws on.</summary>
    public interface IBarView
    {
        void SetFill(float fraction);
        void SetText(string text);
        void ShowDeath();
    }

    /// <summary>Keeps a bar view in step with a Health. Dispose it when the bar is removed from the
    /// screen (for example when an enemy's bar is hidden); after that the view must not be touched.</summary>
    public sealed class HealthBar : IDisposable
    {
        private readonly Health _health;
        private readonly IBarView _view;
        private bool _disposed;

        public HealthBar(Health health, IBarView view)
        {
            _health = health ?? throw new ArgumentNullException(nameof(health));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _health.Changed += OnChanged;
            _health.Died += OnDied;
            OnChanged(_health.Current, _health.Max);
        }

        /// <summary>Text shown when health is at or below this fraction is drawn as "LOW".</summary>
        public float LowThreshold { get; set; } = 0.25f;

        private void OnChanged(int current, int max)
        {
            float fraction = (float)current / max;
            _view.SetFill(fraction);
            _view.SetText(fraction <= LowThreshold ? $"LOW {current}/{max}" : $"{current}/{max}");
        }

        private void OnDied()
        {
            _view.ShowDeath();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _health.Died -= OnDied;
            _disposed = true;
        }
    }
}
