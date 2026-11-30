using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 1-, 2-, or 3-line List Item supporting Leading Icon/Content,
/// Overline, Headline, SupportingText, Trailing Text/Content, selection highlight, state layer, and ripple.
/// </summary>
public sealed class M3ListItem : Control
{
    public static readonly StyledProperty<string?> OverlineProperty =
        AvaloniaProperty.Register<M3ListItem, string?>(nameof(Overline));

    public static readonly StyledProperty<string> HeadlineProperty =
        AvaloniaProperty.Register<M3ListItem, string>(nameof(Headline), string.Empty);

    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<M3ListItem, string?>(nameof(SupportingText));

    public static readonly StyledProperty<M3IconKind?> LeadingIconProperty =
        AvaloniaProperty.Register<M3ListItem, M3IconKind?>(nameof(LeadingIcon));

    public static readonly StyledProperty<object?> LeadingContentProperty =
        AvaloniaProperty.Register<M3ListItem, object?>(nameof(LeadingContent));

    public static readonly StyledProperty<string?> TrailingTextProperty =
        AvaloniaProperty.Register<M3ListItem, string?>(nameof(TrailingText));

    public static readonly StyledProperty<object?> TrailingContentProperty =
        AvaloniaProperty.Register<M3ListItem, object?>(nameof(TrailingContent));

    public static readonly StyledProperty<bool> IsClickableProperty =
        AvaloniaProperty.Register<M3ListItem, bool>(nameof(IsClickable), true);

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<M3ListItem, bool>(nameof(IsSelected), false);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3ListItem, ICommand?>(nameof(Command));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3ListItem, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public string? Overline
    {
        get => GetValue(OverlineProperty);
        set => SetValue(OverlineProperty, value);
    }

    public string Headline
    {
        get => GetValue(HeadlineProperty);
        set => SetValue(HeadlineProperty, value);
    }

    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    public M3IconKind? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    public object? LeadingContent
    {
        get => GetValue(LeadingContentProperty);
        set => SetValue(LeadingContentProperty, value);
    }

    public string? TrailingText
    {
        get => GetValue(TrailingTextProperty);
        set => SetValue(TrailingTextProperty, value);
    }

    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }

    public bool IsClickable
    {
        get => GetValue(IsClickableProperty);
        set => SetValue(IsClickableProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    private readonly Border _root;
    private readonly Border _stateLayer;
    private readonly M3RippleLayer _ripple;
    private readonly ContentControl _leadingHost;
    private readonly M3Icon _leadingIcon;
    private readonly TextBlock _overlineBlock;
    private readonly TextBlock _headlineBlock;
    private readonly TextBlock _supportingBlock;
    private readonly TextBlock _trailingTextBlock;
    private readonly ContentControl _trailingHost;
    private bool _isHovered;
    private bool _isPressed;

    public M3ListItem()
    {
        Cursor = M3Cursors.Hand;
        _stateLayer = M3StateLayerHelper.Create();
        _ripple = new M3RippleLayer { HostControl = this };

        _leadingIcon = new M3Icon { Size = 22, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _leadingIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
        _leadingHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, IsVisible = false };

        var leadingContainer = new Panel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _leadingIcon, _leadingHost }
        };

        _overlineBlock = new TextBlock { FontSize = 11.5, FontWeight = FontWeight.Medium, IsVisible = false };
        _overlineBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _headlineBlock = new TextBlock { FontSize = 15.5, FontWeight = FontWeight.Medium, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis };
        _headlineBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _supportingBlock = new TextBlock { FontSize = 13.5, TextWrapping = TextWrapping.Wrap, IsVisible = false };
        _supportingBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        var textStack = new StackPanel
        {
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _overlineBlock, _headlineBlock, _supportingBlock }
        };

        _trailingTextBlock = new TextBlock { FontSize = 12, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _trailingTextBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
        _trailingHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, IsVisible = false };

        var trailingPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _trailingTextBlock, _trailingHost }
        };

        var grid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Margin = new Thickness(16, 12),
            VerticalAlignment = VerticalAlignment.Center
        };
        grid.Children.Add(leadingContainer);
        Grid.SetColumn(textStack, 1);
        textStack.Margin = new Thickness(14, 0);
        grid.Children.Add(textStack);
        Grid.SetColumn(trailingPanel, 2);
        grid.Children.Add(trailingPanel);

        _root = new Border
        {
            MinHeight = 56,
            CornerRadius = new CornerRadius(12),
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, grid } }
        };
        _stateLayer.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3OnSurface"));
        _ripple.Bind(M3RippleLayer.RippleBrushProperty, this.GetResourceObservable("M3OnSurface"));
        _ripple.ClipCornerRadius = new CornerRadius(12);

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
        SyncSlots();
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
        if (change.Property == OverlineProperty
            || change.Property == HeadlineProperty
            || change.Property == SupportingTextProperty
            || change.Property == LeadingIconProperty
            || change.Property == LeadingContentProperty
            || change.Property == TrailingTextProperty
            || change.Property == TrailingContentProperty
            || change.Property == IsSelectedProperty)
        {
            SyncSlots();
        }
        else if (change.Property == IsClickableProperty)
        {
            Cursor = IsClickable ? M3Cursors.Hand : M3Cursors.Default;
            _ripple.IsVisible = IsClickable;
            UpdateState();
        }
    }

    private void SyncSlots()
    {
        _overlineBlock.Text = Overline ?? string.Empty;
        _overlineBlock.IsVisible = !string.IsNullOrWhiteSpace(Overline);
        _headlineBlock.Text = Headline ?? string.Empty;
        _supportingBlock.Text = SupportingText ?? string.Empty;
        _supportingBlock.IsVisible = !string.IsNullOrWhiteSpace(SupportingText);

        bool hasLeadContent = LeadingContent is not null;
        _leadingHost.Content = LeadingContent;
        _leadingHost.IsVisible = hasLeadContent;
        _leadingIcon.IsVisible = !hasLeadContent && LeadingIcon.HasValue;
        if (LeadingIcon.HasValue) _leadingIcon.Kind = LeadingIcon.Value;

        _trailingTextBlock.Text = TrailingText ?? string.Empty;
        _trailingTextBlock.IsVisible = !string.IsNullOrWhiteSpace(TrailingText);
        _trailingHost.Content = TrailingContent;
        _trailingHost.IsVisible = TrailingContent is not null;

        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, IsSelected ? "M3SecondaryContainer" : null, Brushes.Transparent);

        InvalidateMeasure();
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (!IsClickable) return;
        _isHovered = true;
        UpdateState();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (!IsClickable) return;
        _isHovered = false;
        _isPressed = false;
        UpdateState();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsClickable || !IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _isPressed = true;
        UpdateState();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!IsClickable) return;
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateState();

        if (wasPressed && IsEnabled && _isHovered)
        {
            RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            if (Command?.CanExecute(null) == true)
                Command.Execute(null);
        }
    }

    private void UpdateState()
    {
        _stateLayer.Opacity = !IsClickable ? 0.0 : _isPressed ? 0.12 : _isHovered ? 0.08 : 0.0;
    }
}
