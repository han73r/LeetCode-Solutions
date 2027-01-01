/* The isBadVersion API is defined in the parent class VersionControl.
      bool IsBadVersion(int version); */

public class Solution : VersionControl {
    public int FirstBadVersion(int n) {
        long start = 0, end = n;
        long mid = (start + end) / 2;

        while (IsBadVersion((int)mid) == false) {
            start = mid + 1;
            mid = (start + end) / 2;
        }a

        for (int i = (int)mid; i >= 0; i--) {
            if (IsBadVersion(i) == false)
                return i + 1;
        }

        return 0;
    }
}
