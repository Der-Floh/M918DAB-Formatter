using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;

using M918DAB_Formatter.Theming;

namespace M918DAB_Formatter.Controls;

[TemplatePart(Name = TitleBarPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = CaptionButtonsPart, Type = typeof(FrameworkElement))]
[TemplatePart(Name = MaximizeButtonPart, Type = typeof(CaptionButton))]
public class FluentWindow : Window
{
    public const double TitleBarHeight = 48;

    private const string TitleBarPart = "PART_TitleBar";
    private const string CaptionButtonsPart = "PART_CaptionButtons";
    private const string MaximizeButtonPart = "PART_MaximizeButton";
    private const double TitleBarIconSize = 16;
    private const double ResizeBorderWidth = 6;

    private static readonly DependencyPropertyKey TitleBarIconKey =
        DependencyProperty.RegisterReadOnly(nameof(TitleBarIcon), typeof(ImageSource), typeof(FluentWindow), new PropertyMetadata(null));

    private static readonly DependencyPropertyKey OffScreenMarginKey =
        DependencyProperty.RegisterReadOnly(nameof(OffScreenMargin), typeof(Thickness), typeof(FluentWindow), new PropertyMetadata(default(Thickness)));

    public static readonly DependencyProperty TitleBarIconProperty = TitleBarIconKey.DependencyProperty;

    public static readonly DependencyProperty OffScreenMarginProperty = OffScreenMarginKey.DependencyProperty;

    public FluentWindow()
    {
        SetResourceReference(StyleProperty, typeof(FluentWindow));
        // Windows 10 leaves a window with its own title bar without a border.
        BorderThickness = new Thickness(WindowFrame.IsWindows11 ? 0 : 1);
        CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, (_, _) => WindowState = WindowState.Minimized));
        CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, (_, _) => ToggleMaximized()));
        CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, (_, _) => Close()));
    }

    public ImageSource? TitleBarIcon
    {
        get => (ImageSource?)GetValue(TitleBarIconProperty);
        private set => SetValue(TitleBarIconKey, value);
    }

    public Thickness OffScreenMargin
    {
        get => (Thickness)GetValue(OffScreenMarginProperty);
        private set => SetValue(OffScreenMarginKey, value);
    }

    internal void ToggleMaximized() => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    internal void UpdateOffScreenMargin(IntPtr handle) => OffScreenMargin = MaximizedBounds.OffScreenMargin(handle);

    internal void ApplyTheme()
    {
        if (HwndSource.FromHwnd(new WindowInteropHelper(this).Handle) is not { } source)
            return;

        var useMica = WindowFrame.SupportsMica && !SystemParameters.HighContrast;
        WindowFrame.Apply(source.Handle, Theme.IsDark, useMica);
        if (useMica)
            Background = Brushes.Transparent;
        else
            ClearValue(BackgroundProperty);

        source.CompositionTarget.BackgroundColor = Background is SolidColorBrush background ? background.Color : Colors.Transparent;
    }

    /// <summary>
    /// Creates the native window right away. It has to have its frame before it's shown, because that's when WPF
    /// measures and centers it, and a window with the normal frame is larger.
    /// </summary>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        if (!DesignerProperties.GetIsInDesignMode(this))
            new WindowInteropHelper(this).EnsureHandle();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        var resizeBorderWidth = ResizeMode == ResizeMode.NoResize ? 0 : ResizeBorderWidth;
        WindowChrome.SetWindowChrome(this, CreateChrome(resizeBorderWidth));
        base.OnSourceInitialized(e);

        var source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        if (WindowFrame.SupportsMica)
            WindowFrame.HideNativeCaptionButtons(source.Handle);

        ApplyTemplate();
        var titleBar = new TitleBarMessages(this, Part<FrameworkElement>(TitleBarPart), Part<FrameworkElement>(CaptionButtonsPart), Part<CaptionButton>(MaximizeButtonPart), resizeBorderWidth);
        // The hook that was added last runs first, so the title bar gets its messages before WindowChrome does.
        source.AddHook(titleBar.Handle);

        LoadTitleBarIcon(source.CompositionTarget.TransformToDevice.M11);
        ApplyTheme();
    }

    protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        LoadTitleBarIcon(newDpi.DpiScaleX);
    }

    private static WindowChrome CreateChrome(double resizeBorderWidth) => new()
    {
        ResizeBorderThickness = new Thickness(resizeBorderWidth),
        CaptionHeight = TitleBarHeight - resizeBorderWidth,
        // Mica needs glass everywhere. Without it, a line of glass keeps the window's shadow.
        GlassFrameThickness = WindowFrame.SupportsMica ? new Thickness(-1) : new Thickness(0, 0, 0, 1),
        CornerRadius = default,
        UseAeroCaptionButtons = false,
    };

    private T Part<T>(string name) where T : FrameworkElement => (T)GetTemplateChild(name);

    private void LoadTitleBarIcon(double scale) => TitleBarIcon = AppIcon.Load((int)Math.Round(TitleBarIconSize * scale));
}
