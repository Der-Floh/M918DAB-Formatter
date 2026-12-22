using M918DAB_Formatter.Models;
using M918DAB_Formatter.Utils;

namespace M918DAB_Formatter.ViewModels;

public sealed class AudioRow : ObservableObject
{
    public AudioRow(AudioFile file, AudioDetails details, TimeSpan partLength)
    {
        File = file ?? throw new ArgumentNullException(nameof(file));
        Details = details ?? throw new ArgumentNullException(nameof(details));
        Plan = SplitPlan.Create(details.Duration, partLength);
    }

    public AudioFile File { get; }

    public AudioDetails Details { get; }

    public SplitPlan Plan { get; private set; }

    public SplitStatus Status { get; private set; }

    public string? Error { get; private set; }

    public bool IsQueued
    {
        get;
        set
        {
            if (Set(ref field, value))
                Raise(nameof(StatusText));
        }
    }

    public bool NeedsSplit => Plan.IsSplitNeeded && Status != SplitStatus.Split;

    public string RelativePath => File.RelativePath;

    public string Name => Path.GetFileName(RelativePath);

    public string Folder => RelativePath.Substring(0, RelativePath.Length - Name.Length);

    public string Length => DurationText.Clock(Details.Duration);

    public string PartCount => Plan.IsSplitNeeded ? Plan.PartCount.ToString("N0") : "–";

    public string PlanText
    {
        get
        {
            if (!Plan.IsSplitNeeded)
                return "Not longer than a part";

            var partLength = DurationText.Clock(Plan.PartLength);
            return Plan.HasEqualParts
                ? $"{Plan.PartCount:N0} × {partLength}"
                : $"{Plan.PartCount - 1:N0} × {partLength} and 1 × {DurationText.Clock(Plan.LastPartLength)}";
        }
    }

    public string StatusText => Status switch
    {
        SplitStatus.Waiting when !Plan.IsSplitNeeded => "Short enough",
        SplitStatus.Waiting => IsQueued ? "Queued" : "Ready to split",
        SplitStatus.Splitting => "Splitting...",
        SplitStatus.Split => "Split",
        SplitStatus.Failed => $"Failed: {FirstLineOf(Error)}",
        SplitStatus.Stopped => "Stopped",
        _ => throw new NotSupportedException($"Unsupported split status: {Status}"),
    };

    public string ToolTip => Error is null ? File.FullPath : File.FullPath + Environment.NewLine + Error;

    /// <summary>Plans the parts anew. The file can be split again, since the result will be a different one.</summary>
    public void PlanParts(TimeSpan partLength)
    {
        Plan = SplitPlan.Create(Details.Duration, partLength);
        SetStatus(SplitStatus.Waiting);
    }

    public void SetStatus(SplitStatus status, string? error = null)
    {
        Status = status;
        Error = error;
        RaiseAll();
    }

    public override string ToString() => RelativePath;

    private static string? FirstLineOf(string? text) => text?.Split('\r', '\n').FirstOrDefault();
}
