using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public record Slot(int Start, int End, int Priority, string Owner);

    public static class Bookings
    {
        // Typical mistake: on equal priority the later slot wins.
        public static List<Slot> Merge(IEnumerable<Slot> slots)
        {
            var valid = slots.Select((s, i) => (s, i)).Where(x => x.s.End > x.s.Start).ToList();
            var points = valid.SelectMany(x => new[] { x.s.Start, x.s.End }).Distinct().OrderBy(p => p).ToList();
            var result = new List<Slot>();
            for (int k = 0; k + 1 < points.Count; k++)
            {
                int a = points[k], b = points[k + 1];
                var cover = valid.Where(x => x.s.Start <= a && x.s.End >= b).ToList();
                if (cover.Count == 0) continue;
                var win = cover.OrderByDescending(x => x.s.Priority).ThenByDescending(x => x.i).First().s;
                var last = result.Count > 0 ? result[result.Count - 1] : null;
                if (last != null && last.End == a && last.Owner == win.Owner && last.Priority == win.Priority)
                    result[result.Count - 1] = last with { End = b };
                else
                    result.Add(new Slot(a, b, win.Priority, win.Owner));
            }
            return result;
        }
    }
}
