using System;
using System.Collections.Generic;
using System.Diagnostics;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class LruCacheTests
    {
        [Test] public void ZeroCapacity_Throws() { Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<int, int>(0)); }

        [Test]
        public void PutAndGet()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1);
            Assert.That(c.Get("a"), Is.EqualTo(1));
            Assert.That(c.Count, Is.EqualTo(1));
        }

        [Test]
        public void EvictsLeastRecentlyUsed()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2); c.Put("c", 3);
            Assert.That(c.TryGet("a", out _), Is.False);
            Assert.That(c.KeysByRecency(), Is.EqualTo(new[] { "c", "b" }));
            Assert.That(c.Evictions, Is.EqualTo(1));
        }

        [Test]
        public void GetMakesRecent()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2);
            c.Get("a");
            c.Put("c", 3);
            Assert.That(c.KeysByRecency(), Is.EqualTo(new[] { "c", "a" }));
        }

        [Test]
        public void TryGetHitMakesRecent()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2);
            Assert.That(c.TryGet("a", out var v), Is.True);
            Assert.That(v, Is.EqualTo(1));
            c.Put("c", 3);
            Assert.That(c.TryGet("b", out _), Is.False);
        }

        [Test]
        public void TryGetMiss_ReturnsDefault()
        {
            var c = new LruCache<string, string>(1);
            Assert.That(c.TryGet("x", out var v), Is.False);
            Assert.That(v, Is.Null);
        }

        [Test]
        public void PutExisting_UpdatesWithoutEviction()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2); c.Put("a", 10);
            Assert.That(c.KeysByRecency(), Is.EqualTo(new[] { "a", "b" }));
            Assert.That(c.Count, Is.EqualTo(2));
            Assert.That(c.Evictions, Is.EqualTo(0));
            Assert.That(c.Get("a"), Is.EqualTo(10));
        }

        [Test]
        public void PutExisting_ProtectsFromEviction()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2); c.Put("a", 3); c.Put("c", 4);
            Assert.That(c.TryGet("b", out _), Is.False, "b was the least recently used");
            Assert.That(c.TryGet("a", out var a), Is.True);
            Assert.That(a, Is.EqualTo(3));
        }

        [Test] public void GetMissing_Throws() { Assert.Throws<KeyNotFoundException>(() => new LruCache<int, int>(1).Get(5)); }

        [Test]
        public void Remove_IsNotEviction()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1);
            Assert.That(c.Remove("a"), Is.True);
            Assert.That(c.Remove("a"), Is.False);
            Assert.That(c.Count, Is.EqualTo(0));
            Assert.That(c.Evictions, Is.EqualTo(0));
        }

        [Test]
        public void RemoveFreesRoom()
        {
            var c = new LruCache<string, int>(2);
            c.Put("a", 1); c.Put("b", 2); c.Remove("a"); c.Put("c", 3);
            Assert.That(c.Evictions, Is.EqualTo(0));
            Assert.That(c.KeysByRecency(), Is.EqualTo(new[] { "c", "b" }));
        }

        [Test]
        public void CapacityOne()
        {
            var c = new LruCache<int, int>(1);
            c.Put(1, 1); c.Put(2, 2); c.Put(3, 3);
            Assert.That(c.KeysByRecency(), Is.EqualTo(new[] { 3 }));
            Assert.That(c.Evictions, Is.EqualTo(2));
        }

        [Test]
        public void ManyOperations_AreFast()
        {
            var c = new LruCache<int, int>(50000);
            var watch = Stopwatch.StartNew();
            for (int i = 0; i < 100000; i++) c.Put(i, i);
            for (int i = 50000; i < 100000; i++) c.Get(i);
            for (int i = 0; i < 50000; i++) c.TryGet(i, out _);
            watch.Stop();
            Assert.That(c.Evictions, Is.EqualTo(50000));
            Assert.That(watch.ElapsedMilliseconds, Is.LessThan(3000), "200,000 operations should take well under 3 s");
        }
    }
}
