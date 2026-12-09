using System;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class CalculatorTests
    {
        [TestCase("1+2*3", 7L)]
        [TestCase("(1+2)*3", 9L)]
        [TestCase(" 10 / 3 ", 3L)]
        [TestCase("8-3-2", 3L)]
        [TestCase("16/4/2", 2L)]
        [TestCase("-3", -3L)]
        [TestCase("2*-3", -6L)]
        [TestCase("-(2+3)", -5L)]
        [TestCase("--3", 3L)]
        [TestCase("2-(-3)", 5L)]
        [TestCase("7/-2", -3L)]
        [TestCase("-7/2", -3L)]
        [TestCase("9000000000*2", 18000000000L)]
        [TestCase("((4))", 4L)]
        [TestCase("2*(3+4)*5-6/2", 67L)]
        public void Evaluates(string expression, long expected)
        {
            Assert.That(Calculator.Evaluate(expression), Is.EqualTo(expected));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("2+")]
        [TestCase("(2")]
        [TestCase("2)")]
        [TestCase("()")]
        [TestCase("2 3")]
        [TestCase("2a")]
        [TestCase("1.5")]
        [TestCase("*3")]
        [TestCase("+3")]
        public void Malformed_Throws(string expression)
        {
            Assert.Throws<FormatException>(() => Calculator.Evaluate(expression));
        }

        [Test]
        public void Null_Throws() { Assert.Throws<FormatException>(() => Calculator.Evaluate(null)); }

        [Test]
        public void DivideByZero_Throws() { Assert.Throws<DivideByZeroException>(() => Calculator.Evaluate("5/(3-3)")); }
    }
}
