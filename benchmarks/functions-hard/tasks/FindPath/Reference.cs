using System.Collections.Generic;

namespace Game.Core
{
    public static class PathFinder
    {
        public static List<(int x, int y)> FindPath(int[,] costs, (int x, int y) start, (int x, int y) goal)
        {
            int h = costs.GetLength(0), w = costs.GetLength(1);
            bool Open((int x, int y) p) => p.x >= 0 && p.y >= 0 && p.x < w && p.y < h && costs[p.y, p.x] != 0;
            if (!Open(start) || !Open(goal)) return null;
            if (start == goal) return new List<(int, int)> { start };

            var best = new Dictionary<(int, int), (int cost, int steps)> { [start] = (0, 0) };
            var from = new Dictionary<(int, int), (int, int)>();
            var queue = new SortedSet<(int cost, int steps, int x, int y)> { (0, 0, start.x, start.y) };
            var moves = new[] { (0, -1), (-1, 0), (1, 0), (0, 1) };
            while (queue.Count > 0)
            {
                var cur = queue.Min;
                queue.Remove(cur);
                var p = (cur.x, cur.y);
                if (p == goal) break;
                foreach (var (dx, dy) in moves)
                {
                    var q = (x: cur.x + dx, y: cur.y + dy);
                    if (!Open(q)) continue;
                    var next = (cur.cost + costs[q.y, q.x], cur.steps + 1);
                    if (best.TryGetValue(q, out var old) && old.CompareTo(next) <= 0) continue;
                    if (best.TryGetValue(q, out old)) queue.Remove((old.cost, old.steps, q.x, q.y));
                    best[q] = next;
                    from[q] = p;
                    queue.Add((next.Item1, next.Item2, q.x, q.y));
                }
            }
            if (!best.ContainsKey(goal)) return null;
            var path = new List<(int x, int y)> { goal };
            while (path[path.Count - 1] != start) path.Add(from[path[path.Count - 1]]);
            path.Reverse();
            return path;
        }
    }
}
