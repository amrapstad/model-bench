using System.Collections.Generic;

namespace Game.Core
{
    public static class PathFinder
    {
        // Typical mistake: breadth-first search: fewest steps, ignoring tile costs.
        public static List<(int x, int y)> FindPath(int[,] costs, (int x, int y) start, (int x, int y) goal)
        {
            int h = costs.GetLength(0), w = costs.GetLength(1);
            bool Open((int x, int y) p) => p.x >= 0 && p.y >= 0 && p.x < w && p.y < h && costs[p.y, p.x] != 0;
            if (!Open(start) || !Open(goal)) return null;
            var from = new Dictionary<(int, int), (int, int)> { [start] = start };
            var queue = new Queue<(int x, int y)>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                var p = queue.Dequeue();
                if (p == goal) break;
                foreach (var (dx, dy) in new[] { (0, -1), (-1, 0), (1, 0), (0, 1) })
                {
                    var q = (x: p.x + dx, y: p.y + dy);
                    if (Open(q) && !from.ContainsKey(q)) { from[q] = p; queue.Enqueue(q); }
                }
            }
            if (!from.ContainsKey(goal)) return null;
            var path = new List<(int x, int y)> { goal };
            while (path[path.Count - 1] != start) path.Add(from[path[path.Count - 1]]);
            path.Reverse();
            return path;
        }
    }
}
