using System;
using System.Collections.Generic;

namespace Game.Core
{
    public class CooldownScheduler
    {
        // Typical mistake: only fired uses move time forward, so a blocked press is forgotten.
        readonly double global;
        double globalReady;
        double lastTime = double.NegativeInfinity;
        readonly Dictionary<string, (double cooldown, double ready)> abilities = new Dictionary<string, (double, double)>();

        public CooldownScheduler(double globalCooldown)
        {
            if (globalCooldown < 0) throw new ArgumentOutOfRangeException(nameof(globalCooldown));
            global = globalCooldown;
        }

        public void AddAbility(string name, double cooldown)
        {
            if (cooldown < 0) throw new ArgumentOutOfRangeException(nameof(cooldown));
            if (abilities.ContainsKey(name)) throw new ArgumentException($"{name} already exists");
            abilities[name] = (cooldown, 0);
        }

        public bool TryUse(string name, double time)
        {
            if (!abilities.TryGetValue(name, out var a)) throw new KeyNotFoundException(name);
            if (time < lastTime) throw new ArgumentException("time went backwards");
            if (time < a.ready || time < globalReady) return false;
            lastTime = time;
            abilities[name] = (a.cooldown, time + a.cooldown);
            globalReady = time + global;
            return true;
        }

        public double ReadyAt(string name)
        {
            if (!abilities.TryGetValue(name, out var a)) throw new KeyNotFoundException(name);
            return Math.Max(a.ready, globalReady);
        }
    }
}
