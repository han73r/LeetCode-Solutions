public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] d = new int[n + 1];

        for (int i = 0; i < n; i++) {
            int v = lights[i];
            if (v > 0) {
                d[Math.Max(0, i - v)]++;
                d[Math.Min(n - 1, i + v) + 1]--;
            }
        }

        int c = 0, ans = 0;
        for (int i = 0; i < n; i++) {
            c += d[i];
            d[i] = c;
        }

        for (int i = 0; i < n; ) {
            if (d[i] == 0) {
                ans++;
                i += 3;
            } else {
                i++;
            }
        }
        
        return ans;
    }
}
