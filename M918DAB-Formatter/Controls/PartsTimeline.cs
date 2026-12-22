using System.Windows;
using System.Windows.Media;

namespace M918DAB_Formatter.Controls;

/// <summary>Shows where a recording is cut, as one bar per part.</summary>
public sealed class PartsTimeline : FrameworkElement
{
    public static readonly DependencyProperty PartCountProperty = Register(nameof(PartCount), 0);

    public static readonly DependencyProperty PartLengthProperty = Register(nameof(PartLength), TimeSpan.Zero);

    public static readonly DependencyProperty LastPartLengthProperty = Register(nameof(LastPartLength), TimeSpan.Zero);

    public static readonly DependencyProperty FillProperty = Register<Brush?>(nameof(Fill), null);

    private const double Gap = 2;
    private const double MinBarWidth = 1;
    private const double CornerRadius = 3;

    public int PartCount
    {
        get => (int)GetValue(PartCountProperty);
        set => SetValue(PartCountProperty, value);
    }

    public TimeSpan PartLength
    {
        get => (TimeSpan)GetValue(PartLengthProperty);
        set => SetValue(PartLengthProperty, value);
    }

    public TimeSpan LastPartLength
    {
        get => (TimeSpan)GetValue(LastPartLengthProperty);
        set => SetValue(LastPartLengthProperty, value);
    }

    public Brush? Fill
    {
        get => (Brush?)GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        var total = PartLength.TotalSeconds * (PartCount - 1) + LastPartLength.TotalSeconds;
        if (PartCount < 1 || total <= 0)
            return;

        var partWidth = ActualWidth * PartLength.TotalSeconds / total;
        var gap = partWidth >= Gap + MinBarWidth ? Gap : 0;
        for (var i = 0; i < PartCount; i++)
        {
            var isLast = i == PartCount - 1;
            var width = isLast ? ActualWidth - partWidth * i : partWidth - gap;
            drawingContext.DrawRoundedRectangle(Fill, null, new Rect(partWidth * i, 0, Math.Max(MinBarWidth, width), ActualHeight), CornerRadius, CornerRadius);
        }
    }

    private static DependencyProperty Register<T>(string name, T defaultValue) =>
        DependencyProperty.Register(name, typeof(T), typeof(PartsTimeline), new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));
}
