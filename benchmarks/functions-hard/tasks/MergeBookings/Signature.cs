using System.Collections.Generic;

namespace Game.Core
{
    public record Slot(int Start, int End, int Priority, string Owner);

    public static class Bookings
    {
        public static List<Slot> Merge(IEnumerable<Slot> slots)
        {
            throw new System.NotImplementedException();
        }
    }
}
