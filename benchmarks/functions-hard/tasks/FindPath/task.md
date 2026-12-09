Implement `PathFinder.FindPath(int[,] costs, (int x, int y) start, (int x, int y) goal)`, which finds the cheapest route over the tower's tiles.

- The grid is indexed `costs[y, x]` (row, then column). `costs.GetLength(0)` is the height, `costs.GetLength(1)` the width.
- A value of `0` is a wall. Values 1–9 are the cost of **entering** that tile. The start tile's own cost is not paid.
- Moves go up, down, left or right (no diagonals) and must stay inside the grid.
- Return the positions from `start` to `goal`, both included, along a path with the **lowest total cost**.
- If several paths share the lowest cost, return one with the **fewest steps**. (If several of those exist, any of them is accepted.)
- Return `[start]` when start equals goal.
- Return `null` when there is no path, or when start or goal is a wall or outside the grid.
