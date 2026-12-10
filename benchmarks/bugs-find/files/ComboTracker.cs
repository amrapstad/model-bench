using System;
using System.Collections.Generic;

namespace Game
{
    /// <summary>Counts hits landed in quick succession. Each hit within WindowSeconds of the previous
    /// one raises the combo; a longer gap starts over. Damage is multiplied by 1 + 0.1 per combo step
    /// above 1, up to MaxMultiplier.</summary>
    public sealed class ComboTracker
    {
        private const float Epsilon = 0.0001f;
        private readonly List<float> _hitTimes = new List<float>();
        private readonly List<Action<int>> _milestoneListeners = new List<Action<int>>();

        public ComboTracker(float windowSeconds, float maxMultiplier)
        {
            if (windowSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(windowSeconds));
            if (maxMultiplier < 1f) throw new ArgumentOutOfRangeException(nameof(maxMultiplier));
            WindowSeconds = windowSeconds;
            MaxMultiplier = maxMultiplier;
        }

        public float WindowSeconds { get; }
        public float MaxMultiplier { get; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }

        /// <summary>Hit times (in seconds) of the current combo, oldest first.</summary>
        public IReadOnlyList<float> HitTimes => _hitTimes;

        /// <summary>Called with the combo count each time it reaches a multiple of 10.</summary>
        public void AddMilestoneListener(Action<int> listener)
        {
            if (listener == null) throw new ArgumentNullException(nameof(listener));
            _milestoneListeners.Add(listener);
        }

        public bool RemoveMilestoneListener(Action<int> listener)
        {
            return _milestoneListeners.Remove(listener);
        }

        public void RegisterHit(float time)
        {
            if (_hitTimes.Count > 0)
            {
                float last = _hitTimes[_hitTimes.Count - 1];
                if (time < last) throw new ArgumentException("hits must come in time order", nameof(time));
                if (time - last > WindowSeconds + Epsilon)
                {
                    Reset();
                }
            }
            _hitTimes.Add(time);
            Combo = _hitTimes.Count;
            BestCombo = Math.Max(BestCombo, Combo);
            if (Combo % 10 == 0)
            {
                foreach (Action<int> listener in _milestoneListeners.ToArray())
                {
                    listener(Combo);
                }
            }
        }

        /// <summary>Drops hits older than WindowSeconds before now. When the newest hit is too old the
        /// combo is over.</summary>
        public void Update(float now)
        {
            for (int i = _hitTimes.Count - 1; i >= 0; i--)
            {
                if (now - _hitTimes[i] > WindowSeconds + Epsilon)
                {
                    _hitTimes.RemoveAt(i);
                }
            }
            Combo = _hitTimes.Count;
        }

        public float Multiplier()
        {
            if (Combo <= 1)
            {
                return 1f;
            }
            return Math.Min(MaxMultiplier, 1f + 0.1f * (Combo - 1));
        }

        public bool IsAtMaxMultiplier()
        {
            return Math.Abs(Multiplier() - MaxMultiplier) < Epsilon;
        }

        /// <summary>Average gap between hits of the current combo in seconds, or 0 with fewer than two hits.</summary>
        public float AverageGap()
        {
            if (_hitTimes.Count < 2)
            {
                return 0f;
            }
            float span = _hitTimes[_hitTimes.Count - 1] - _hitTimes[0];
            return span / (_hitTimes.Count - 1);
        }

        public int ApplyTo(int damage)
        {
            return (int)Math.Floor(damage * Multiplier());
        }

        public void Reset()
        {
            _hitTimes.Clear();
            Combo = 0;
        }
    }
}
