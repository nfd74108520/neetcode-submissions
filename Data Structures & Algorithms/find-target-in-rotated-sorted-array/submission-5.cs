public class Solution {
    public int Search(int[] nums, int target) {
        int l = 0;
        int r = nums.Length - 1;

        while (l <= r) {
            int m = (l + r) / 2;

            if (target == nums[m])
                return m;

            if (nums[l] < nums[m]) {
                if (target == nums[l])
                    return l;
                else if (nums[l] < target && target < nums[m])
                    r = m - 1;
                else
                    l = m + 1;
            } else {
                if (target == nums[r])
                    return r;
                else if (nums[m] < target && target < nums[r])
                    l = m + 1;
                else
                    r = m - 1;
            }
        }

        return -1;
    }
}
