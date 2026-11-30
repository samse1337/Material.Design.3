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

public enum M3NavigationLabelBehavior
{
    Always,
    OnlySelected,
    Never
}

/// <summary>
/// Official Material Design 3 Bottom Navigation Bar with 120Hz spring sliding active pill indicator,
/// Outlined↔Filled icon toggle, optional badges, and configurable label behavior.
/// </summary>
public sealed class M3NavigationBar : Control
{
    public static readonly StyledProperty<IList<M3NavigationItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3NavigationBar, IList<M3NavigationItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3NavigationBar, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<M3NavigationLabelBehavior> LabelBehaviorProperty =
        AvaloniaProperty.Register<M3NavigationBar, M3NavigationLabelBehavior>(nameof(LabelBehavior), M3NavigationLabelBehavior.Always);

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

    public M3NavigationLabelBehavior LabelBehavior
    {
        get => GetValue(LabelBehaviorProperty);
        set => SetValue(LabelBehaviorProperty, value);
    }

    private sealed record NavSlot(Border Root, Border Pill, Border StateLayer, M3RippleLayer Ripple, M3Icon Icon, TextBlock Label, M3SpringSolver PillWidthSolver);

    private readonly Border _bar;
    private readonly Grid _grid;
    private readonly List<NavSlot> _slots = [];
    private readonly M3CollectionObserver _itemsObserver;
    private readonly M3VsyncLoop _loop;

    public M3NavigationBar()
    {
        _grid = new Grid { Height = 80 };
        _bar = new Border
        {
            Height = 80,
            Padding = new Thickness(8, 0),
            BorderThickness = new Thickness(0, 1, 0, 0),
            Child = _grid
        };
        _bar.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainer"));
        _bar.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        VisualChildren.Add(_bar);
        LogicalChildren.Add(_bar);
        _itemsObserver = new M3CollectionObserver(Rebuild);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _bar.Measure(availableSize);
        return _bar.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _bar.Arrange(new Rect(finalSize));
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
        if (change.Property == ItemsSourceProperty)
        {
            _itemsObserver.Attach(ItemsSource);
            Rebuild();
        }
        else if (change.Property == SelectedIndexProperty || change.Property == LabelBehaviorProperty)
            UpdateStates(snap: false);
    }

    private void Rebuild()
    {
        _grid.Children.Clear();
        _grid.ColumnDefinitions.Clear();
        _slots.Clear();

        if (ItemsSource is not { Count: > 0 } items)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            _grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var item = items[i];

            var pill = new Border
            {
                Height = 32,
                Width = 64,
                CornerRadius = new CornerRadius(16),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var icon = new M3Icon
            {
                Kind = item.IconKind,
                Size = 22,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Control iconHost = icon;
            if (item.BadgeCount.HasValue || item.ShowBadgeDot)
            {
                iconHost = new M3Badge
                {
                    Count = item.BadgeCount,
                    IsDot = item.ShowBadgeDot && !item.BadgeCount.HasValue,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Content = icon
                };
            }

            var pillContainer = new Panel
            {
                Height = 32,
                HorizontalAlignment = HorizontalAlignment.Center,
                Children = { pill, iconHost }
            };

            var label = new TextBlock
            {
                Text = item.Label,
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };

            var stack = new StackPanel
            {
                Spacing = 4,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { pillContainer, label }
            };

            var stateLayer = M3StateLayerHelper.Create(new CornerRadius(16));
            stateLayer.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3OnSurface"));

            var ripple = new M3RippleLayer { ClipCornerRadius = new CornerRadius(16) };
            ripple.Bind(M3RippleLayer.RippleBrushProperty, this.GetResourceObservable("M3OnSurface"));

            var root = new Border
            {
                Background = Brushes.Transparent,
                Cursor = M3Cursors.Hand,
                ClipToBounds = true,
                Child = new Panel { Children = { stateLayer, ripple, stack } }
            };
            ripple.HostControl = root;

            var solver = new M3SpringSolver(0, 0.66, 620);
            var slot = new NavSlot(root, pill, stateLayer, ripple, icon, label, solver);

            root.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
            root.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
            root.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(root).Properties.IsLeftButtonPressed) return;
                SelectedIndex = idx;
                item.Command?.Execute(item.Tag);
            };

            Grid.SetColumn(root, idx);
            _slots.Add(slot);
            _grid.Children.Add(root);
        }

        UpdateStates(snap: true);
    }

    private void UpdateStates(bool snap)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            bool selected = i == SelectedIndex;
            slot.Icon.IsFilled = selected;
            M3BrushBind.SetResource(slot.Icon, M3Icon.ForegroundProperty, this, selected ? "M3OnSecondaryContainer" : "M3OnSurfaceVariant");
            M3BrushBind.SetResource(slot.Label, TextBlock.ForegroundProperty, this, selected ? "M3OnSurface" : "M3OnSurfaceVariant");
            slot.Label.FontWeight = selected ? FontWeight.SemiBold : FontWeight.Medium;

            slot.Label.IsVisible = LabelBehavior switch
            {
                M3NavigationLabelBehavior.Always => true,
                M3NavigationLabelBehavior.OnlySelected => selected,
                _ => false
            };

            M3BrushBind.SetResource(slot.Pill, Border.BackgroundProperty, this, selected ? "M3SecondaryContainer" : null, Brushes.Transparent);

            double targetW = selected ? 64.0 : 28.0;
            slot.PillWidthSolver.ConfigureForCurrentScheme(0.66, 620, 0.92, 960);
            slot.PillWidthSolver.SetTarget(targetW);

            if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
            {
                slot.PillWidthSolver.Snap(targetW);
                slot.Pill.Width = targetW;
                slot.Pill.Opacity = selected ? 1.0 : 0.0;
            }
            else
            {
                _loop.Start();
            }
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = false;
        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            moving |= slot.PillWidthSolver.Step(dt);
            slot.Pill.Width = Math.Max(20, slot.PillWidthSolver.Value);
            slot.Pill.Opacity = i == SelectedIndex ? Math.Clamp((slot.PillWidthSolver.Value - 28.0) / 36.0, 0, 1) : 0.0;
        }
        return moving;
    }
}
