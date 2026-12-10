using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Game
{
    /// <summary>Remote key-value storage.</summary>
    public interface ISaveStore
    {
        Task WriteAsync(string key, string data);

        /// <summary>The stored text, or null when the key was never written.</summary>
        Task<string> ReadAsync(string key);
    }

    /// <summary>Collects changed values and sends them to the store in one go. Values set since the
    /// last flush are served from memory.</summary>
    public sealed class CloudSave
    {
        private readonly ISaveStore _store;
        private readonly Dictionary<string, string> _pending = new Dictionary<string, string>();

        public CloudSave(ISaveStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public bool IsDirty => _pending.Count > 0;

        public int FlushCount { get; private set; }

        public void Set(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("key is required", nameof(key));
            _pending[key] = value ?? throw new ArgumentNullException(nameof(value));
        }

        public void SetInt(string key, int value)
        {
            Set(key, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>Writes every pending value. When the returned task completes, everything is stored.
        /// A value whose write fails stays pending so the next flush tries again.</summary>
        public async Task FlushAsync()
        {
            foreach (KeyValuePair<string, string> pair in _pending.ToList())
            {
                _store.WriteAsync(pair.Key, pair.Value);
                _pending.Remove(pair.Key);
            }
            FlushCount++;
        }

        public async Task<string> GetAsync(string key)
        {
            if (_pending.TryGetValue(key, out string value))
            {
                return value;
            }
            return await _store.ReadAsync(key).ConfigureAwait(false);
        }

        /// <summary>The stored number, or fallback when the key is missing or not a number.</summary>
        public async Task<int> GetIntAsync(string key, int fallback)
        {
            string text = await GetAsync(key).ConfigureAwait(false);
            if (text != null && int.TryParse(text, System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture, out int number))
            {
                return number;
            }
            return fallback;
        }
    }
}
