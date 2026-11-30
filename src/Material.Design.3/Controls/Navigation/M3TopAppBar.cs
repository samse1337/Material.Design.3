using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3TopAppBarVariant
{
    CenterAligned,
    Small,
    Medium,
    Large
}

/// <summary>
/// Official Material Design 3 Top App Bar (Center-aligned, Small, Medium, Large)
/// with smooth M3Surface ↔ M3SurfaceContainer tonal elevation shift when scrolled.
/// </summary>
public sealed class M3TopAppBar : Control
{
    public static readonly StyledProperty<M3TopAppBarVariant> VariantProperty =
        AvaloniaProperty.Register<M3TopAppBar, M3TopAppBarVariant>(nameof(Variant), M3TopAppBarVariant.Small);

    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<M3TopAppBar, string>(nameof(Title), string.Empty);

    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<M3TopAppBar, string?>(nameof(Subtitle));

    public static readonly StyledProperty<M3IconKind?> NavigationIconProperty =
        AvaloniaProperty.Register<M3TopAppBar, M3IconKind?>(nameof(NavigationIcon), M3IconKind.Menu);

    public static readonly StyledProperty<object?> ActionsContentProperty =
        AvaloniaProperty.Register<M3TopAppBar, object?>(nameof(ActionsContent));

    public static readonly StyledProperty<bool> IsScrolledProperty =
        AvaloniaProperty.Register<M3TopAppBar, bool>(nameof(IsScrolled), false);

    public M3TopAppBarVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public M3IconKind? NavigationIcon
    {
        get => GetValue(NavigationIconProperty);
        set => SetValue(NavigationIconProperty, value);
    }

    public object? ActionsContent
    {
        get => GetValue(ActionsContentProperty);
        set => SetValue(ActionsContentProperty, value);
    }

    public bool IsScrolled
    {
        get => GetValue(IsScrolledProperty);
        set => SetValue(IsScrolledProperty, value);
    }

    public event EventHandler? NavigationClick;

    private readonly Border _root;
    private readonly M3IconButton _navButton;
    private readonly TextBlock _inlineTitle;
    private readonly TextBlock _inlineSubtitle;
    private readonly StackPanel _inlineTitles;
    private readonly TextBlock _expandedTitle;
    private readonly TextBlock _expandedSubtitle;
    private readonly StackPanel _expandedTitles;
    private readonly ContentControl _actionsHost;
    private readonly Grid _topRow;

    public M3TopAppBar()
    {
        _navButton = new M3IconButton { IconKind = M3IconKind.Menu, ButtonSize = 40, IconSize = 22 };
        _navButton.Click += (_, _) => NavigationClick?.Invoke(this, EventArgs.Empty);

        _inlineTitle = new TextBlock { FontSize = 20, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        _inlineTitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _inlineSubtitle = new TextBlock { FontSize = 12, IsVisible = false, TextTrimming = TextTrimming.CharacterEllipsis };
        _inlineSubtitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _inlineTitles = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { _inlineTitle, _inlineSubtitle } };

        _actionsHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };

        _topRow = new Grid
        {
            Height = 64,
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Children = { _navButton, _inlineTitles, _actionsHost }
        };
        Grid.SetColumn(_inlineTitles, 1);
        Grid.SetColumn(_actionsHost, 2);

        _expandedTitle = new TextBlock { FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        _expandedTitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _expandedSubtitle = new TextBlock { FontSize = 13, IsVisible = false, TextTrimming = TextTrimming.CharacterEllipsis };
        _expandedSubtitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _expandedTitles = new StackPanel
        {
            Spacing = 2,
            Margin = new Thickness(4, 4, 4, 14),
            IsVisible = false,
            Children = { _expandedTitle, _expandedSubtitle }
        };

        var stack = new StackPanel { Children = { _topRow, _expandedTitles } };
        _root = new Border { Padding = new Thickness(12, 0), Child = stack };

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
        ApplyState();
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
        if (change.Property == VariantProperty
            || change.Property == TitleProperty
            || change.Property == SubtitleProperty
            || change.Property == NavigationIconProperty
            || change.Property == ActionsContentProperty
            || change.Property == IsScrolledProperty)
        {
            ApplyState();
            InvalidateMeasure();
        }
    }

    private void ApplyState()
    {
        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, IsScrolled ? "M3SurfaceContainer" : "M3Surface");

        _navButton.IsVisible = NavigationIcon.HasValue;
        if (NavigationIcon.HasValue) _navButton.IconKind = NavigationIcon.Value;

        _actionsHost.Content = ActionsContent;

        bool hasSub = !string.IsNullOrWhiteSpace(Subtitle);
        _inlineTitle.Text = Title;
        _inlineSubtitle.Text = Subtitle ?? string.Empty;
        _inlineSubtitle.IsVisible = hasSub;

        _expandedTitle.Text = Title;
        _expandedSubtitle.Text = Subtitle ?? string.Empty;
        _expandedSubtitle.IsVisible = hasSub;

        bool isExpanded = Variant is M3TopAppBarVariant.Medium or M3TopAppBarVariant.Large;
        _inlineTitles.IsVisible = !isExpanded;
        _expandedTitles.IsVisible = isExpanded;

        if (Variant == M3TopAppBarVariant.CenterAligned)
        {
            _inlineTitles.HorizontalAlignment = HorizontalAlignment.Center;
            _inlineTitle.HorizontalAlignment = HorizontalAlignment.Center;
            _inlineSubtitle.HorizontalAlignment = HorizontalAlignment.Center;
            _inlineTitles.Margin = new Thickness(12, 0);
        }
        else
        {
            _inlineTitles.HorizontalAlignment = HorizontalAlignment.Left;
            _inlineTitle.HorizontalAlignment = HorizontalAlignment.Left;
            _inlineSubtitle.HorizontalAlignment = HorizontalAlignment.Left;
            _inlineTitles.Margin = new Thickness(_navButton.IsVisible ? 12 : 4, 0, 12, 0);
        }

        _expandedTitle.FontSize = Variant == M3TopAppBarVariant.Large ? 28 : 22;
    }
}
