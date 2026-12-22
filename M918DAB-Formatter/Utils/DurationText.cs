namespace M918DAB_Formatter.Utils;

public static class DurationText
{
    /// <summary>A duration as a clock reading, such as "0:07", "12:34" or "1:02:03".</summary>
    public static string Clock(TimeSpan duration)
    {
        var rounded = TimeSpan.FromSeconds(Math.Round(duration.TotalSeconds));
        var hours = (int)rounded.TotalHours;
        return hours > 0
            ? $"{hours}:{rounded.Minutes:00}:{rounded.Seconds:00}"
            : $"{rounded.Minutes}:{rounded.Seconds:00}";
    }
}
