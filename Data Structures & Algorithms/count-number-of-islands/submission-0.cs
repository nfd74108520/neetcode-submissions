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
                Dfs(grid, r, c);
            }
        }

        return island;
    }

    private void Dfs(char[][] grid, int r, int c) {
        int rows = grid.Length;
        int cols = grid[0].Length;

        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] != '1')
            return;

        grid[r][c] = '0';

        // up
        Dfs(grid, r - 1, c);
        // down
        Dfs(grid, r + 1, c);
        // left
        Dfs(grid, r, c - 1);
        // right
        Dfs(grid, r, c + 1);
    }
}
