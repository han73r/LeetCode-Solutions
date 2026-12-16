public class Solution {
    public int LongestSubarray(int[] nums) {
        int n = nums.Length;
        int[] left = new int[n], right = new int[n];
        Array.Fill(left, 1);
        Array.Fill(right, 1);
        int maxLeft = 1;

        for (int i = 1; i < n; i++) {
            if (nums[i] >= nums[i - 1]) left[i] = left[i - 1] + 1;
            maxLeft = Math.Max(maxLeft, left[i]);
        }

        for (int i = n - 2; i >= 0; i--) {
            if (nums[i] <= nums[i + 1]) right[i] = right[i + 1] + 1;
        }

        int ans = Math.Min(maxLeft + 1, n);
        for (int i = 1; i <= n - 2; i++) {
            if (nums[i - 1] <= nums[i + 1]) {
                ans = Math.Max(ans, left[i - 1] + 1 + right[i + 1]);
            }
        }
        
        return ans;
    }
}
