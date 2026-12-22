using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace M918DAB_Formatter.Controls;

/// <summary>
/// A text box for a number with up to two decimals. They can follow a point as well as a comma, whichever one Windows
/// is set to: otherwise 7.5 would turn into 75 where the point separates thousands.
/// </summary>
[TemplatePart(Name = IncreasePart, Type = typeof(RepeatButton))]
[TemplatePart(Name = DecreasePart, Type = typeof(RepeatButton))]
public sealed class NumberBox : TextBox
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(NumberBox),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (box, _) => ((NumberBox)box).OnValueChanged()));

    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(NumberBox), new PropertyMetadata(0d));

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(NumberBox), new PropertyMetadata(double.MaxValue));

    private const string IncreasePart = "PART_Increase";
    private const string DecreasePart = "PART_Decrease";
    private const string NumberFormat = "0.##";
    private const int Decimals = 2;
    private const string Point = ".";
    private const string Comma = ",";

    public NumberBox()
    {
        Text = ValueText;
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    private static string DecimalSeparator => CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

    private string ValueText => Value.ToString(NumberFormat, CultureInfo.CurrentCulture);

    private double? TypedNumber
    {
        get
        {
            var text = Text.Replace(DecimalSeparator, Point).Replace(Comma, Point);
            return double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ? Math.Round(number, Decimals) : null;
        }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (GetTemplateChild(IncreasePart) is RepeatButton increase)
            increase.Click += (_, _) => ChangeBy(1);
        if (GetTemplateChild(DecreasePart) is RepeatButton decrease)
            decrease.Click += (_, _) => ChangeBy(-1);
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit) && e.Text is not (Point or Comma) && e.Text != DecimalSeparator;
        base.OnPreviewTextInput(e);
    }

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        if (TypedNumber is { } number && number >= Minimum && number <= Maximum)
            SetCurrentValue(ValueProperty, number);
    }

    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);
        Text = ValueText;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key is not (Key.Up or Key.Down))
            return;

        ChangeBy(e.Key == Key.Up ? 1 : -1);
        e.Handled = true;
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        if (IsKeyboardFocused)
        {
            ChangeBy(Math.Sign(e.Delta));
            e.Handled = true;
        }

        base.OnMouseWheel(e);
    }

    private void ChangeBy(double difference) => SetCurrentValue(ValueProperty, Math.Max(Minimum, Math.Min(Maximum, Value + difference)));

    private void OnValueChanged()
    {
        if (TypedNumber == Value)
            return;

        Text = ValueText;
        CaretIndex = Text.Length;
    }
}
