public class Solution {
    public int MinimumAverageDifference(int[] nums) {
        int n = nums.Length;
        long mini = int.MaxValue;
        int miniInd = 0;
        long preSum = 0;
        long postSum = 0;

        foreach (int x in nums) postSum += x;

        for (int i = 0; i < n; i++) {
            preSum += nums[i];
            postSum -= nums[i];
            long rightAvg = (i == n - 1) ? 0 : postSum / (n - 1 - i);
            long avgDiff = Math.Abs(preSum / (i + 1) - rightAvg);
            if (avgDiff < mini) {
                mini = avgDiff;
                miniInd = i;
            }
        }

        return miniInd;
    }
}
