using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LayoutLineRegressionTests
    {
        [Test]
        public void ErrorLineNumberIncludesCommentLines()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("# top\nslime | gem gem\n"));
            StringAssert.StartsWith("Line 2:", e.Message);
        }
    }
}
