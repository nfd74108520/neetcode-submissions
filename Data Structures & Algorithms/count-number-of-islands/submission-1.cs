public class Solution {
    public int NumIslands(char[][] grid) {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int island = 0;

        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != '1')
                    continue;

                island++;
                grid[r][c] = '0';

                var queue = new Queue<(int r, int c)>();
                queue.Enqueue((r, c));

                while (queue.Count > 0) {
                    var (curR, curC) = queue.Dequeue();

                    // up
                    Bfs(grid, curR - 1, curC, queue);
                    // down
                    Bfs(grid, curR + 1, curC, queue);
                    // left
                    Bfs(grid, curR, curC - 1, queue);
                    // right
                    Bfs(grid, curR, curC + 1, queue);
                }
            }
        }

        return island;
    }

    private void Bfs(char[][] grid, int r, int c, Queue<(int, int)> queue) {
        int rows = grid.Length;
        int cols = grid[0].Length;

        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] != '1')
            return;

        grid[r][c] = '0';
        queue.Enqueue((r, c));
    }
}
