public class Solution {
    public int MaxAreaOfIsland(int[][] grid) {
        if (grid == null || grid.Length == 0)
            return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;
        int maxArea = 0;

        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 1)
                    continue;

                int area = DfsArea(grid, r, c);
                if (area > maxArea)
                    maxArea = area;
            }
        }

        return maxArea;
    }

    private int DfsArea(int[][] grid, int r, int c) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] != 1)
            return 0;

        grid[r][c] = 0;
        int area = 1;

        area += DfsArea(grid, r - 1, c);
        area += DfsArea(grid, r + 1, c);
        area += DfsArea(grid, r, c - 1);
        area += DfsArea(grid, r, c + 1);

        return area;
    }
}
