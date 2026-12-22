namespace M918DAB_Formatter.ViewModels;

/// <param name="UnmovedCount">The number of entries that couldn't be moved.</param>
public sealed record SortResult(SortEnd End, int UnmovedCount = 0, string? Error = null);
