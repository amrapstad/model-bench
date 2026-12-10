using System.Collections.Generic;

namespace Game.Core
{
    /// <summary>Where save files live. Keys are file names; values are the whole file text.</summary>
    public interface ISaveStorage
    {
        bool Exists(string key);

        /// <summary>The text stored under key, or null when there is none.</summary>
        string Read(string key);

        void Write(string key, string text);
    }

    /// <summary>Storage in memory, for tests and for running without a disk.</summary>
    public sealed class MemorySaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _files = new Dictionary<string, string>();

        public IReadOnlyCollection<string> Keys => _files.Keys;

        public bool Exists(string key)
        {
            return _files.ContainsKey(key);
        }

        public string Read(string key)
        {
            return _files.TryGetValue(key, out string text) ? text : null;
        }

        public void Write(string key, string text)
        {
            _files[key] = text;
        }
    }
}
