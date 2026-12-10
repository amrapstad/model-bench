using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LayoutHiddenTests
    {
        [Test]
        public void LayoutFix_CommentsBeforeBadLine()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("# a\n# b\norc |\n"));
            StringAssert.StartsWith("Line 3:", e.Message);
        }

        [Test]
        public void LayoutFix_BlankLinesBeforeBadLine()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("slime |\n\n\nbat\n"));
            StringAssert.StartsWith("Line 4:", e.Message);
        }

        [Test]
        public void LayoutFix_WindowsLineEndingsCountToo()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("# x\r\n\r\nslime | coins 0\r\n"));
            StringAssert.StartsWith("Line 3:", e.Message);
        }

        [Test]
        public void LayoutFix_FirstLineStillLineOne()
        {
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText("slime | coins x\n"));
            StringAssert.StartsWith("Line 1:", e.Message);
        }
    }
}
