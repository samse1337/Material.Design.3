using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 1dp Divider (Horizontal or Vertical) using M3OutlineVariant with configurable insets.
/// </summary>
public sealed class M3Divider : Control
{
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<M3Divider, Orientation>(nameof(Orientation), Orientation.Horizontal);

    public static readonly StyledProperty<double> InsetStartProperty =
        AvaloniaProperty.Register<M3Divider, double>(nameof(InsetStart), 0.0);

    public static readonly StyledProperty<double> InsetEndProperty =
        AvaloniaProperty.Register<M3Divider, double>(nameof(InsetEnd), 0.0);

    public static readonly StyledProperty<double> ThicknessProperty =
        AvaloniaProperty.Register<M3Divider, double>(nameof(Thickness), 1.0);

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public double InsetStart
    {
        get => GetValue(InsetStartProperty);
        set => SetValue(InsetStartProperty, value);
    }

    public double InsetEnd
    {
        get => GetValue(InsetEndProperty);
        set => SetValue(InsetEndProperty, value);
    }

    public double Thickness
    {
        get => GetValue(ThicknessProperty);
        set => SetValue(ThicknessProperty, value);
    }

    private readonly Border _line;

    public M3Divider()
    {
        IsHitTestVisible = false;
        _line = new Border();
        _line.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3OutlineVariant"));
        VisualChildren.Add(_line);
        LogicalChildren.Add(_line);
        SyncLayout();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OrientationProperty
            || change.Property == InsetStartProperty
            || change.Property == InsetEndProperty
            || change.Property == ThicknessProperty)
        {
            SyncLayout();
            InvalidateMeasure();
        }
    }

    private void SyncLayout()
    {
        if (Orientation == Orientation.Horizontal)
        {
            _line.Height = Thickness;
            _line.Width = double.NaN;
            _line.Margin = new Thickness(InsetStart, 0, InsetEnd, 0);
        }
        else
        {
            _line.Width = Thickness;
            _line.Height = double.NaN;
            _line.Margin = new Thickness(0, InsetStart, 0, InsetEnd);
        }
    }

    protected override Size MeasureOverride(Size availableSize) =>
        Orientation == Orientation.Horizontal
            ? new Size(double.IsInfinity(availableSize.Width) ? 100 : availableSize.Width, Thickness)
            : new Size(Thickness, double.IsInfinity(availableSize.Height) ? 24 : availableSize.Height);

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Orientation == Orientation.Horizontal)
        {
            double x = InsetStart;
            double w = Math.Max(0, finalSize.Width - InsetStart - InsetEnd);
            _line.Arrange(new Rect(x, (finalSize.Height - Thickness) * 0.5, w, Thickness));
        }
        else
        {
            double y = InsetStart;
            double h = Math.Max(0, finalSize.Height - InsetStart - InsetEnd);
            _line.Arrange(new Rect((finalSize.Width - Thickness) * 0.5, y, Thickness, h));
        }
        return finalSize;
    }
}
