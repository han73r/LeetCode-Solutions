public class Solution {
    private const int GreenTime = 0;
    private const int OrangeTime = 30;
    private const int RedEndTime = 90;

    private const string Green = "Green";
    private const string Orange = "Orange";
    private const string Red = "Red";
    private const string Invalid = "Invalid";

    public string TrafficSignal(int timer) {
        return timer switch {
            GreenTime => Green,
            OrangeTime => Orange,
            > OrangeTime and <= RedEndTime => Red,
            _ => Invalid
        };
    }
}
