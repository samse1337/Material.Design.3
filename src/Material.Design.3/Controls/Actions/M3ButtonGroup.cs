using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3ButtonGroupStyle
{
    Standard,
    Connected
}

public enum M3SelectionMode
{
    None,
    Single,
    Multiple
}

public sealed class M3ButtonGroupItem
{
    public string Label { get; init; } = string.Empty;
    public M3IconKind? IconKind { get; init; }
    public object? Tag { get; init; }

    public M3ButtonGroupItem() { }

    public M3ButtonGroupItem(string label, M3IconKind? iconKind = null, object? tag = null)
    {
        Label = label;
        IconKind = iconKind;
        Tag = tag;
    }
}

/// <summary>
/// Material Design 3 Expressive Button Group supporting Standard and Connected layouts,
/// XS–XL size scale, None/Single/Multiple selection, and spring corner-radius &amp; width squeeze.
/// </summary>
public sealed class M3ButtonGroup : Control
{
    public static readonly StyledProperty<IList<M3ButtonGroupItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3ButtonGroup, IList<M3ButtonGroupItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<M3ButtonGroupStyle> GroupStyleProperty =
        AvaloniaProperty.Register<M3ButtonGroup, M3ButtonGroupStyle>(nameof(GroupStyle), M3ButtonGroupStyle.Connected);

    public static readonly StyledProperty<M3SelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<M3ButtonGroup, M3SelectionMode>(nameof(SelectionMode), M3SelectionMode.Single);

    public static readonly StyledProperty<M3ButtonSize> SizeProperty =
        AvaloniaProperty.Register<M3ButtonGroup, M3ButtonSize>(nameof(Size), M3ButtonSize.Small);

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3ButtonGroup, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public IList<M3ButtonGroupItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public M3ButtonGroupStyle GroupStyle
    {
        get => GetValue(GroupStyleProperty);
        set => SetValue(GroupStyleProperty, value);
    }

    public M3SelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    public M3ButtonSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public IReadOnlySet<int> SelectedIndices => _selectedIndices;
    public event EventHandler<int>? ItemClicked;
    public event EventHandler? SelectionChanged;

    private sealed class ButtonSlot
    {
        public required Border Root { get; init; }
        public required Border StateLayer { get; init; }
        public required M3RippleLayer Ripple { get; init; }
        public required M3Icon Icon { get; init; }
        public required TextBlock Text { get; init; }
        public required M3SpringSolver RadiusSolver { get; init; }
        public required M3SpringSolver ScaleSolver { get; init; }
        public bool IsHovered { get; set; }
        public bool IsPressed { get; set; }
    }

    private readonly StackPanel _host;
    private readonly List<ButtonSlot> _slots = [];
    private readonly HashSet<int> _selectedIndices = [0];
    private readonly M3VsyncLoop _loop;
    private INotifyCollectionChanged? _collection;

    public M3ButtonGroup()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        _host = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2 };
        VisualChildren.Add(_host);
        LogicalChildren.Add(_host);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    public void SetSelectedIndices(IEnumerable<int> indices)
    {
        _selectedIndices.Clear();
        foreach (int idx in indices)
            _selectedIndices.Add(idx);
        UpdateStates(snap: false);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _host.Measure(availableSize);
        return _host.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _host.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        DetachCollection();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            AttachCollection(ItemsSource);
            Rebuild();
        }
        else if (change.Property == GroupStyleProperty || change.Property == SizeProperty)
        {
            Rebuild();
        }
        else if (change.Property == SelectionModeProperty)
        {
            if (SelectionMode == M3SelectionMode.Single)
            {
                _selectedIndices.Clear();
                if (SelectedIndex >= 0) _selectedIndices.Add(SelectedIndex);
            }
            UpdateStates(snap: false);
        }
        else if (change.Property == SelectedIndexProperty)
        {
            if (SelectionMode == M3SelectionMode.Single)
            {
                _selectedIndices.Clear();
                if (SelectedIndex >= 0) _selectedIndices.Add(SelectedIndex);
            }
            UpdateStates(snap: false);
        }
    }

    private void AttachCollection(IList<M3ButtonGroupItem>? list)
    {
        DetachCollection();
        if (list is INotifyCollectionChanged obs)
        {
            _collection = obs;
            _collection.CollectionChanged += OnCollectionChanged;
        }
    }

    private void DetachCollection()
    {
        if (_collection is not null)
        {
            _collection.CollectionChanged -= OnCollectionChanged;
            _collection = null;
        }
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Rebuild();

    private (double H, double PadX, double Font, double IconSz, double OuterR, double InnerR, double SelectedR) GetMetrics()
    {
        double h = Size switch
        {
            M3ButtonSize.ExtraSmall => 32,
            M3ButtonSize.Medium => 48,
            M3ButtonSize.Large => 56,
            M3ButtonSize.ExtraLarge => 68,
            _ => 40
        };
        double outer = h * 0.5;
        double inner = GroupStyle == M3ButtonGroupStyle.Connected ? 6.0 : h * 0.5;
        double selR = h * 0.5;
        double font = Size switch
        {
            M3ButtonSize.ExtraSmall => 12,
            M3ButtonSize.Medium => 15,
            M3ButtonSize.Large => 16,
            M3ButtonSize.ExtraLarge => 18,
            _ => 13.5
        };
        return (h, h * 0.42, font, Math.Clamp(h * 0.44, 16, 24), outer, inner, selR);
    }

    private void Rebuild()
    {
        _host.Children.Clear();
        _slots.Clear();
        _host.Spacing = GroupStyle == M3ButtonGroupStyle.Connected ? 2.0 : 8.0;

        if (ItemsSource is not { Count: > 0 } items)
            return;

        var metrics = GetMetrics();
        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            var item = items[i];

            var stateLayer = M3StateLayerHelper.Create();
            var ripple = new M3RippleLayer();
            var icon = new M3Icon
            {
                Kind = item.IconKind ?? M3IconKind.Check,
                Size = metrics.IconSz,
                IsVisible = item.IconKind.HasValue,
                VerticalAlignment = VerticalAlignment.Center
            };
            var text = new TextBlock
            {
                Text = item.Label,
                FontSize = metrics.Font,
                FontWeight = FontWeight.Medium,
                VerticalAlignment = VerticalAlignment.Center
            };

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                Margin = new Thickness(metrics.PadX, 0),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { icon, text }
            };

            var root = new Border
            {
                Height = metrics.H,
                ClipToBounds = true,
                Cursor = M3Cursors.Hand,
                RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                Child = new Panel { Children = { stateLayer, ripple, row } }
            };
            ripple.HostControl = root;

            var slot = new ButtonSlot
            {
                Root = root,
                StateLayer = stateLayer,
                Ripple = ripple,
                Icon = icon,
                Text = text,
                RadiusSolver = new M3SpringSolver(0, 0.65, 580),
                ScaleSolver = new M3SpringSolver(1.0, 0.62, 620)
            };

            root.PointerEntered += (_, _) =>
            {
                slot.IsHovered = true;
                UpdateSlotAppearance(idx, slot, snap: false);
            };
            root.PointerExited += (_, _) =>
            {
                slot.IsHovered = false;
                slot.IsPressed = false;
                UpdateSlotAppearance(idx, slot, snap: false);
            };
            root.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(root).Properties.IsLeftButtonPressed) return;
                slot.IsPressed = true;
                UpdateSlotAppearance(idx, slot, snap: false);
            };
            root.PointerReleased += (_, _) =>
            {
                bool wasPressed = slot.IsPressed;
                slot.IsPressed = false;
                if (wasPressed && slot.IsHovered)
                    HandleItemClick(idx);
                else
                    UpdateSlotAppearance(idx, slot, snap: false);
            };

            _slots.Add(slot);
            _host.Children.Add(root);
        }

        UpdateStates(snap: true);
        InvalidateMeasure();
    }

    private void HandleItemClick(int idx)
    {
        ItemClicked?.Invoke(this, idx);
        if (SelectionMode == M3SelectionMode.Single)
        {
            SelectedIndex = idx;
            _selectedIndices.Clear();
            _selectedIndices.Add(idx);
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
        else if (SelectionMode == M3SelectionMode.Multiple)
        {
            if (!_selectedIndices.Add(idx))
                _selectedIndices.Remove(idx);
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
        UpdateStates(snap: false);
    }

    private void UpdateStates(bool snap)
    {
        for (int i = 0; i < _slots.Count; i++)
            UpdateSlotAppearance(i, _slots[i], snap);
    }

    private void UpdateSlotAppearance(int idx, ButtonSlot slot, bool snap)
    {
        bool selected = SelectionMode != M3SelectionMode.None && _selectedIndices.Contains(idx);
        string bgKey = selected ? "M3Primary" : "M3SecondaryContainer";
        string fgKey = selected ? "M3OnPrimary" : "M3OnSecondaryContainer";

        M3BrushBind.SetResource(slot.Root, Border.BackgroundProperty, this, bgKey);
        M3BrushBind.SetResource(slot.Icon, M3Icon.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(slot.Text, TextBlock.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(slot.StateLayer, Border.BackgroundProperty, this, fgKey);
        M3BrushBind.SetResource(slot.Ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);
        slot.Text.FontWeight = selected ? FontWeight.SemiBold : FontWeight.Medium;
        slot.Icon.IsFilled = selected;
        slot.StateLayer.Opacity = slot.IsPressed ? 0.12 : slot.IsHovered ? 0.08 : 0.0;

        double targetFactor = selected ? 1.0 : (slot.IsPressed ? 0.6 : 0.0);
        double targetScale = slot.IsPressed ? 0.96 : 1.0;

        slot.RadiusSolver.ConfigureForCurrentScheme(0.64, 580, 0.92, 950);
        slot.ScaleSolver.ConfigureForCurrentScheme(0.60, 620, 0.92, 980);
        slot.RadiusSolver.SetTarget(targetFactor);
        slot.ScaleSolver.SetTarget(targetScale);

        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            slot.RadiusSolver.Snap(targetFactor);
            slot.ScaleSolver.Snap(targetScale);
            ApplySlotGeometry(idx, slot);
        }
        else
        {
            _loop.Start();
        }
    }

    private void ApplySlotGeometry(int idx, ButtonSlot slot)
    {
        var metrics = GetMetrics();
        double t = Math.Clamp(slot.RadiusSolver.Value, 0.0, 1.15);
        double inner = metrics.InnerR + (metrics.SelectedR - metrics.InnerR) * t;
        double outer = metrics.OuterR;

        CornerRadius cr;
        if (_slots.Count <= 1)
            cr = new CornerRadius(outer);
        else if (idx == 0)
            cr = new CornerRadius(outer, inner, inner, outer);
        else if (idx == _slots.Count - 1)
            cr = new CornerRadius(inner, outer, outer, inner);
        else
            cr = new CornerRadius(inner);

        slot.Root.CornerRadius = cr;
        slot.StateLayer.CornerRadius = cr;
        slot.Ripple.ClipCornerRadius = cr;
        double s = Math.Max(0.85, slot.ScaleSolver.Value);
        slot.Root.RenderTransform = new ScaleTransform(s, s);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = false;
        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            moving |= slot.RadiusSolver.Step(dt);
            moving |= slot.ScaleSolver.Step(dt);
            ApplySlotGeometry(i, slot);
        }
        return moving;
    }
}
