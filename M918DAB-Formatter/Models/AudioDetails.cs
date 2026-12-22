namespace M918DAB_Formatter.Models;

/// <param name="CoverStreams">The indexes of the streams that hold a cover image.</param>
public sealed record AudioDetails(TimeSpan Duration, AudioTags Tags, IReadOnlyList<int> CoverStreams);
