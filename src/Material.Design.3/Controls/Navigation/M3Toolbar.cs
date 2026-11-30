using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3ToolbarVariant
{
    Docked,
    Floating
}

public enum M3ToolbarColorStyle
{
    Standard,
    Vibrant
}

/// <summary>
/// Material Design 3 Expressive Toolbar (Docked or Floating pill, Standard or Vibrant, Horizontal or Vertical)
/// with optional accompanying FAB slot.
/// </summary>
public sealed class M3Toolbar : ContentControl
{
    public static readonly StyledProperty<M3ToolbarVariant> VariantProperty =
        AvaloniaProperty.Register<M3Toolbar, M3ToolbarVariant>(nameof(Variant), M3ToolbarVariant.Floating);

    public static readonly StyledProperty<M3ToolbarColorStyle> ColorStyleProperty =
        AvaloniaProperty.Register<M3Toolbar, M3ToolbarColorStyle>(nameof(ColorStyle), M3ToolbarColorStyle.Standard);

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<M3Toolbar, Orientation>(nameof(Orientation), Orientation.Horizontal);

    public static readonly StyledProperty<object?> FabContentProperty =
        AvaloniaProperty.Register<M3Toolbar, object?>(nameof(FabContent));

    public M3ToolbarVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public M3ToolbarColorStyle ColorStyle
    {
        get => GetValue(ColorStyleProperty);
        set => SetValue(ColorStyleProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public object? FabContent
    {
        get => GetValue(FabContentProperty);
        set => SetValue(FabContentProperty, value);
    }

    private readonly StackPanel _outerStack;
    private readonly Border _pillBorder;
    private readonly ContentControl _itemsHost;
    private readonly ContentControl _fabHost;

    public M3Toolbar()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        ClipToBounds = false;

        _itemsHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        _pillBorder = new Border { ClipToBounds = false, Child = _itemsHost };

        _fabHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, IsVisible = false };

        _outerStack = new StackPanel
        {
            Spacing = 10,
            ClipToBounds = false,
            Children = { _pillBorder, _fabHost }
        };

        base.Content = _outerStack;
        ApplyVisuals();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && !ReferenceEquals(change.NewValue, _outerStack))
        {
            var userContent = change.NewValue;
            base.Content = _outerStack;
            _itemsHost.Content = userContent;
        }
        else if (change.Property == VariantProperty || change.Property == ColorStyleProperty || change.Property == OrientationProperty)
        {
            ApplyVisuals();
        }
        else if (change.Property == FabContentProperty)
        {
            _fabHost.Content = FabContent;
            _fabHost.IsVisible = FabContent is not null;
        }
    }

    private void ApplyVisuals()
    {
        _outerStack.Orientation = Orientation;
        bool floating = Variant == M3ToolbarVariant.Floating;
        bool vibrant = ColorStyle == M3ToolbarColorStyle.Vibrant;

        _outerStack.Margin = floating ? new Thickness(12, 8, 12, 16) : new Thickness(0);
        _pillBorder.CornerRadius = floating ? new CornerRadius(32) : new CornerRadius(0);
        _pillBorder.Padding = floating ? new Thickness(12, 8) : new Thickness(16, 10);
        _pillBorder.BorderThickness = floating ? new Thickness(1) : new Thickness(0, 1, 0, 0);
        _pillBorder.BoxShadow = floating ? BoxShadows.Parse("0 2 10 0 #1C000000") : default;

        string bgKey = vibrant ? "M3PrimaryContainer" : "M3SurfaceContainer";
        string fgKey = vibrant ? "M3OnPrimaryContainer" : "M3OnSurface";

        M3BrushBind.SetResource(_pillBorder, Border.BackgroundProperty, this, bgKey);
        M3BrushBind.SetResource(_pillBorder, Border.BorderBrushProperty, this, "M3OutlineVariant");
        M3BrushBind.SetResource(_itemsHost, TextElement.ForegroundProperty, this, fgKey);
    }
}
