public class Solution {
    public long MaxProduct(int[] nums) {
        int maxi1 = int.MinValue, maxi2 = int.MinValue;

        foreach (int value in nums) {
            int it = Math.Abs(value);
            if (it > maxi1) {
                maxi2 = maxi1;
                maxi1 = it;
            } else if (it > maxi2) {
                maxi2 = it;
            }
        }

        return (long) maxi1 * 100_000L * maxi2;
    }
}
