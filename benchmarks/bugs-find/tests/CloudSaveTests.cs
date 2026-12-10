using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game;
using NUnit.Framework;

namespace Game.Tests
{
    public class CloudSaveTests
    {
        private sealed class SlowStore : ISaveStore
        {
            public readonly Dictionary<string, string> Data = new Dictionary<string, string>();
            public bool Fail;

            public async Task WriteAsync(string key, string data)
            {
                await Task.Delay(30);
                if (Fail)
                {
                    throw new InvalidOperationException("offline");
                }
                Data[key] = data;
            }

            public async Task<string> ReadAsync(string key)
            {
                await Task.Delay(1);
                return Data.TryGetValue(key, out string v) ? v : null;
            }
        }

        [Test]
        public async Task Flush_StoresEverythingBeforeCompleting()
        {
            var store = new SlowStore();
            var save = new CloudSave(store);
            save.Set("name", "ada");
            save.SetInt("coins", 42);
            await save.FlushAsync();
            Assert.AreEqual("ada", store.Data["name"]);
            Assert.AreEqual("42", store.Data["coins"]);
            Assert.IsFalse(save.IsDirty);
        }

        [Test]
        public async Task Flush_FailedWriteStaysPending()
        {
            var store = new SlowStore { Fail = true };
            var save = new CloudSave(store);
            save.Set("name", "ada");
            try
            {
                await save.FlushAsync();
            }
            catch (InvalidOperationException)
            {
            }
            Assert.IsTrue(save.IsDirty);
        }

        [Test]
        public async Task GetPrefersPendingThenStore()
        {
            var store = new SlowStore();
            store.Data["level"] = "3";
            var save = new CloudSave(store);
            Assert.AreEqual(3, await save.GetIntAsync("level", 0));
            save.SetInt("level", 4);
            Assert.AreEqual(4, await save.GetIntAsync("level", 0));
            Assert.AreEqual(7, await save.GetIntAsync("missing", 7));
        }
    }
}
