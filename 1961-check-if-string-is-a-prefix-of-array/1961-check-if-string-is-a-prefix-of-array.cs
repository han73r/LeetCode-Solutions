public class Solution {
    public bool IsPrefixString(string s, string[] words) {
        int i = 0;
        int n = s.Length;
        
        foreach (string word in words) {
            foreach (char ch in word) {
                if (i < n && ch == s[i]) {
                    ++i;
                } else {
                    return false;
                }
            }
            if (i == n) {
                return true;
            }
        }

        return false;
    }
}
