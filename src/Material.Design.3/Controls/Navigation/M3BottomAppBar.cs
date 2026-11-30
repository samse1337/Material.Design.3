using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Bottom App Bar (80dp M3SurfaceContainer bar with up to 4 action controls + embedded FAB slot).
/// </summary>
public sealed class M3BottomAppBar : Control
{
    public static readonly StyledProperty<object?> ActionsContentProperty =
        AvaloniaProperty.Register<M3BottomAppBar, object?>(nameof(ActionsContent));

    public static readonly StyledProperty<object?> FabContentProperty =
        AvaloniaProperty.Register<M3BottomAppBar, object?>(nameof(FabContent));

    public object? ActionsContent
    {
        get => GetValue(ActionsContentProperty);
        set => SetValue(ActionsContentProperty, value);
    }

    public object? FabContent
    {
        get => GetValue(FabContentProperty);
        set => SetValue(FabContentProperty, value);
    }

    private readonly Border _root;
    private readonly ContentControl _actionsHost;
    private readonly ContentControl _fabHost;

    public M3BottomAppBar()
    {
        _actionsHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center };
        _fabHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };

        var grid = new Grid
        {
            Height = 80,
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
            Children = { _actionsHost, _fabHost }
        };
        Grid.SetColumn(_fabHost, 1);

        _root = new Border
        {
            Height = 80,
            Padding = new Thickness(16, 12),
            BoxShadow = BoxShadows.Parse("0 -2 10 0 #24000000"),
            Child = grid
        };
        _root.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainer"));

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _root.Measure(availableSize);
        return _root.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _root.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ActionsContentProperty)
            _actionsHost.Content = ActionsContent;
        else if (change.Property == FabContentProperty)
            _fabHost.Content = FabContent;
    }
}
