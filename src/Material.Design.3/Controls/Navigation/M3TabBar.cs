using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3TabVariant
{
    Primary,
    Secondary
}

public sealed class M3TabItem
{
    public string Label { get; init; } = string.Empty;
    public M3IconKind? IconKind { get; init; }
    public int? BadgeCount { get; init; }
    public object? Tag { get; init; }

    public M3TabItem() { }

    public M3TabItem(string label, M3IconKind? iconKind = null, int? badgeCount = null, object? tag = null)
    {
        Label = label;
        IconKind = iconKind;
        BadgeCount = badgeCount;
        Tag = tag;
    }
}

/// <summary>
/// Official Material Design 3 Tabs (Primary &amp; Secondary) with 120Hz spring-interpolated
/// sliding active indicator bar, Outlined↔Filled icons, and optional badges.
/// </summary>
public sealed class M3TabBar : Control
{
    public static readonly StyledProperty<IList<M3TabItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3TabBar, IList<M3TabItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3TabBar, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<M3TabVariant> VariantProperty =
        AvaloniaProperty.Register<M3TabBar, M3TabVariant>(nameof(Variant), M3TabVariant.Primary);

    public IList<M3TabItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public M3TabVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    private sealed record TabSlot(Border TabBox, Border StateLayer, M3RippleLayer Ripple, M3Icon Icon, TextBlock Label, StackPanel InnerStack);

    private readonly Border _container;
    private readonly Grid _tabsGrid;
    private readonly Border _indicator;
    private readonly List<TabSlot> _slots = [];
    private readonly M3CollectionObserver _itemsObserver;
    private readonly M3SpringSolver _xSolver = new(0, 0.70, 580);
    private readonly M3SpringSolver _wSolver = new(60, 0.74, 540);
    private readonly M3VsyncLoop _loop;
    private bool _snappedOnce;

    public M3TabBar()
    {
        _tabsGrid = new Grid();
        _tabsGrid.LayoutUpdated += (_, _) => UpdateIndicatorTarget(snap: !_snappedOnce);

        _indicator = new Border
        {
            Height = 3,
            CornerRadius = new CornerRadius(1.5, 1.5, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom
        };
        _indicator.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Primary"));

        var indicatorCanvas = new Canvas { IsHitTestVisible = false, Children = { _indicator } };
        var divider = new M3Divider { VerticalAlignment = VerticalAlignment.Bottom };

        var hostPanel = new Grid { Children = { _tabsGrid, divider, indicatorCanvas } };
        _container = new Border { Child = hostPanel };
        _container.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Surface"));

        VisualChildren.Add(_container);
        LogicalChildren.Add(_container);
        _itemsObserver = new M3CollectionObserver(Rebuild);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _container.Measure(availableSize);
        return _container.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _container.Arrange(new Rect(finalSize));
        UpdateIndicatorTarget(snap: !_snappedOnce);
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _itemsObserver.Reattach();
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
        if (change.Property == ItemsSourceProperty || change.Property == VariantProperty)
        {
            if (change.Property == ItemsSourceProperty)
                _itemsObserver.Attach(ItemsSource);
            Rebuild();
        }
        else if (change.Property == SelectedIndexProperty)
        {
            UpdateStates();
            UpdateIndicatorTarget(snap: false);
        }
    }

    private void Rebuild()
    {
        _tabsGrid.Children.Clear();
        _tabsGrid.ColumnDefinitions.Clear();
        _slots.Clear();
        _snappedOnce = false;

        if (ItemsSource is not { Count: > 0 } items)
            return;

        bool isPrimary = Variant == M3TabVariant.Primary;
        _indicator.Height = isPrimary ? 3.0 : 2.0;
        _indicator.CornerRadius = isPrimary ? new CornerRadius(1.5, 1.5, 0, 0) : new CornerRadius(0);

        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            var item = items[i];
            _tabsGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));

            var icon = new M3Icon
            {
                Kind = item.IconKind ?? M3IconKind.Home,
                Size = 20,
                IsVisible = item.IconKind.HasValue,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var label = new TextBlock
            {
                Text = item.Label,
                FontSize = 14,
                FontWeight = FontWeight.Medium,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var innerStack = new StackPanel
            {
                Orientation = isPrimary ? Orientation.Vertical : Orientation.Horizontal,
                Spacing = isPrimary ? 4 : 8,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { icon, label }
            };

            Control contentControl = innerStack;
            if (item.BadgeCount.HasValue)
            {
                contentControl = new M3Badge
                {
                    Count = item.BadgeCount,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Content = innerStack
                };
            }

            var stateLayer = M3StateLayerHelper.Create();
            stateLayer.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Primary"));
            var ripple = new M3RippleLayer();
            ripple.Bind(M3RippleLayer.RippleBrushProperty, this.GetResourceObservable("M3Primary"));

            var tabBox = new Border
            {
                Height = (isPrimary && item.IconKind.HasValue) ? 64 : 48,
                Background = Brushes.Transparent,
                Cursor = M3Cursors.Hand,
                ClipToBounds = true,
                Child = new Panel { Children = { stateLayer, ripple, contentControl } }
            };
            ripple.HostControl = tabBox;

            tabBox.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
            tabBox.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
            tabBox.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(tabBox).Properties.IsLeftButtonPressed) return;
                SelectedIndex = idx;
            };

            Grid.SetColumn(tabBox, idx);
            _slots.Add(new TabSlot(tabBox, stateLayer, ripple, icon, label, innerStack));
            _tabsGrid.Children.Add(tabBox);
        }

        UpdateStates();
        InvalidateMeasure();
    }

    private void UpdateStates()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            bool sel = i == SelectedIndex;
            var slot = _slots[i];
            slot.Icon.IsFilled = sel;
            string fgKey = sel ? "M3Primary" : "M3OnSurfaceVariant";
            M3BrushBind.SetResource(slot.Icon, M3Icon.ForegroundProperty, this, fgKey);
            M3BrushBind.SetResource(slot.Label, TextBlock.ForegroundProperty, this, fgKey);
            slot.Label.FontWeight = sel ? FontWeight.SemiBold : FontWeight.Medium;
        }
    }

    private void UpdateIndicatorTarget(bool snap)
    {
        if (SelectedIndex < 0 || SelectedIndex >= _slots.Count) return;
        var slot = _slots[SelectedIndex];
        double tabX = slot.TabBox.Bounds.X;
        double tabW = slot.TabBox.Bounds.Width;
        double tabH = slot.TabBox.Bounds.Height;
        if (tabW <= 2) return;

        double targetW = Variant == M3TabVariant.Primary
            ? Math.Clamp(slot.InnerStack.Bounds.Width > 10 ? slot.InnerStack.Bounds.Width + 12 : tabW * 0.42, 28, tabW - 12)
            : tabW;
        double targetX = tabX + (tabW - targetW) * 0.5;

        Canvas.SetTop(_indicator, Math.Max(0, tabH - _indicator.Height));
        _xSolver.ConfigureForCurrentScheme(0.70, 580, 0.92, 920);
        _wSolver.ConfigureForCurrentScheme(0.74, 540, 0.92, 920);

        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _xSolver.Snap(targetX);
            _wSolver.Snap(targetW);
            _indicator.Width = targetW;
            Canvas.SetLeft(_indicator, targetX);
            _snappedOnce = true;
        }
        else
        {
            _xSolver.SetTarget(targetX);
            _wSolver.SetTarget(targetW);
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool mx = _xSolver.Step(dt);
        bool mw = _wSolver.Step(dt);
        _indicator.Width = Math.Max(20, _wSolver.Value);
        Canvas.SetLeft(_indicator, _xSolver.Value);
        return mx || mw;
    }
}
