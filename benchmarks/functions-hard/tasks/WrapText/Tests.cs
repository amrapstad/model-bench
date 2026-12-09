using System;
using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class TextWrapTests
    {
        static void Expect(string text, int width, params string[] lines)
        {
            Assert.That(TextWrap.Wrap(text, width), Is.EqualTo(new List<string>(lines)));
        }

        [Test] public void Simple() { Expect("the quick brown fox", 10, "the quick", "brown fox"); }
        [Test] public void ExactFit() { Expect("abcde fghij", 5, "abcde", "fghij"); }
        [Test] public void LongWordSplitAndRejoin() { Expect("hi abcdefghijkl yo", 5, "hi", "abcde", "fghij", "kl yo"); }
        [Test] public void Paragraphs() { Expect("one two\n\nthree", 7, "one two", "", "three"); }
        [Test] public void WindowsNewlines() { Expect("aa bb\r\ncc", 5, "aa bb", "cc"); }
        [Test] public void CollapsesSpaces() { Expect("  a    b  ", 3, "a b"); }
        [Test] public void LongWordFirst() { Expect("abcdefgh", 3, "abc", "def", "gh"); }
        [Test] public void OnlySpaces() { Expect("   ", 4, ""); }
        [Test] public void WidthOne() { Expect("ab c", 1, "a", "b", "c"); }
        [Test] public void TrailingNewline() { Expect("word\n", 10, "word", ""); }
        [Test] public void GreedyFill() { Expect("aaa bb cc dddd e", 6, "aaa bb", "cc", "dddd e"); }
        [Test] public void Null_Empty() { Assert.That(TextWrap.Wrap(null, 5), Is.Empty); }
        [Test] public void ZeroWidth_Throws() { Assert.Throws<ArgumentOutOfRangeException>(() => TextWrap.Wrap("a", 0)); }
    }
}
