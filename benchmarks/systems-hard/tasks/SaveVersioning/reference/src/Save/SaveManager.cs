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

        /// <summary>The name of the backup kept when a file of the given old version is upgraded.</summary>
        public string BackupKey(int version)
        {
            return $"{Key}.v{version}.bak";
        }

        /// <summary>
        /// The saved profile, or a new one when nothing is saved yet. An older-version file is first
        /// copied to BackupKey(version) (unless that backup already exists), then rewritten in the
        /// current version.
        /// </summary>
        public Profile Load()
        {
            string text = _storage.Read(Key);
            if (text == null)
            {
                return new Profile();
            }
            SaveDocument doc = SaveDocument.Parse(text);
            Profile profile = SaveSerializer.Read(text);
            if (doc.Version < SaveSerializer.CurrentVersion)
            {
                if (!_storage.Exists(BackupKey(doc.Version)))
                {
                    _storage.Write(BackupKey(doc.Version), text);
                }
                Save(profile);
            }
            return profile;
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
