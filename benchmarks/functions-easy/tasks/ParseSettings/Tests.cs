using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class SettingsTests
    {
        static void Check(string text, params (string key, int value)[] expected)
        {
            var result = Settings.Parse(text);
            var want = new Dictionary<string, int>();
            foreach (var (k, v) in expected) want[k] = v;
            Assert.That(result, Is.EquivalentTo(want), $"input: \"{text}\"");
        }

        [Test] public void Null_IsEmpty() { Check(null); }
        [Test] public void Empty_IsEmpty() { Check(""); }
        [Test] public void OnePair() { Check("a=1", ("a", 1)); }
        [Test] public void SpacesIgnored() { Check(" a = 1 ; b=2 ", ("a", 1), ("b", 2)); }
        [Test] public void KeysLowerCase_LastWins() { Check("A=1;a=2", ("a", 2)); }
        [Test] public void EmptyValueSkipped() { Check("x=;y=5", ("y", 5)); }
        [Test] public void EmptyKeySkipped() { Check("=3;z=4", ("z", 4)); }
        [Test] public void NoEqualsSkipped() { Check("novalue;k=7", ("k", 7)); }
        [Test] public void TwoEqualsSkipped() { Check("a=1=2;b=3", ("b", 3)); }
        [Test] public void Negative() { Check("n=-12", ("n", -12)); }
        [Test] public void OverflowSkipped() { Check("big=99999999999"); }
        [Test] public void DecimalSkipped() { Check("f=1.5;g=2", ("g", 2)); }
        [Test] public void OnlySeparators() { Check(";;;"); }
        [Test] public void InvalidDoesNotOverwrite() { Check("v=1;v=abc", ("v", 1)); }
    }
}
