using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>Where saved data lives. Keys are names; values are whole texts.</summary>
    public interface IStorage
    {
        /// <summary>The text stored under key, or null when there is none.</summary>
        string Read(string key);

        void Write(string key, string text);
    }

    /// <summary>Storage in memory, for tests.</summary>
    public sealed class MemoryStorage : IStorage
    {
        private readonly Dictionary<string, string> _data = new Dictionary<string, string>();

        public string Read(string key)
        {
            return _data.TryGetValue(key, out string text) ? text : null;
        }

        public void Write(string key, string text)
        {
            _data[key] = text;
        }
    }
}
