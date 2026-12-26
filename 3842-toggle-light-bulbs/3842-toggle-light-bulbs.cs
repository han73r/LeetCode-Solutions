public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        var on = new bool[101];
        var ans = new List<int>();

        foreach (int bulb in bulbs) {
            on[bulb] = !on[bulb];
        }

        for (int i = 1; i <= 100; ++i) {
            if (on[i]) {
                ans.Add(i);
            }
        }
        
        return ans;
    }
}
