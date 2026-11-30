using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Outlined Segmented Button supporting Single and Multiple selection
/// with animated leading checkmark and 20dp outer capsule caps.
/// </summary>
public sealed class M3SegmentedButton : Control
{
    public static readonly StyledProperty<IList<M3ButtonGroupItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3SegmentedButton, IList<M3ButtonGroupItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<M3SelectionMode> SelectionModeProperty =
        AvaloniaProperty.Register<M3SegmentedButton, M3SelectionMode>(nameof(SelectionMode), M3SelectionMode.Single);

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3SegmentedButton, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public IList<M3ButtonGroupItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public M3SelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public IReadOnlySet<int> SelectedIndices => _selectedIndices;
    public event EventHandler? SelectionChanged;

    private sealed record SegmentSlot(Border Box, Border StateLayer, M3RippleLayer Ripple, M3Icon Check, M3Icon CustomIcon, TextBlock Text);

    private readonly Border _frame;
    private readonly StackPanel _host;
    private readonly List<SegmentSlot> _slots = [];
    private readonly HashSet<int> _selectedIndices = [0];
    private readonly M3CollectionObserver _itemsObserver;

    public M3SegmentedButton()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        _host = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 0 };
        var outerOutline = new Border
        {
            CornerRadius = new CornerRadius(20),
            BorderThickness = new Thickness(1),
            IsHitTestVisible = false
        };
        outerOutline.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        _frame = new Border
        {
            Height = 40,
            CornerRadius = new CornerRadius(20),
            ClipToBounds = true,
            Child = new Panel { Children = { _host, outerOutline } }
        };
        VisualChildren.Add(_frame);
        LogicalChildren.Add(_frame);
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

    public void SetSelectedIndices(IEnumerable<int> indices)
    {
        _selectedIndices.Clear();
        foreach (int idx in indices) _selectedIndices.Add(idx);
        UpdateStates();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _frame.Measure(availableSize);
        return _frame.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _frame.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            _itemsObserver.Attach(ItemsSource);
            Rebuild();
        }
        else if (change.Property == SelectionModeProperty)
        {
            if (SelectionMode == M3SelectionMode.Single)
            {
                _selectedIndices.Clear();
                if (SelectedIndex >= 0) _selectedIndices.Add(SelectedIndex);
            }
            UpdateStates();
        }
        else if (change.Property == SelectedIndexProperty && SelectionMode == M3SelectionMode.Single)
        {
            _selectedIndices.Clear();
            if (SelectedIndex >= 0) _selectedIndices.Add(SelectedIndex);
            UpdateStates();
        }
    }

    private void Rebuild()
    {
        _host.Children.Clear();
        _slots.Clear();

        if (ItemsSource is not { Count: > 0 } items)
            return;

        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            var item = items[i];
            var stateLayer = M3StateLayerHelper.Create();
            var ripple = new M3RippleLayer();
            var check = new M3Icon { Kind = M3IconKind.Check, Size = 16, StrokeThickness = 2.2, IsVisible = false, VerticalAlignment = VerticalAlignment.Center };
            var customIcon = new M3Icon
            {
                Kind = item.IconKind ?? M3IconKind.Home,
                Size = 16,
                IsVisible = item.IconKind.HasValue,
                VerticalAlignment = VerticalAlignment.Center
            };
            var text = new TextBlock
            {
                Text = item.Label,
                FontSize = 13,
                FontWeight = FontWeight.Medium,
                VerticalAlignment = VerticalAlignment.Center
            };

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(16, 0),
                Children = { check, customIcon, text }
            };

            var box = new Border
            {
                Height = 40,
                MinWidth = 72,
                BorderThickness = i > 0 ? new Thickness(1, 0, 0, 0) : new Thickness(0),
                Cursor = M3Cursors.Hand,
                Child = new Panel { Children = { stateLayer, ripple, row } }
            };
            box.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
            ripple.HostControl = box;

            var slot = new SegmentSlot(box, stateLayer, ripple, check, customIcon, text);
            box.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
            box.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
            box.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(box).Properties.IsLeftButtonPressed) return;
                stateLayer.Opacity = 0.12;
                if (SelectionMode == M3SelectionMode.Single)
                {
                    SelectedIndex = idx;
                    _selectedIndices.Clear();
                    _selectedIndices.Add(idx);
                }
                else if (SelectionMode == M3SelectionMode.Multiple)
                {
                    if (!_selectedIndices.Add(idx))
                        _selectedIndices.Remove(idx);
                }
                UpdateStates();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            };
            box.PointerReleased += (_, _) => stateLayer.Opacity = 0.08;

            _slots.Add(slot);
            _host.Children.Add(box);
        }

        UpdateStates();
        InvalidateMeasure();
    }

    private void UpdateStates()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            bool selected = _selectedIndices.Contains(i);
            var item = ItemsSource is not null && i < ItemsSource.Count ? ItemsSource[i] : null;

            M3BrushBind.SetResource(slot.Box, Border.BackgroundProperty, this, selected ? "M3SecondaryContainer" : null, Brushes.Transparent);

            string fgKey = selected ? "M3OnSecondaryContainer" : "M3OnSurface";
            M3BrushBind.SetResource(slot.Text, TextBlock.ForegroundProperty, this, fgKey);
            slot.Text.FontWeight = selected ? FontWeight.SemiBold : FontWeight.Medium;
            M3BrushBind.SetResource(slot.Check, M3Icon.ForegroundProperty, this, fgKey);
            M3BrushBind.SetResource(slot.CustomIcon, M3Icon.ForegroundProperty, this, fgKey);
            M3BrushBind.SetResource(slot.StateLayer, Border.BackgroundProperty, this, fgKey);
            M3BrushBind.SetResource(slot.Ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);
            slot.Check.IsVisible = selected;
            slot.CustomIcon.IsVisible = !selected && item?.IconKind.HasValue == true;
        }
    }
}
