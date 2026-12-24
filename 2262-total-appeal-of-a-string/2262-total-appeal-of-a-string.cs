public class Solution {
    public long AppealSum(string s) {
        var n = s.Length;
        var last = new int[26];
        Array.Fill(last, -1);
        long ans = 0;

        for (int i = 0; i < n; i++) {
            int c = s[i] - 'a';
            ans += (long)(i - last[c]) * (n - i);
            last[c] = i;
        }
        
        return ans;
    }
}
