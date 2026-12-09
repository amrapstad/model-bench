using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class BookingsTests
    {
        static Slot S(int a, int b, int p, string o) => new Slot(a, b, p, o);
        static void Expect(Slot[] input, params Slot[] expected)
        {
            Assert.That(Bookings.Merge(input), Is.EqualTo(new List<Slot>(expected)));
        }

        [Test] public void HigherPriorityTakesOverlap() { Expect(new[] { S(0, 10, 1, "A"), S(5, 15, 2, "B") }, S(0, 5, 1, "A"), S(5, 15, 2, "B")); }
        [Test] public void LowerPriorityHidden() { Expect(new[] { S(0, 10, 2, "A"), S(3, 4, 1, "C") }, S(0, 10, 2, "A")); }
        [Test] public void HigherInsideSplitsLower() { Expect(new[] { S(0, 10, 1, "A"), S(3, 4, 5, "C") }, S(0, 3, 1, "A"), S(3, 4, 5, "C"), S(4, 10, 1, "A")); }
        [Test] public void Tie_EarlierInputWins() { Expect(new[] { S(0, 10, 1, "A"), S(5, 15, 1, "B") }, S(0, 10, 1, "A"), S(10, 15, 1, "B")); }
        [Test] public void GapsStayEmpty() { Expect(new[] { S(0, 2, 1, "A"), S(5, 7, 1, "B") }, S(0, 2, 1, "A"), S(5, 7, 1, "B")); }
        [Test] public void TouchingSameOwnerJoins() { Expect(new[] { S(0, 5, 1, "A"), S(5, 9, 1, "A") }, S(0, 9, 1, "A")); }
        [Test] public void SameOwnerDifferentPriorityStaysSeparate() { Expect(new[] { S(0, 5, 1, "A"), S(5, 9, 2, "A") }, S(0, 5, 1, "A"), S(5, 9, 2, "A")); }
        [Test] public void EmptyAndBackwardsIgnored() { Expect(new[] { S(4, 4, 9, "Z"), S(6, 2, 9, "Y"), S(0, 3, 1, "A") }, S(0, 3, 1, "A")); }
        [Test] public void UnsortedInput() { Expect(new[] { S(20, 30, 1, "C"), S(0, 10, 1, "A"), S(8, 22, 3, "B") }, S(0, 8, 1, "A"), S(8, 22, 3, "B"), S(22, 30, 1, "C")); }
        [Test] public void SplitThenRejoin() { Expect(new[] { S(0, 10, 1, "A"), S(3, 5, 2, "B"), S(5, 7, 1, "A") }, S(0, 3, 1, "A"), S(3, 5, 2, "B"), S(5, 10, 1, "A")); }
        [Test] public void NothingIn_NothingOut() { Expect(new Slot[0]); }
    }
}
