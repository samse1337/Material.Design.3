using System;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Generalized Material Design 3 Expressive Navigation Rail (84dp Collapsed -> 256dp Expanded)
/// with 120Hz spring active indicator pill, stretch velocity, icon bounce, expandable FAB, and footer slot.
/// </summary>
public sealed class M3NavigationRail : Control
{
    private const double CollapsedRailWidth = 84.0;
    private const double ExpandedRailWidth = 256.0;
    private const double CollapsedPillWidth = 56.0;
    private const double ExpandedPillWidth = 228.0;
    private const double ItemRowHeight = 54.0;
    private const double ItemStride = 58.0;

    public static readonly StyledProperty<IList<M3NavigationItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3NavigationRail, IList<M3NavigationItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3NavigationRail, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<M3NavigationRail, bool>(nameof(IsExpanded), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string> BrandTitleProperty =
        AvaloniaProperty.Register<M3NavigationRail, string>(nameof(BrandTitle), "Material 3");

    public static readonly StyledProperty<string?> BrandBadgeProperty =
        AvaloniaProperty.Register<M3NavigationRail, string?>(nameof(BrandBadge), "UI");

    public static readonly StyledProperty<bool> ShowMenuToggleProperty =
        AvaloniaProperty.Register<M3NavigationRail, bool>(nameof(ShowMenuToggle), true);

    public static readonly StyledProperty<bool> ShowFabProperty =
        AvaloniaProperty.Register<M3NavigationRail, bool>(nameof(ShowFab), true);

    public static readonly StyledProperty<M3IconKind> FabIconProperty =
        AvaloniaProperty.Register<M3NavigationRail, M3IconKind>(nameof(FabIcon), M3IconKind.Edit);

    public static readonly StyledProperty<string> FabTextProperty =
        AvaloniaProperty.Register<M3NavigationRail, string>(nameof(FabText), "Compose");

    public static readonly StyledProperty<ICommand?> FabCommandProperty =
        AvaloniaProperty.Register<M3NavigationRail, ICommand?>(nameof(FabCommand));

    public static readonly StyledProperty<object?> FooterContentProperty =
        AvaloniaProperty.Register<M3NavigationRail, object?>(nameof(FooterContent));

    public IList<M3NavigationItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public string BrandTitle
    {
        get => GetValue(BrandTitleProperty);
        set => SetValue(BrandTitleProperty, value);
    }

    public string? BrandBadge
    {
        get => GetValue(BrandBadgeProperty);
        set => SetValue(BrandBadgeProperty, value);
    }

    public bool ShowMenuToggle
    {
        get => GetValue(ShowMenuToggleProperty);
        set => SetValue(ShowMenuToggleProperty, value);
    }

    public bool ShowFab
    {
        get => GetValue(ShowFabProperty);
        set => SetValue(ShowFabProperty, value);
    }

    public M3IconKind FabIcon
    {
        get => GetValue(FabIconProperty);
        set => SetValue(FabIconProperty, value);
    }

    public string FabText
    {
        get => GetValue(FabTextProperty);
        set => SetValue(FabTextProperty, value);
    }

    public ICommand? FabCommand
    {
        get => GetValue(FabCommandProperty);
        set => SetValue(FabCommandProperty, value);
    }

    public object? FooterContent
    {
        get => GetValue(FooterContentProperty);
        set => SetValue(FooterContentProperty, value);
    }

    public event EventHandler? FabClick;

    private sealed class RailSlot
    {
        public required Border Root { get; init; }
        public required Border HoverLayer { get; init; }
        public required M3RippleLayer Ripple { get; init; }
        public required M3Icon Icon { get; init; }
        public required Control IconHost { get; init; }
        public required TextBlock CollapsedCaption { get; init; }
        public required TextBlock ExpandedLabel { get; init; }
    }

    private readonly Border _railBorder;
    private readonly Button _toggleBtn;
    private readonly M3Icon _menuIconClosed;
    private readonly M3Icon _menuIconOpen;
    private readonly StackPanel _brandHeader;
    private readonly TextBlock _brandTitleBlock;
    private readonly Border _brandBadgeBorder;
    private readonly TextBlock _brandBadgeBlock;
    private readonly Button _fabButton;
    private readonly M3Icon _fabIconControl;
    private readonly TextBlock _fabLabel;
    private readonly Border _activeIndicator;
    private readonly StackPanel _itemsHost;
    private readonly ContentControl _footerHost;

    private readonly List<RailSlot> _slots = [];
    private readonly M3CollectionObserver _itemsObserver;
    private readonly M3SpringSolver _ySolver = new(0, 0.72, 540);
    private readonly M3SpringSolver _expandSolver = new(0, 0.78, 420);
    private readonly M3SpringSolver _iconBounceSolver = new(1.0, 0.56, 720);
    private readonly M3VsyncLoop _loop;

    public M3NavigationRail()
    {
        _menuIconClosed = new M3Icon { Kind = M3IconKind.Menu, Size = 20 };
        _menuIconClosed.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _menuIconOpen = new M3Icon { Kind = M3IconKind.MenuOpen, Size = 20, Opacity = 0 };
        _menuIconOpen.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3Primary"));

        _toggleBtn = new Button
        {
            Classes = { "m3-icon" },
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Content = new Panel { Width = 20, Height = 20, Children = { _menuIconClosed, _menuIconOpen } }
        };
        ToolTip.SetTip(_toggleBtn, "Toggle navigation rail");
        _toggleBtn.Click += (_, _) => IsExpanded = !IsExpanded;

        _brandTitleBlock = new TextBlock { Text = BrandTitle, FontSize = 18, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        _brandTitleBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _brandBadgeBlock = new TextBlock { Text = BrandBadge ?? string.Empty, FontSize = 10.5, FontWeight = FontWeight.SemiBold };
        _brandBadgeBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSecondaryContainer"));

        _brandBadgeBorder = new Border
        {
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(6, 2),
            VerticalAlignment = VerticalAlignment.Center,
            Child = _brandBadgeBlock
        };
        _brandBadgeBorder.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SecondaryContainer"));

        _brandHeader = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Opacity = 0,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 0, 0, 0),
            Children = { _brandTitleBlock, _brandBadgeBorder }
        };

        var topBarGrid = new Grid
        {
            Height = 40,
            ColumnDefinitions = ColumnDefinitions.Parse("56,*"),
            Children = { _toggleBtn, _brandHeader }
        };
        Grid.SetColumn(_brandHeader, 1);

        _fabIconControl = new M3Icon
        {
            Kind = FabIcon,
            IsFilled = true,
            Size = 20,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        _fabIconControl.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnPrimaryContainer"));

        _fabLabel = new TextBlock
        {
            Text = FabText,
            FontSize = 13.5,
            FontWeight = FontWeight.SemiBold,
            Opacity = 0,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 16, 0)
        };
        _fabLabel.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnPrimaryContainer"));

        var fabGrid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("56,*"),
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _fabIconControl, _fabLabel }
        };
        Grid.SetColumn(_fabLabel, 1);

        _fabButton = new Button
        {
            Classes = { "m3-fab" },
            Width = 56,
            Height = 48,
            CornerRadius = new CornerRadius(16),
            Padding = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Left,
            HorizontalContentAlignment = HorizontalAlignment.Left,
            Content = fabGrid
        };
        _fabButton.Click += (_, _) =>
        {
            FabClick?.Invoke(this, EventArgs.Empty);
            if (FabCommand?.CanExecute(null) == true) FabCommand.Execute(null);
        };

        var headerStack = new StackPanel
        {
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Left,
            Children = { topBarGrid, _fabButton }
        };

        _activeIndicator = new Border
        {
            Width = 56,
            Height = 32,
            CornerRadius = new CornerRadius(16)
        };
        _activeIndicator.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SecondaryContainer"));
        Canvas.SetLeft(_activeIndicator, 0);
        Canvas.SetTop(_activeIndicator, 2);

        var pillCanvas = new Canvas { IsHitTestVisible = false, ClipToBounds = false, Children = { _activeIndicator } };
        _itemsHost = new StackPanel { Spacing = 4 };
        var navGrid = new Grid
        {
            VerticalAlignment = VerticalAlignment.Top,
            Children = { pillCanvas, _itemsHost }
        };

        var navScroll = new ScrollViewer
        {
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            Content = navGrid
        };

        _footerHost = new ContentControl
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Bottom
        };

        var mainGrid = new Grid
        {
            RowDefinitions = RowDefinitions.Parse("Auto,16,*,Auto"),
            Children = { headerStack, navScroll, _footerHost }
        };
        Grid.SetRow(navScroll, 2);
        Grid.SetRow(_footerHost, 3);

        _railBorder = new Border
        {
            Width = CollapsedRailWidth,
            ClipToBounds = true,
            Padding = new Thickness(14, 12, 14, 16),
            Child = mainGrid
        };
        _railBorder.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));
        M3ScrollGuard.IsolateWheel(navScroll, _railBorder);

        VisualChildren.Add(_railBorder);
        LogicalChildren.Add(_railBorder);
        _itemsObserver = new M3CollectionObserver(RebuildItems);
        _loop = new M3VsyncLoop(this, OnAnimationFrame);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _railBorder.Measure(availableSize);
        return _railBorder.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _railBorder.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _itemsObserver.Reattach();
        SyncTargets(snap: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _itemsObserver.Detach();
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            _itemsObserver.Attach(ItemsSource);
            RebuildItems();
        }
        else if (change.Property == SelectedIndexProperty || change.Property == IsExpandedProperty)
            SyncTargets(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
        else if (change.Property == BrandTitleProperty)
            _brandTitleBlock.Text = BrandTitle;
        else if (change.Property == BrandBadgeProperty)
        {
            _brandBadgeBlock.Text = BrandBadge ?? string.Empty;
            _brandBadgeBorder.IsVisible = !string.IsNullOrWhiteSpace(BrandBadge);
        }
        else if (change.Property == ShowMenuToggleProperty)
            _toggleBtn.IsVisible = ShowMenuToggle;
        else if (change.Property == ShowFabProperty)
            _fabButton.IsVisible = ShowFab;
        else if (change.Property == FabIconProperty)
            _fabIconControl.Kind = FabIcon;
        else if (change.Property == FabTextProperty)
            _fabLabel.Text = FabText;
        else if (change.Property == FooterContentProperty)
            _footerHost.Content = FooterContent;
    }

    private void RebuildItems()
    {
        _itemsHost.Children.Clear();
        _slots.Clear();

        if (ItemsSource is not { Count: > 0 } items)
        {
            _activeIndicator.IsVisible = false;
            return;
        }

        _activeIndicator.IsVisible = true;
        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            var item = items[i];

            var icon = new M3Icon
            {
                Kind = item.IconKind,
                Size = 20,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 8, 0, 0)
            };

            Control iconHost = icon;
            if (item.BadgeCount.HasValue || item.ShowBadgeDot)
            {
                iconHost = new M3Badge
                {
                    Count = item.BadgeCount,
                    IsDot = item.ShowBadgeDot && !item.BadgeCount.HasValue,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 8, 0, 0),
                    Content = icon
                };
                icon.Margin = new Thickness(0);
            }

            var collapsedCap = new TextBlock
            {
                Text = item.ShortLabel ?? item.Label,
                MaxWidth = 54,
                TextTrimming = TextTrimming.CharacterEllipsis,
                FontSize = 10.5,
                FontWeight = FontWeight.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 4)
            };

            var col0Panel = new Panel { VerticalAlignment = VerticalAlignment.Stretch, Children = { iconHost, collapsedCap } };

            var expandedLbl = new TextBlock
            {
                Text = item.Label,
                FontSize = 13.5,
                FontWeight = FontWeight.SemiBold,
                Opacity = 0,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 12, 0)
            };
            Grid.SetColumn(expandedLbl, 1);

            var grid = new Grid
            {
                ColumnDefinitions = ColumnDefinitions.Parse("56,*"),
                VerticalAlignment = VerticalAlignment.Stretch,
                Children = { col0Panel, expandedLbl }
            };

            var hover = M3StateLayerHelper.Create(new CornerRadius(22));
            hover.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3StateHover"));

            var ripple = new M3RippleLayer { ClipCornerRadius = new CornerRadius(22) };
            ripple.Bind(M3RippleLayer.RippleBrushProperty, this.GetResourceObservable("M3OnSurface"));

            var root = new Border
            {
                Height = ItemRowHeight,
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(22),
                ClipToBounds = true,
                Cursor = M3Cursors.Hand,
                RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                Child = new Panel { Children = { hover, ripple, grid } }
            };
            ToolTip.SetTip(root, item.Label);
            ripple.HostControl = root;

            root.PointerEntered += (_, _) => hover.Opacity = 1;
            root.PointerExited += (_, _) => hover.Opacity = 0;
            root.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(root).Properties.IsLeftButtonPressed) return;
                SelectedIndex = idx;
                item.Command?.Execute(item.Tag);
                e.Handled = true;
            };

            _slots.Add(new RailSlot
            {
                Root = root,
                HoverLayer = hover,
                Ripple = ripple,
                Icon = icon,
                IconHost = iconHost,
                CollapsedCaption = collapsedCap,
                ExpandedLabel = expandedLbl
            });
            _itemsHost.Children.Add(root);
        }

        SyncTargets(snap: true);
        InvalidateMeasure();
    }

    private void SyncTargets(bool snap)
    {
        int count = _slots.Count;
        int index = count > 0 ? Math.Clamp(SelectedIndex, 0, count - 1) : 0;
        double targetExpand = IsExpanded ? 1.0 : 0.0;

        for (int i = 0; i < count; i++)
        {
            bool sel = i == index;
            var slot = _slots[i];
            slot.Icon.IsFilled = sel;
            M3BrushBind.SetResource(slot.Icon, M3Icon.ForegroundProperty, this, sel ? "M3OnSecondaryContainer" : "M3OnSurfaceVariant");
            var lblKey = sel ? "M3OnSurface" : "M3OnSurfaceVariant";
            M3BrushBind.SetResource(slot.CollapsedCaption, TextBlock.ForegroundProperty, this, lblKey);
            M3BrushBind.SetResource(slot.ExpandedLabel, TextBlock.ForegroundProperty, this, sel ? "M3OnSecondaryContainer" : "M3OnSurfaceVariant");
        }

        _ySolver.ConfigureForCurrentScheme(0.68, 540, 0.92, 920);
        _expandSolver.ConfigureForCurrentScheme(0.76, 420, 0.92, 740);
        _iconBounceSolver.ConfigureForCurrentScheme(0.54, 780, 0.90, 1200);

        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _ySolver.Snap(index);
            _expandSolver.Snap(targetExpand);
            _iconBounceSolver.Snap(1.0);
            ApplyVisualState();
            InvalidateMeasure();
            return;
        }

        if (Math.Abs(_ySolver.Target - index) > 0.01)
        {
            _ySolver.SetTarget(index);
            _iconBounceSolver.Snap(0.82);
            _iconBounceSolver.SetTarget(1.0);
        }

        _expandSolver.SetTarget(targetExpand);
        _loop.Start();
    }

    private bool OnAnimationFrame(double dt, TimeSpan _)
    {
        bool movingY = _ySolver.Step(dt);
        bool movingExpand = _expandSolver.Step(dt);
        bool movingBounce = _iconBounceSolver.Step(dt);

        ApplyVisualState();
        if (movingExpand) InvalidateMeasure();
        return movingY || movingExpand || movingBounce;
    }

    private void ApplyVisualState()
    {
        double t = Math.Clamp(_expandSolver.Value, 0, 1.08);
        double expandVisual = Math.Clamp(t, 0, 1);

        double railWidth = CollapsedRailWidth + (ExpandedRailWidth - CollapsedRailWidth) * t;
        double itemWidth = CollapsedPillWidth + (ExpandedPillWidth - CollapsedPillWidth) * t;

        _railBorder.Width = Math.Max(CollapsedRailWidth, railWidth);
        _fabButton.Width = Math.Max(CollapsedPillWidth, itemWidth);
        _fabButton.CornerRadius = new CornerRadius(16.0 + 8.0 * expandVisual);

        _menuIconClosed.Opacity = Math.Clamp(1.0 - expandVisual * 1.4, 0, 1);
        _menuIconOpen.Opacity = Math.Clamp((expandVisual - 0.25) / 0.65, 0, 1);

        double expandedAlpha = Math.Clamp((expandVisual - 0.20) / 0.62, 0, 1);
        double collapsedAlpha = Math.Clamp(1.0 - expandVisual * 2.2, 0, 1);

        _brandHeader.Opacity = expandedAlpha;
        _fabLabel.Opacity = expandedAlpha;

        double pillHeight = 32.0 + (44.0 - 32.0) * expandVisual;
        double offsetInRow = 2.0 + ((ItemRowHeight - 44.0) * 0.5 - 2.0) * expandVisual;
        double pillTop = _ySolver.Value * ItemStride + offsetInRow;
        double stretchY = 1.0 + Math.Min(0.14, Math.Abs(_ySolver.Velocity) * 0.016);

        _activeIndicator.Width = Math.Max(CollapsedPillWidth, itemWidth);
        _activeIndicator.Height = pillHeight;
        _activeIndicator.CornerRadius = new CornerRadius(pillHeight * 0.5);
        Canvas.SetTop(_activeIndicator, pillTop);
        _activeIndicator.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        _activeIndicator.RenderTransform = new ScaleTransform(1.0, stretchY);

        int activeIndex = _slots.Count > 0 ? Math.Clamp(SelectedIndex, 0, _slots.Count - 1) : -1;
        double iconShiftY = 9.0 * expandVisual;
        double labelSlideX = -8.0 * (1.0 - expandedAlpha);

        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            double s = i == activeIndex ? _iconBounceSolver.Value : 1.0;
            slot.Root.RenderTransform = new ScaleTransform(s, s);
            slot.IconHost.RenderTransform = new TranslateTransform(0, iconShiftY);
            slot.CollapsedCaption.Opacity = collapsedAlpha;
            slot.ExpandedLabel.Opacity = expandedAlpha;
            slot.ExpandedLabel.RenderTransform = new TranslateTransform(labelSlideX, 0);
        }
    }
}
