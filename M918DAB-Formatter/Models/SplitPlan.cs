namespace M918DAB_Formatter.Models;

/// <summary>How a recording is cut into parts of the same length; only the last one is shorter.</summary>
public sealed record SplitPlan(TimeSpan PartLength, int PartCount, TimeSpan LastPartLength)
{
    /// <summary>
    /// A rest shorter than this doesn't get a part of its own. Recordings are rarely cut to the exact second, so a
    /// 60-minute file would otherwise leave a seventh 10-minute part with a few milliseconds of silence.
    /// </summary>
    private static readonly TimeSpan ShortestRest = TimeSpan.FromSeconds(1);

    public bool IsSplitNeeded => PartCount > 1;

    public bool HasEqualParts => PartLength - LastPartLength <= ShortestRest + ShortestRest;

    public static SplitPlan Create(TimeSpan duration, TimeSpan partLength)
    {
        if (duration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));
        if (partLength <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(partLength));

        var count = Math.Max(1, (int)Math.Ceiling((duration - ShortestRest).TotalSeconds / partLength.TotalSeconds));
        var stretchedLength = TimeSpan.FromTicks((duration + ShortestRest).Ticks / count);
        var length = stretchedLength > partLength ? stretchedLength : partLength;
        return new SplitPlan(length, count, duration - TimeSpan.FromTicks(length.Ticks * (count - 1)));
    }
}
