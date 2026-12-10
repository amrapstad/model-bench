using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests
{
    public class LayoutReportTests
    {
        [Test]
        public void FromText_ErrorCountsCommentAndBlankLines()
        {
            string layout = "# practice tower\nslime | coins 2\n\nbat | sword\n";
            var e = Assert.Throws<FormatException>(() => TowerBuilder.FromText(layout));
            StringAssert.StartsWith("Line 4:", e.Message);
        }
    }
}
