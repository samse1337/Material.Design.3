using System;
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
/// Official Material Design 3 Tri-state Checkbox supporting Checked, Unchecked, Indeterminate,
/// Error state, 40dp circular state halo + radial ripple, and spring pop animation.
/// </summary>
public sealed class M3Checkbox : Control
{
    public static readonly StyledProperty<bool?> IsCheckedProperty =
        AvaloniaProperty.Register<M3Checkbox, bool?>(nameof(IsChecked), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsThreeStateProperty =
        AvaloniaProperty.Register<M3Checkbox, bool>(nameof(IsThreeState), false);

    public static readonly StyledProperty<bool> IsErrorProperty =
        AvaloniaProperty.Register<M3Checkbox, bool>(nameof(IsError), false);

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<M3Checkbox, string?>(nameof(Label));

    public bool? IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    public bool IsThreeState
    {
        get => GetValue(IsThreeStateProperty);
        set => SetValue(IsThreeStateProperty, value);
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

    public event EventHandler<bool?>? CheckedChanged;

    private readonly StackPanel _row;
    private readonly Border _halo;
    private readonly M3RippleLayer _ripple;
    private readonly Border _box;
    private readonly M3Icon _glyph;
    private readonly TextBlock _labelBlock;
    private readonly M3SpringSolver _scaleSolver = new(1.0, 0.56, 720);
    private readonly ScaleTransform _boxScale = new(1, 1);
    private readonly M3VsyncLoop _loop;
    private bool _isHovered;
    private bool _isPressed;

    public M3Checkbox()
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

        _glyph = new M3Icon
        {
            Kind = M3IconKind.Check,
            Size = 13,
            StrokeThickness = 2.6,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsVisible = false
        };

        _box = new Border
        {
            Width = 18,
            Height = 18,
            CornerRadius = new CornerRadius(2.5),
            BorderThickness = new Thickness(2),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = _boxScale,
            Child = _glyph
        };

        var checkTarget = new Panel
        {
            Width = 40,
            Height = 40,
            Children = { _halo, _ripple, _box }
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
            Children = { checkTarget, _labelBlock }
        };

        VisualChildren.Add(_row);
        LogicalChildren.Add(_row);
        _loop = new M3VsyncLoop(this, OnFrame);
        ApplyState(pop: false);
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
            ApplyState(pop: TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible);
            CheckedChanged?.Invoke(this, IsChecked);
        }
        else if (change.Property == IsErrorProperty || change.Property == IsEnabledProperty)
        {
            ApplyState(pop: false);
        }
        else if (change.Property == LabelProperty)
        {
            _labelBlock.Text = Label ?? string.Empty;
            _labelBlock.IsVisible = !string.IsNullOrWhiteSpace(Label);
            InvalidateMeasure();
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
            Toggle();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsEnabled && e.Key is Key.Enter or Key.Space)
        {
            Toggle();
            e.Handled = true;
        }
    }

    public void Toggle()
    {
        IsChecked = IsThreeState
            ? IsChecked switch { false => true, true => null, null => false }
            : !(IsChecked ?? false);
    }

    private void ApplyState(bool pop)
    {
        _row.Opacity = IsEnabled ? 1.0 : 0.38;
        bool filled = IsChecked != false;

        string accentKey = IsError ? "M3Error" : "M3Primary";
        string onAccentKey = IsError ? "M3OnError" : "M3OnPrimary";
        string outlineKey = IsError ? "M3Error" : "M3OnSurfaceVariant";

        if (filled)
        {
            M3BrushBind.SetResource(_box, Border.BackgroundProperty, this, accentKey);
            M3BrushBind.SetResource(_box, Border.BorderBrushProperty, this, accentKey);
            _glyph.IsVisible = true;
            _glyph.Kind = IsChecked == true ? M3IconKind.Check : M3IconKind.Remove;
            M3BrushBind.SetResource(_glyph, M3Icon.ForegroundProperty, this, onAccentKey);
            M3BrushBind.SetResource(_halo, Border.BackgroundProperty, this, accentKey);
            M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, accentKey);
        }
        else
        {
            M3BrushBind.SetResource(_box, Border.BackgroundProperty, this, null, Brushes.Transparent);
            M3BrushBind.SetResource(_box, Border.BorderBrushProperty, this, outlineKey);
            _glyph.IsVisible = false;
            string idleKey = IsError ? "M3Error" : "M3OnSurface";
            M3BrushBind.SetResource(_halo, Border.BackgroundProperty, this, idleKey);
            M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, idleKey);
        }

        if (pop)
        {
            _scaleSolver.ConfigureForCurrentScheme(0.54, 720, 0.90, 1080);
            _scaleSolver.Snap(0.76);
            _scaleSolver.SetTarget(1.0);
            _loop.Start();
        }
    }

    private void UpdateHalo()
    {
        _halo.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isHovered ? 0.08 : 0.0;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _scaleSolver.Step(dt);
        double s = Math.Max(0.4, _scaleSolver.Value);
        _boxScale.ScaleX = s;
        _boxScale.ScaleY = s;
        return moving;
    }
}
