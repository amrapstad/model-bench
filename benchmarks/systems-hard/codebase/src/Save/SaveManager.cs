using System;

namespace Game.Core
{
    /// <summary>Loads and saves the profile through an ISaveStorage.</summary>
    public sealed class SaveManager
    {
        public const string DefaultKey = "profile.sav";

        private readonly ISaveStorage _storage;

        public SaveManager(ISaveStorage storage, string key = DefaultKey)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            Key = key;
        }

        public string Key { get; }

        /// <summary>The saved profile, or a new one when nothing is saved yet.</summary>
        public Profile Load()
        {
            string text = _storage.Read(Key);
            return text == null ? new Profile() : SaveSerializer.Read(text);
        }

        public void Save(Profile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }
            _storage.Write(Key, SaveSerializer.Write(profile));
        }
    }
}
