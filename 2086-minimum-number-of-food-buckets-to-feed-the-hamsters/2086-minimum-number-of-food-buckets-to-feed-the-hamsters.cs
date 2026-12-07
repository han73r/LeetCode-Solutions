public class Solution {
    public int MinimumBuckets(string hamsters) {
        int n = hamsters.Length;
        int cntBuck = 0;
        for (int i = 0; i < n; i++) {
            if (hamsters[i] != 'H') continue;
            if (i + 1 < n && hamsters[i + 1] == '.') {
                cntBuck++;
                i += 2;
            } else if (i > 0 && hamsters[i - 1] == '.') {
                cntBuck++;
            } else {
                return -1;
            }
        }
        return cntBuck;
    }
}
