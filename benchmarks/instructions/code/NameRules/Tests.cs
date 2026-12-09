using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class NameRulesTests
    {
        static void Expect(string name, params string[] codes)
        {
            Assert.That(NameRules.Check(name), Is.EqualTo(new List<string>(codes)), $"name: {name ?? "null"}");
        }

        [Test] public void Valid() { Expect("Climber_99"); }
        [Test] public void TooShort() { Expect("Ab", "too_short"); }
        [Test] public void TooLong() { Expect("Abcdefghijklmnopq", "too_long"); }
        [Test] public void BadChar_ReportedOnce() { Expect("Ab-c d!", "bad_char"); }
        [Test] public void BadChar_NonAsciiLetter() { Expect("Émile", "bad_char", "bad_start"); }
        [Test] public void BadStart_Digit() { Expect("9lives", "bad_start"); }
        [Test] public void BadStart_Underscore() { Expect("_hero", "bad_start"); }
        [Test] public void DoubleUnderscore() { Expect("a__b", "double_underscore"); }
        [Test] public void Order_AllAtOnce() { Expect("_", "too_short", "bad_start"); }
        [Test] public void Order_LongBadCharStart() { Expect("1__abcdefghijklmn!", "too_long", "bad_char", "bad_start", "double_underscore"); }
        [Test] public void Empty_NoBadStart() { Expect("", "too_short"); }
        [Test] public void Null_IsEmpty() { Expect(null, "too_short"); }
        [Test] public void Reserved_IgnoresCase() { Expect("ADMIN", "reserved"); }
        [Test] public void Reserved_Mod() { Expect("Mod", "reserved"); }
        [Test] public void Reserved_OnlyWhenNoOtherProblem() { Expect("mod", "reserved"); }
        [Test] public void Reserved_NotChecked_WhenOtherRuleFails() { Expect("system!", "bad_char"); }
    }
}
