using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Material Design 3 Expandable Card with 120Hz spring chevron rotation,
/// full-bleed hover state layer + ripple, and spring height/opacity reveal.
/// </summary>
public sealed class M3Expander : ContentControl
{
    public static readonly StyledProperty<string> HeaderProperty =
        AvaloniaProperty.Register<M3Expander, string>(nameof(Header), string.Empty);

    public static readonly StyledProperty<string?> SubtitleProperty =
        AvaloniaProperty.Register<M3Expander, string?>(nameof(Subtitle));

    public static readonly StyledProperty<M3IconKind?> LeadingIconProperty =
        AvaloniaProperty.Register<M3Expander, M3IconKind?>(nameof(LeadingIcon));

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<M3Expander, bool>(nameof(IsExpanded), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowDividerProperty =
        AvaloniaProperty.Register<M3Expander, bool>(nameof(ShowDivider), true);

    public static readonly StyledProperty<CornerRadius> CardCornerRadiusProperty =
        AvaloniaProperty.Register<M3Expander, CornerRadius>(nameof(CardCornerRadius), new CornerRadius(16));

    public string Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string? Subtitle
    {
        get => GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public M3IconKind? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public bool ShowDivider
    {
        get => GetValue(ShowDividerProperty);
        set => SetValue(ShowDividerProperty, value);
    }

    public CornerRadius CardCornerRadius
    {
        get => GetValue(CardCornerRadiusProperty);
        set => SetValue(CardCornerRadiusProperty, value);
    }

    public event EventHandler<bool>? ExpandedChanged;

    private readonly Border _card;
    private readonly Border _headerBorder;
    private readonly Border _stateLayer;
    private readonly M3RippleLayer _ripple;
    private readonly M3Icon _leadingIconControl;
    private readonly TextBlock _headerTitle;
    private readonly TextBlock _subtitleBlock;
    private readonly M3Icon _chevronIcon;
    private readonly RotateTransform _chevronRotate = new(0);
    private readonly Border _bodyHost;
    private readonly M3Divider _divider;
    private readonly Border _bodyInner;
    private readonly M3SpringSolver _expandSolver = new(0.0, 0.78, 420);
    private readonly M3VsyncLoop _loop;
    private bool _isHovered;
    private bool _isPressed;

    public M3Expander()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;

        _stateLayer = M3StateLayerHelper.Create();
        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, "M3OnSurface");

        _ripple = new M3RippleLayer();
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, "M3OnSurface");

        _leadingIconControl = new M3Icon
        {
            Size = 20,
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false
        };
        M3BrushBind.SetResource(_leadingIconControl, M3Icon.ForegroundProperty, this, "M3Primary");

        _headerTitle = new TextBlock
        {
            FontSize = 15,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        M3BrushBind.SetResource(_headerTitle, TextBlock.ForegroundProperty, this, "M3OnSurface");

        _subtitleBlock = new TextBlock
        {
            FontSize = 12.5,
            IsVisible = false
        };
        M3BrushBind.SetResource(_subtitleBlock, TextBlock.ForegroundProperty, this, "M3OnSurfaceVariant");

        var titleStack = new StackPanel
        {
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _headerTitle, _subtitleBlock }
        };

        _chevronIcon = new M3Icon
        {
            Kind = M3IconKind.ChevronDown,
            Size = 20,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = _chevronRotate
        };
        M3BrushBind.SetResource(_chevronIcon, M3Icon.ForegroundProperty, this, "M3OnSurfaceVariant");

        var headerRow = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            ColumnSpacing = 12,
            Margin = new Thickness(18, 14),
            Children = { _leadingIconControl, titleStack, _chevronIcon }
        };
        Grid.SetColumn(titleStack, 1);
        Grid.SetColumn(_chevronIcon, 2);

        _headerBorder = new Border
        {
            Background = Brushes.Transparent,
            Cursor = M3Cursors.Hand,
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, headerRow } }
        };
        _ripple.HostControl = _headerBorder;

        _headerBorder.PointerEntered += (_, _) =>
        {
            _isHovered = true;
            UpdateStateLayer();
        };
        _headerBorder.PointerExited += (_, _) =>
        {
            _isHovered = false;
            _isPressed = false;
            UpdateStateLayer();
        };
        _headerBorder.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(_headerBorder).Properties.IsLeftButtonPressed)
                return;
            _isPressed = true;
            UpdateStateLayer();
        };
        _headerBorder.PointerReleased += (_, e) =>
        {
            bool wasPressed = _isPressed;
            _isPressed = false;
            UpdateStateLayer();
            if (wasPressed && _isHovered)
            {
                Toggle();
                e.Handled = true;
            }
        };

        _divider = new M3Divider();
        _bodyInner = new Border { Padding = new Thickness(18, 14, 18, 16) };
        var bodyStack = new StackPanel
        {
            Spacing = 0,
            Children = { _divider, _bodyInner }
        };

        _bodyHost = new Border
        {
            ClipToBounds = true,
            IsVisible = false,
            Height = 0,
            Opacity = 0,
            Child = bodyStack
        };

        var rootStack = new StackPanel
        {
            Spacing = 0,
            Children = { _headerBorder, _bodyHost }
        };

        _card = new Border
        {
            CornerRadius = CardCornerRadius,
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = rootStack
        };
        M3BrushBind.SetResource(_card, Border.BackgroundProperty, this, "M3SurfaceContainerLow");
        M3BrushBind.SetResource(_card, Border.BorderBrushProperty, this, "M3OutlineVariant");

        base.Content = _card;
        _loop = new M3VsyncLoop(this, OnFrame);
        ApplyExpandedState(snap: true);
    }

    public void Toggle()
    {
        IsExpanded = !IsExpanded;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && !ReferenceEquals(change.NewValue, _card))
        {
            var userContent = change.NewValue;
            base.Content = _card;
            _bodyInner.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
        }
        else if (change.Property == HeaderProperty)
        {
            _headerTitle.Text = Header ?? string.Empty;
        }
        else if (change.Property == SubtitleProperty)
        {
            _subtitleBlock.Text = Subtitle ?? string.Empty;
            _subtitleBlock.IsVisible = !string.IsNullOrWhiteSpace(Subtitle);
        }
        else if (change.Property == LeadingIconProperty)
        {
            _leadingIconControl.IsVisible = LeadingIcon.HasValue;
            if (LeadingIcon.HasValue)
                _leadingIconControl.Kind = LeadingIcon.Value;
        }
        else if (change.Property == ShowDividerProperty)
        {
            _divider.IsVisible = ShowDivider;
        }
        else if (change.Property == CardCornerRadiusProperty)
        {
            _card.CornerRadius = CardCornerRadius;
        }
        else if (change.Property == IsExpandedProperty)
        {
            ApplyExpandedState(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
            ExpandedChanged?.Invoke(this, IsExpanded);
        }
    }

    private void UpdateStateLayer()
    {
        _stateLayer.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isHovered ? 0.08 : 0.0;
    }

    private void ApplyExpandedState(bool snap)
    {
        double target = IsExpanded ? 1.0 : 0.0;
        _expandSolver.ConfigureForCurrentScheme(0.76, 420, 0.92, 680);
        _expandSolver.SetTarget(target);

        if (snap)
        {
            _expandSolver.Snap(target);
            _chevronRotate.Angle = IsExpanded ? 180.0 : 0.0;
            _bodyHost.IsVisible = IsExpanded;
            _bodyHost.Opacity = IsExpanded ? 1.0 : 0.0;
            _bodyHost.Height = IsExpanded ? double.NaN : 0.0;
        }
        else
        {
            _bodyHost.IsVisible = true;
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _expandSolver.Step(dt);
        double t = Math.Clamp(_expandSolver.Value, 0.0, 1.0);
        _chevronRotate.Angle = 180.0 * t;
        _bodyHost.Opacity = Math.Clamp(t * 1.15, 0.0, 1.0);

        if (!moving)
        {
            _bodyHost.IsVisible = IsExpanded;
            _bodyHost.Height = IsExpanded ? double.NaN : 0.0;
        }
        else if (_bodyHost.Child is Control inner)
        {
            double widthHint = _card.Bounds.Width > 8 ? _card.Bounds.Width : 400.0;
            inner.Measure(new Size(widthHint, double.PositiveInfinity));
            _bodyHost.Height = Math.Max(0.0, inner.DesiredSize.Height * t);
        }

        return moving;
    }
}

/// <summary>
/// Material Design 3 Accordion coordinating multiple <see cref="M3Expander"/> cards
/// with optional single-expand enforcement and Android-16 style segmented corner radii.
/// </summary>
public sealed class M3Accordion : Control
{
    public static readonly StyledProperty<IList<M3Expander>?> ItemsProperty =
        AvaloniaProperty.Register<M3Accordion, IList<M3Expander>?>(nameof(Items));

    public static readonly StyledProperty<bool> AllowMultipleExpandedProperty =
        AvaloniaProperty.Register<M3Accordion, bool>(nameof(AllowMultipleExpanded), false);

    public static readonly StyledProperty<bool> UseSegmentedCornersProperty =
        AvaloniaProperty.Register<M3Accordion, bool>(nameof(UseSegmentedCorners), true);

    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<M3Accordion, double>(nameof(Spacing), 8.0);

    public IList<M3Expander>? Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public bool AllowMultipleExpanded
    {
        get => GetValue(AllowMultipleExpandedProperty);
        set => SetValue(AllowMultipleExpandedProperty, value);
    }

    public bool UseSegmentedCorners
    {
        get => GetValue(UseSegmentedCornersProperty);
        set => SetValue(UseSegmentedCornersProperty, value);
    }

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    private readonly StackPanel _stack;
    private readonly List<M3Expander> _attached = [];
    private readonly M3CollectionObserver _itemsObserver;
    private bool _suppressSync;

    public M3Accordion()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;

        _stack = new StackPanel { Orientation = Orientation.Vertical, Spacing = Spacing };
        VisualChildren.Add(_stack);
        LogicalChildren.Add(_stack);
        _itemsObserver = new M3CollectionObserver(Rebuild);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _itemsObserver.Reattach();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _itemsObserver.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _stack.Measure(availableSize);
        return _stack.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _stack.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsProperty)
        {
            _itemsObserver.Attach(Items);
            Rebuild();
        }
        else if (change.Property == UseSegmentedCornersProperty || change.Property == SpacingProperty)
            ApplyLayoutTokens();
        else if (change.Property == AllowMultipleExpandedProperty && !AllowMultipleExpanded)
            EnforceSingleExpanded();
    }

    private void Rebuild()
    {
        foreach (var exp in _attached)
            exp.ExpandedChanged -= OnChildExpandedChanged;

        _attached.Clear();
        _stack.Children.Clear();

        if (Items is { } items)
        {
            foreach (var exp in items)
            {
                exp.ExpandedChanged += OnChildExpandedChanged;
                _attached.Add(exp);
                _stack.Children.Add(exp);
            }
        }

        ApplyLayoutTokens();
        if (!AllowMultipleExpanded)
            EnforceSingleExpanded();
        InvalidateMeasure();
    }

    private void ApplyLayoutTokens()
    {
        _stack.Spacing = UseSegmentedCorners ? 2.0 : Spacing;
        int count = _attached.Count;
        for (int i = 0; i < count; i++)
        {
            if (!UseSegmentedCorners)
            {
                _attached[i].CardCornerRadius = new CornerRadius(16);
                continue;
            }

            if (count == 1)
                _attached[i].CardCornerRadius = new CornerRadius(16);
            else if (i == 0)
                _attached[i].CardCornerRadius = new CornerRadius(16, 16, 4, 4);
            else if (i == count - 1)
                _attached[i].CardCornerRadius = new CornerRadius(4, 4, 16, 16);
            else
                _attached[i].CardCornerRadius = new CornerRadius(4);
        }
    }

    private void EnforceSingleExpanded()
    {
        bool foundExpanded = false;
        _suppressSync = true;
        foreach (var exp in _attached)
        {
            if (exp.IsExpanded)
            {
                if (!foundExpanded)
                    foundExpanded = true;
                else
                    exp.IsExpanded = false;
            }
        }
        _suppressSync = false;
    }

    private void OnChildExpandedChanged(object? sender, bool isExpanded)
    {
        if (_suppressSync || AllowMultipleExpanded || !isExpanded || sender is not M3Expander active)
            return;

        _suppressSync = true;
        foreach (var exp in _attached)
        {
            if (!ReferenceEquals(exp, active) && exp.IsExpanded)
                exp.IsExpanded = false;
        }
        _suppressSync = false;
    }
}
