public class Solution {
    public int MaxProfit(int[] prices) {
        int max = 0;
        int minPrice = prices[0];

        for (int i = 1; i < prices.Length; i++) {
            int sum = prices[i] - minPrice;

            if (sum > max)
                max = sum;

            if (minPrice > prices[i])
                minPrice = prices[i];
        }

        return max;
    }
}
