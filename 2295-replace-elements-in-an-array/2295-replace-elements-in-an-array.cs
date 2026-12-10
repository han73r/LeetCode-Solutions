public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        var mpp = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++) {
            mpp[nums[i]] = i;
        }

        foreach (int[] it in operations) {
            int oldVal = it[0];
            int newVal = it[1];
            int idx = mpp[oldVal];
            mpp.Remove(oldVal);
            mpp[newVal] = idx;
            nums[idx] = newVal;
        }

        return nums;
    }
}
