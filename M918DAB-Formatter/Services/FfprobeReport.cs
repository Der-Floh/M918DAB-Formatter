using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;

using M918DAB_Formatter.Models;

namespace M918DAB_Formatter.Services;

/// <summary>What ffprobe prints about a file with <c>-of json</c>.</summary>
[DataContract]
public sealed class FfprobeReport
{
    private const string AudioStream = "audio";

    private static readonly string[] CoverCodecs = ["mjpeg", "png", "bmp", "gif", "webp"];
    private static readonly DataContractJsonSerializerSettings Settings = new() { UseSimpleDictionaryFormat = true };

    [DataMember(Name = "format")]
    private FormatInfo? Format { get; set; }

    [DataMember(Name = "streams")]
    private StreamInfo[]? Streams { get; set; }

    /// <exception cref="SerializationException"><paramref name="json"/> isn't a report.</exception>
    public static FfprobeReport Parse(Stream json) =>
        (FfprobeReport)new DataContractJsonSerializer(typeof(FfprobeReport), Settings).ReadObject(json);

    /// <returns>The details, or <see langword="null"/> if the file has no audio.</returns>
    public AudioDetails? ToDetails()
    {
        var audioStreams = (Streams ?? []).Where(stream => stream.CodecType == AudioStream).ToList();
        var hasDuration = double.TryParse(Format?.Duration, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds > 0;
        if (audioStreams.Count == 0 || !hasDuration)
            return null;

        var covers = Streams!.Where(stream => CoverCodecs.Contains(stream.CodecName)).Select(stream => stream.Index);
        return new AudioDetails(TimeSpan.FromSeconds(seconds), ReadTags(audioStreams), [.. covers]);
    }

    /// <summary>Most formats have their tags on the file, but Ogg has them on the audio stream.</summary>
    private AudioTags ReadTags(IEnumerable<StreamInfo> audioStreams)
    {
        var tags = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var tag in audioStreams.SelectMany(stream => stream.Tags ?? []).Concat(Format?.Tags ?? []))
            tags[tag.Key] = tag.Value;

        return new AudioTags(
            Title: Tag("title"),
            Artist: Tag("artist"),
            Album: Tag("album"),
            Genre: Tag("genre"),
            Year: YearOf(Tag("date") ?? Tag("year")),
            Track: Tag("track") ?? Tag("tracknumber"),
            Disc: Tag("disc") ?? Tag("discnumber"));

        string? Tag(string name) => tags.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;
    }

    /// <summary>Some files give the full date instead of only the year.</summary>
    private static string? YearOf(string? date)
    {
        var year = Regex.Match(date ?? string.Empty, @"\d{4}");
        return year.Success ? year.Value : date;
    }

    [DataContract]
    private sealed class FormatInfo
    {
        [DataMember(Name = "duration")]
        public string? Duration { get; set; }

        [DataMember(Name = "tags")]
        public Dictionary<string, string>? Tags { get; set; }
    }

    [DataContract]
    private sealed class StreamInfo
    {
        [DataMember(Name = "index")]
        public int Index { get; set; }

        [DataMember(Name = "codec_name")]
        public string? CodecName { get; set; }

        [DataMember(Name = "codec_type")]
        public string? CodecType { get; set; }

        [DataMember(Name = "tags")]
        public Dictionary<string, string>? Tags { get; set; }
    }
}
