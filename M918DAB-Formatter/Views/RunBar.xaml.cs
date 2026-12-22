using System.Windows;
using System.Windows.Controls;

namespace M918DAB_Formatter.Views;

/// <summary>The status and progress of a tool with the button that starts and stops it.</summary>
public sealed partial class RunBar : UserControl
{
    public static readonly DependencyProperty RunTextProperty =
        DependencyProperty.Register(nameof(RunText), typeof(string), typeof(RunBar), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty RunGlyphProperty =
        DependencyProperty.Register(nameof(RunGlyph), typeof(string), typeof(RunBar), new PropertyMetadata(string.Empty));

    public RunBar()
    {
        InitializeComponent();
    }

    public string RunText
    {
        get => (string)GetValue(RunTextProperty);
        set => SetValue(RunTextProperty, value);
    }

    public string RunGlyph
    {
        get => (string)GetValue(RunGlyphProperty);
        set => SetValue(RunGlyphProperty, value);
    }
}
