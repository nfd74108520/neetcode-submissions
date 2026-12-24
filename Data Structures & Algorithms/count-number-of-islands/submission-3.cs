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

                var list = new List<(int, int)>();
                list.Add((r, c));

                while (list.Count > 0) {
                    var (curR, curC) = list[list.Count - 1];
                    list.RemoveAt(list.Count - 1);

                    // up
                    Bfs(grid, curR - 1, curC, list);
                    // down
                    Bfs(grid, curR + 1, curC, list);
                    // left
                    Bfs(grid, curR, curC - 1, list);
                    // right
                    Bfs(grid, curR, curC + 1, list);
                }
            }
        }

        return island;
    }

    private void Bfs(char[][] grid, int r, int c, List<(int, int)> list) {
        int rows = grid.Length;
        int cols = grid[0].Length;

        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] != '1')
            return;

        grid[r][c] = '0';
        list.Add((r, c));
    }
}
