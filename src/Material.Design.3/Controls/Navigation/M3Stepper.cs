using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3StepState
{
    Pending,
    Active,
    Completed,
    Error
}

public sealed class M3StepItem : INotifyPropertyChanged
{
    private M3StepState? _state;

    public string Title { get; init; } = string.Empty;
    public string? Subtitle { get; init; }
    public M3IconKind? IconKind { get; init; }
    public bool IsOptional { get; init; }

    public M3StepState? State
    {
        get => _state;
        set
        {
            if (_state == value)
                return;
            _state = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(State)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public M3StepItem() { }

    public M3StepItem(string title, string? subtitle = null, M3IconKind? iconKind = null, bool isOptional = false, M3StepState? state = null)
    {
        Title = title;
        Subtitle = subtitle;
        IconKind = iconKind;
        IsOptional = isOptional;
        _state = state;
    }
}

/// <summary>
/// Material Design 3 Multi-Step Stepper (Horizontal &amp; Vertical) featuring 28dp step badges,
/// Pending/Active/Completed/Error states, optional step tags, and 120Hz spring connector progress.
/// </summary>
public sealed class M3Stepper : Control
{
    public static readonly StyledProperty<IList<M3StepItem>?> StepsProperty =
        AvaloniaProperty.Register<M3Stepper, IList<M3StepItem>?>(nameof(Steps));

    public static readonly StyledProperty<int> ActiveStepIndexProperty =
        AvaloniaProperty.Register<M3Stepper, int>(nameof(ActiveStepIndex), 0, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<M3Stepper, Orientation>(nameof(Orientation), Orientation.Horizontal);

    public static readonly StyledProperty<bool> AllowStepClickProperty =
        AvaloniaProperty.Register<M3Stepper, bool>(nameof(AllowStepClick), true);

    public IList<M3StepItem>? Steps
    {
        get => GetValue(StepsProperty);
        set => SetValue(StepsProperty, value);
    }

    public int ActiveStepIndex
    {
        get => GetValue(ActiveStepIndexProperty);
        set => SetValue(ActiveStepIndexProperty, value);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public bool AllowStepClick
    {
        get => GetValue(AllowStepClickProperty);
        set => SetValue(AllowStepClickProperty, value);
    }

    public event EventHandler<int>? StepChanged;

    private sealed record StepSlot(
        Border ClickRoot,
        Border HoverLayer,
        Border Badge,
        TextBlock NumberText,
        M3Icon Icon,
        TextBlock TitleText,
        TextBlock SubtitleText,
        Border? ConnectorTrack,
        Border? ConnectorFill,
        ScaleTransform? ConnectorScale);

    private readonly Grid _hostGrid;
    private readonly List<StepSlot> _slots = [];
    private readonly List<M3StepItem> _trackedItems = [];
    private readonly M3CollectionObserver _stepsObserver;
    private readonly M3SpringSolver _progressSolver = new(0.0, 0.78, 420);
    private readonly M3VsyncLoop _loop;

    public M3Stepper()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;

        _hostGrid = new Grid();
        VisualChildren.Add(_hostGrid);
        LogicalChildren.Add(_hostGrid);
        _stepsObserver = new M3CollectionObserver(Rebuild);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    public void Refresh() =>
        SyncStates(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);

    public void NextStep()
    {
        GoToStep(ActiveStepIndex + 1);
    }

    public void PreviousStep()
    {
        GoToStep(ActiveStepIndex - 1);
    }

    public void GoToStep(int index)
    {
        int count = Steps?.Count ?? 0;
        if (count <= 0)
            return;

        int clamped = Math.Clamp(index, 0, count - 1);
        if (clamped == ActiveStepIndex)
            return;

        ActiveStepIndex = clamped;
    }

    public M3StepState GetEffectiveState(int index)
    {
        if (Steps is not { } steps || index < 0 || index >= steps.Count)
            return M3StepState.Pending;

        if (steps[index].State.HasValue)
            return steps[index].State!.Value;

        if (index < ActiveStepIndex)
            return M3StepState.Completed;
        if (index == ActiveStepIndex)
            return M3StepState.Active;
        return M3StepState.Pending;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _hostGrid.Measure(availableSize);
        return _hostGrid.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _hostGrid.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _stepsObserver.Reattach();
        foreach (var item in _trackedItems)
        {
            item.PropertyChanged -= OnStepItemPropertyChanged;
            item.PropertyChanged += OnStepItemPropertyChanged;
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _stepsObserver.Detach();
        foreach (var item in _trackedItems)
            item.PropertyChanged -= OnStepItemPropertyChanged;
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StepsProperty || change.Property == OrientationProperty || change.Property == AllowStepClickProperty)
        {
            if (change.Property == StepsProperty)
                _stepsObserver.Attach(Steps);
            Rebuild();
        }
        else if (change.Property == ActiveStepIndexProperty)
        {
            int count = Steps?.Count ?? 0;
            if (count > 0)
            {
                int clamped = Math.Clamp(ActiveStepIndex, 0, count - 1);
                if (clamped != ActiveStepIndex)
                {
                    ActiveStepIndex = clamped;
                    return;
                }
            }
            SyncStates(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
            StepChanged?.Invoke(this, ActiveStepIndex);
        }
    }

    private void OnStepItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(M3StepItem.State))
            Refresh();
    }

    private void Rebuild()
    {
        foreach (var prev in _trackedItems)
            prev.PropertyChanged -= OnStepItemPropertyChanged;
        _trackedItems.Clear();

        _hostGrid.Children.Clear();
        _hostGrid.ColumnDefinitions.Clear();
        _hostGrid.RowDefinitions.Clear();
        _slots.Clear();

        if (Steps is not { Count: > 0 } steps)
            return;

        foreach (var item in steps)
        {
            item.PropertyChanged += OnStepItemPropertyChanged;
            _trackedItems.Add(item);
        }

        bool isHorizontal = Orientation == Orientation.Horizontal;

        if (isHorizontal)
        {
            for (int i = 0; i < steps.Count; i++)
            {
                _hostGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                if (i < steps.Count - 1)
                    _hostGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            }
        }
        else
        {
            for (int i = 0; i < steps.Count; i++)
                _hostGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }

        for (int i = 0; i < steps.Count; i++)
        {
            int idx = i;
            var item = steps[i];

            var numberText = new TextBlock
            {
                Text = (i + 1).ToString(CultureInfo.InvariantCulture),
                FontSize = 12.5,
                FontWeight = FontWeight.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var badgeIcon = new M3Icon
            {
                Kind = item.IconKind ?? M3IconKind.Check,
                Size = 15,
                StrokeThickness = 2.2,
                IsVisible = false,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var badge = new Border
            {
                Width = 28,
                Height = 28,
                CornerRadius = new CornerRadius(14),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new Panel { Children = { numberText, badgeIcon } }
            };

            var titleText = new TextBlock
            {
                Text = item.Title,
                FontSize = 13.5,
                FontWeight = FontWeight.SemiBold
            };

            string? sub = item.Subtitle;
            if (item.IsOptional)
                sub = string.IsNullOrWhiteSpace(sub) ? "Optional" : $"{sub} \u00B7 Optional";

            var subtitleText = new TextBlock
            {
                Text = sub ?? string.Empty,
                FontSize = 11.5,
                IsVisible = !string.IsNullOrWhiteSpace(sub)
            };

            var labelStack = new StackPanel
            {
                Spacing = 1,
                VerticalAlignment = VerticalAlignment.Center,
                Children = { titleText, subtitleText }
            };

            var hover = M3StateLayerHelper.Create(new CornerRadius(12));
            M3BrushBind.SetResource(hover, Border.BackgroundProperty, this, "M3StateHover");

            var innerStepRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                Margin = new Thickness(8, 6),
                VerticalAlignment = VerticalAlignment.Center,
                Children = { badge, labelStack }
            };

            var clickRoot = new Border
            {
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(12),
                Cursor = AllowStepClick ? M3Cursors.Hand : M3Cursors.Default,
                VerticalAlignment = VerticalAlignment.Top,
                Child = new Panel { Children = { hover, innerStepRow } }
            };

            if (AllowStepClick)
            {
                clickRoot.PointerEntered += (_, _) => hover.Opacity = 1.0;
                clickRoot.PointerExited += (_, _) => hover.Opacity = 0.0;
                clickRoot.PointerPressed += (_, e) =>
                {
                    if (!e.GetCurrentPoint(clickRoot).Properties.IsLeftButtonPressed)
                        return;
                    GoToStep(idx);
                    e.Handled = true;
                };
            }

            Border? connTrack = null;
            Border? connFill = null;
            ScaleTransform? connScale = null;

            if (i < steps.Count - 1)
            {
                if (isHorizontal)
                {
                    connScale = new ScaleTransform(0, 1);
                    connFill = new Border
                    {
                        Height = 2.5,
                        CornerRadius = new CornerRadius(1.25),
                        RenderTransformOrigin = new RelativePoint(0, 0.5, RelativeUnit.Relative),
                        RenderTransform = connScale
                    };
                    M3BrushBind.SetResource(connFill, Border.BackgroundProperty, this, "M3Primary");

                    connTrack = new Border
                    {
                        Height = 2.5,
                        CornerRadius = new CornerRadius(1.25),
                        Margin = new Thickness(4, 19, 4, 0),
                        VerticalAlignment = VerticalAlignment.Top,
                        Child = connFill
                    };
                    M3BrushBind.SetResource(connTrack, Border.BackgroundProperty, this, "M3SurfaceContainerHighest");

                    Grid.SetColumn(clickRoot, i * 2);
                    _hostGrid.Children.Add(clickRoot);

                    Grid.SetColumn(connTrack, i * 2 + 1);
                    _hostGrid.Children.Add(connTrack);
                }
                else
                {
                    connScale = new ScaleTransform(1, 0);
                    connFill = new Border
                    {
                        Width = 2.5,
                        CornerRadius = new CornerRadius(1.25),
                        RenderTransformOrigin = new RelativePoint(0.5, 0, RelativeUnit.Relative),
                        RenderTransform = connScale
                    };
                    M3BrushBind.SetResource(connFill, Border.BackgroundProperty, this, "M3Primary");

                    connTrack = new Border
                    {
                        Width = 2.5,
                        Height = 24,
                        CornerRadius = new CornerRadius(1.25),
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Margin = new Thickness(21, 0, 0, 2),
                        Child = connFill
                    };
                    M3BrushBind.SetResource(connTrack, Border.BackgroundProperty, this, "M3SurfaceContainerHighest");

                    var rowStack = new StackPanel
                    {
                        Spacing = 0,
                        Children = { clickRoot, connTrack }
                    };
                    Grid.SetRow(rowStack, i);
                    _hostGrid.Children.Add(rowStack);
                }
            }
            else
            {
                if (isHorizontal)
                    Grid.SetColumn(clickRoot, i * 2);
                else
                    Grid.SetRow(clickRoot, i);
                _hostGrid.Children.Add(clickRoot);
            }

            _slots.Add(new StepSlot(clickRoot, hover, badge, numberText, badgeIcon, titleText, subtitleText, connTrack, connFill, connScale));
        }

        SyncStates(snap: true);
        InvalidateMeasure();
    }

    private void SyncStates(bool snap)
    {
        if (_slots.Count == 0 || Steps is not { Count: > 0 } steps)
            return;

        for (int i = 0; i < _slots.Count; i++)
        {
            var slot = _slots[i];
            var item = steps[i];
            var state = GetEffectiveState(i);

            string badgeBg, badgeFg, titleFg, subFg;
            switch (state)
            {
                case M3StepState.Completed:
                    badgeBg = "M3Primary";
                    badgeFg = "M3OnPrimary";
                    titleFg = "M3OnSurface";
                    subFg = "M3OnSurfaceVariant";
                    slot.Icon.Kind = M3IconKind.Check;
                    slot.Icon.IsVisible = true;
                    slot.NumberText.IsVisible = false;
                    break;
                case M3StepState.Active:
                    badgeBg = "M3Primary";
                    badgeFg = "M3OnPrimary";
                    titleFg = "M3Primary";
                    subFg = "M3OnSurfaceVariant";
                    if (item.IconKind.HasValue)
                    {
                        slot.Icon.Kind = item.IconKind.Value;
                        slot.Icon.IsVisible = true;
                        slot.NumberText.IsVisible = false;
                    }
                    else
                    {
                        slot.Icon.IsVisible = false;
                        slot.NumberText.IsVisible = true;
                    }
                    break;
                case M3StepState.Error:
                    badgeBg = "M3Error";
                    badgeFg = "M3OnError";
                    titleFg = "M3Error";
                    subFg = "M3Error";
                    slot.Icon.Kind = M3IconKind.Warning;
                    slot.Icon.IsVisible = true;
                    slot.NumberText.IsVisible = false;
                    break;
                default:
                    badgeBg = "M3SurfaceContainerHighest";
                    badgeFg = "M3OnSurfaceVariant";
                    titleFg = "M3OnSurfaceVariant";
                    subFg = "M3OnSurfaceVariant";
                    if (item.IconKind.HasValue)
                    {
                        slot.Icon.Kind = item.IconKind.Value;
                        slot.Icon.IsVisible = true;
                        slot.NumberText.IsVisible = false;
                    }
                    else
                    {
                        slot.Icon.IsVisible = false;
                        slot.NumberText.IsVisible = true;
                    }
                    break;
            }

            M3BrushBind.SetResource(slot.Badge, Border.BackgroundProperty, this, badgeBg);
            M3BrushBind.SetResource(slot.NumberText, TextBlock.ForegroundProperty, this, badgeFg);
            M3BrushBind.SetResource(slot.Icon, M3Icon.ForegroundProperty, this, badgeFg);
            M3BrushBind.SetResource(slot.TitleText, TextBlock.ForegroundProperty, this, titleFg);
            M3BrushBind.SetResource(slot.SubtitleText, TextBlock.ForegroundProperty, this, subFg);
        }

        double targetProgress = Math.Clamp(ActiveStepIndex, 0, Math.Max(0, _slots.Count - 1));
        _progressSolver.ConfigureForCurrentScheme(0.76, 440, 0.92, 680);
        _progressSolver.SetTarget(targetProgress);

        if (snap)
        {
            _progressSolver.Snap(targetProgress);
            ApplyConnectorProgress(targetProgress);
        }
        else
        {
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _progressSolver.Step(dt);
        ApplyConnectorProgress(_progressSolver.Value);
        return moving;
    }

    private void ApplyConnectorProgress(double progress)
    {
        bool isHorizontal = Orientation == Orientation.Horizontal;
        for (int i = 0; i < _slots.Count - 1; i++)
        {
            var scale = _slots[i].ConnectorScale;
            if (scale is null)
                continue;

            double frac = Math.Clamp(progress - i, 0.0, 1.0);
            if (isHorizontal)
                scale.ScaleX = frac;
            else
                scale.ScaleY = frac;
        }
    }
}
