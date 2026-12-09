using System;
using System.Collections.Generic;
using NUnit.Framework;
using Game.Core;

namespace Game.Tests
{
    public class PathFinderTests
    {
        static int[,] Grid(params int[][] rows)
        {
            var g = new int[rows.Length, rows[0].Length];
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[0].Length; x++) g[y, x] = rows[y][x];
            return g;
        }

        // Checks the path is legal and returns (cost, steps).
        static (int cost, int steps) Walk(int[,] g, List<(int x, int y)> path, (int x, int y) start, (int x, int y) goal)
        {
            Assert.That(path, Is.Not.Null, "expected a path");
            Assert.That(path[0], Is.EqualTo(start), "path must begin at start");
            Assert.That(path[path.Count - 1], Is.EqualTo(goal), "path must end at goal");
            int cost = 0;
            for (int i = 1; i < path.Count; i++)
            {
                var (x, y) = path[i];
                var (px, py) = path[i - 1];
                Assert.That(Math.Abs(x - px) + Math.Abs(y - py), Is.EqualTo(1), $"step {i} is not one tile up/down/left/right");
                Assert.That(y >= 0 && y < g.GetLength(0) && x >= 0 && x < g.GetLength(1), $"step {i} leaves the grid");
                Assert.That(g[y, x], Is.Not.EqualTo(0), $"step {i} enters a wall");
                cost += g[y, x];
            }
            return (cost, path.Count - 1);
        }

        static void Expect(int[,] g, (int, int) s, (int, int) e, int cost, int steps)
        {
            var (c, n) = Walk(g, PathFinder.FindPath(g, s, e), s, e);
            Assert.That(c, Is.EqualTo(cost), "total cost");
            Assert.That(n, Is.EqualTo(steps), "steps");
        }

        [Test] public void OpenGrid() { Expect(Grid(new[] { 1, 1, 1 }, new[] { 1, 1, 1 }, new[] { 1, 1, 1 }), (0, 0), (2, 2), 4, 4); }
        [Test] public void AroundAWall() { Expect(Grid(new[] { 1, 0, 1 }, new[] { 1, 0, 1 }, new[] { 1, 1, 1 }), (0, 0), (2, 0), 6, 6); }
        [Test] public void AvoidsExpensiveTiles() { Expect(Grid(new[] { 1, 9, 1 }, new[] { 1, 9, 1 }, new[] { 1, 1, 1 }), (0, 0), (2, 0), 6, 6); }
        [Test] public void EqualCost_FewerSteps() { Expect(Grid(new[] { 1, 3, 1 }, new[] { 1, 1, 1 }), (0, 0), (2, 0), 4, 2); }
        [Test] public void Maze() { Expect(Grid(new[] { 1, 1, 1, 1, 1 }, new[] { 0, 0, 0, 0, 1 }, new[] { 1, 1, 1, 0, 1 }, new[] { 1, 0, 1, 1, 1 }, new[] { 1, 0, 0, 0, 0 }, new[] { 1, 1, 1, 1, 1 }), (0, 0), (0, 5), 15, 15); }
        [Test] public void Weighted() { Expect(Grid(new[] { 1, 3, 1, 1 }, new[] { 1, 5, 9, 1 }, new[] { 2, 2, 2, 1 }, new[] { 9, 9, 1, 1 }), (0, 0), (3, 3), 8, 6); }
        [Test] public void WeightedBackwards() { Expect(Grid(new[] { 1, 3, 1, 1 }, new[] { 1, 5, 9, 1 }, new[] { 2, 2, 2, 1 }, new[] { 9, 9, 1, 1 }), (3, 3), (0, 0), 8, 6); }

        [Test]
        public void StartIsGoal()
        {
            var path = PathFinder.FindPath(Grid(new[] { 1, 1 }, new[] { 1, 1 }), (1, 1), (1, 1));
            Assert.That(path, Is.EqualTo(new List<(int, int)> { (1, 1) }));
        }

        [Test] public void NoPath() { Assert.That(PathFinder.FindPath(Grid(new[] { 1, 0, 1 }, new[] { 0, 0, 1 }, new[] { 1, 1, 1 }), (0, 0), (2, 2)), Is.Null); }
        [Test] public void GoalIsWall() { Assert.That(PathFinder.FindPath(Grid(new[] { 1, 1 }, new[] { 1, 0 }), (0, 0), (1, 1)), Is.Null); }
        [Test] public void StartIsWall() { Assert.That(PathFinder.FindPath(Grid(new[] { 0, 1 }, new[] { 1, 1 }), (0, 0), (1, 1)), Is.Null); }
        [Test] public void GoalOutside() { Assert.That(PathFinder.FindPath(Grid(new[] { 1, 1, 1 }, new[] { 1, 1, 1 }, new[] { 1, 1, 1 }), (0, 0), (3, 0)), Is.Null); }

        [Test]
        public void NotSquare_IndexedByRowThenColumn()
        {
            // 2 rows, 4 columns: the cheap route is along the bottom row.
            Expect(Grid(new[] { 1, 9, 9, 1 }, new[] { 1, 1, 1, 1 }), (0, 0), (3, 0), 5, 5);
        }
    }
}
