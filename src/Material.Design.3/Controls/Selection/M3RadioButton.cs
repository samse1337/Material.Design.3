using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Radio Button with mutual-exclusion GroupName,
/// Error state, 40dp circular ripple/state halo, and spring inner-dot scale animation.
/// </summary>
public sealed class M3RadioButton : Control
{
    private static readonly List<WeakReference<M3RadioButton>> Instances = [];

    public static readonly StyledProperty<bool> IsCheckedProperty =
        AvaloniaProperty.Register<M3RadioButton, bool>(nameof(IsChecked), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string?> GroupNameProperty =
        AvaloniaProperty.Register<M3RadioButton, string?>(nameof(GroupName), "default");

    public static readonly StyledProperty<bool> IsErrorProperty =
        AvaloniaProperty.Register<M3RadioButton, bool>(nameof(IsError), false);

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<M3RadioButton, string?>(nameof(Label));

    public bool IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    public string? GroupName
    {
        get => GetValue(GroupNameProperty);
        set => SetValue(GroupNameProperty, value);
    }

    public bool IsError
    {
        get => GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    private readonly StackPanel _row;
    private readonly Border _halo;
    private readonly M3RippleLayer _ripple;
    private readonly Border _ring;
    private readonly Border _dot;
    private readonly TextBlock _labelBlock;
    private readonly M3SpringSolver _dotSolver = new(0.0, 0.58, 680);
    private readonly ScaleTransform _dotScale = new(0, 0);
    private readonly M3VsyncLoop _loop;
    private bool _isHovered;
    private bool _isPressed;

    public M3RadioButton()
    {
        Focusable = true;
        Cursor = M3Cursors.Hand;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _halo = new Border
        {
            Width = 40,
            Height = 40,
            CornerRadius = new CornerRadius(20),
            Opacity = 0,
            IsHitTestVisible = false
        };
        _ripple = new M3RippleLayer
        {
            Width = 40,
            Height = 40,
            ClipCornerRadius = new CornerRadius(20),
            HostControl = this
        };

        _dot = new Border
        {
            Width = 10,
            Height = 10,
            CornerRadius = new CornerRadius(5),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = _dotScale
        };

        _ring = new Border
        {
            Width = 20,
            Height = 20,
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(2),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Child = _dot
        };

        var radioTarget = new Panel
        {
            Width = 40,
            Height = 40,
            Children = { _halo, _ripple, _ring }
        };

        _labelBlock = new TextBlock
        {
            FontSize = 14,
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false
        };
        _labelBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Background = Brushes.Transparent,
            Children = { radioTarget, _labelBlock }
        };

        VisualChildren.Add(_row);
        LogicalChildren.Add(_row);
        _loop = new M3VsyncLoop(this, OnFrame);
        lock (Instances) Instances.Add(new WeakReference<M3RadioButton>(this));
        ApplyState(snap: true);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _row.Measure(availableSize);
        return _row.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _row.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsCheckedProperty)
        {
            if (IsChecked) UncheckGroupPeers();
            ApplyState(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
        }
        else if (change.Property == IsErrorProperty || change.Property == IsEnabledProperty)
        {
            ApplyState(snap: true);
        }
        else if (change.Property == LabelProperty)
        {
            _labelBlock.Text = Label ?? string.Empty;
            _labelBlock.IsVisible = !string.IsNullOrWhiteSpace(Label);
            InvalidateMeasure();
        }
    }

    private void UncheckGroupPeers()
    {
        lock (Instances)
        {
            for (int i = Instances.Count - 1; i >= 0; i--)
            {
                if (!Instances[i].TryGetTarget(out var peer))
                {
                    Instances.RemoveAt(i);
                    continue;
                }
                if (!ReferenceEquals(peer, this)
                    && string.Equals(peer.GroupName, GroupName, StringComparison.Ordinal)
                    && ReferenceEquals(peer.Parent, Parent)
                    && peer.IsChecked)
                {
                    peer.IsChecked = false;
                }
            }
        }
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isHovered = true;
        UpdateHalo();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isHovered = false;
        _isPressed = false;
        UpdateHalo();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _isPressed = true;
        UpdateHalo();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateHalo();
        if (wasPressed && IsEnabled && _isHovered)
            IsChecked = true;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsEnabled && e.Key is Key.Enter or Key.Space)
        {
            IsChecked = true;
            e.Handled = true;
        }
    }

    private void ApplyState(bool snap)
    {
        _row.Opacity = IsEnabled ? 1.0 : 0.38;
        string accentKey = IsError ? "M3Error" : "M3Primary";
        string ringKey = IsChecked ? accentKey : (IsError ? "M3Error" : "M3OnSurfaceVariant");

        M3BrushBind.SetResource(_ring, Border.BorderBrushProperty, this, ringKey);
        M3BrushBind.SetResource(_dot, Border.BackgroundProperty, this, accentKey);
        M3BrushBind.SetResource(_halo, Border.BackgroundProperty, this, IsChecked ? accentKey : "M3OnSurface");
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, IsChecked ? accentKey : "M3OnSurface");

        double target = IsChecked ? 1.0 : 0.0;
        _dotSolver.ConfigureForCurrentScheme(0.58, 680, 0.90, 1020);
        _dotSolver.SetTarget(target);
        if (snap)
        {
            _dotSolver.Snap(target);
            _dotScale.ScaleX = target;
            _dotScale.ScaleY = target;
            _dot.Opacity = target;
        }
        else
        {
            _loop.Start();
        }
    }

    private void UpdateHalo()
    {
        _halo.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isHovered ? 0.08 : 0.0;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _dotSolver.Step(dt);
        double s = Math.Max(0.0, _dotSolver.Value);
        _dotScale.ScaleX = s;
        _dotScale.ScaleY = s;
        _dot.Opacity = Math.Clamp(s, 0, 1);
        return moving;
    }
}
