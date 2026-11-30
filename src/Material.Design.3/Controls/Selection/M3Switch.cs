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
/// Official Material Design 3 Expressive Switch (52x32 track) with spring-driven thumb glide,
/// organic width/height morphing on hover/press/check, and optional check/close icons inside thumb.
/// </summary>
public sealed class M3Switch : Control
{
    public static readonly StyledProperty<bool> IsCheckedProperty =
        AvaloniaProperty.Register<M3Switch, bool>(nameof(IsChecked), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> ShowIconsProperty =
        AvaloniaProperty.Register<M3Switch, bool>(nameof(ShowIcons), true);

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<M3Switch, string?>(nameof(Label));

    public bool IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    public bool ShowIcons
    {
        get => GetValue(ShowIconsProperty);
        set => SetValue(ShowIconsProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    private readonly StackPanel _row;
    private readonly Border _track;
    private readonly Border _thumb;
    private readonly M3Icon _thumbIcon;
    private readonly TextBlock _labelBlock;

    private readonly M3SpringSolver _posSolver = new(0.0, 0.66, 560);
    private readonly M3SpringSolver _sizeSolver = new(16.0, 0.64, 620);
    private readonly M3VsyncLoop _loop;
    private bool _isHovered;
    private bool _isPressed;

    public M3Switch()
    {
        Focusable = true;
        Cursor = M3Cursors.Hand;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _thumbIcon = new M3Icon
        {
            Kind = M3IconKind.Check,
            Size = 14,
            StrokeThickness = 2.4,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        _thumb = new Border
        {
            Width = 16,
            Height = 16,
            CornerRadius = new CornerRadius(14),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0),
            Child = _thumbIcon
        };

        _track = new Border
        {
            Width = 52,
            Height = 32,
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(2),
            Child = _thumb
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
            Spacing = 12,
            Background = Brushes.Transparent,
            Children = { _track, _labelBlock }
        };

        VisualChildren.Add(_row);
        LogicalChildren.Add(_row);
        _loop = new M3VsyncLoop(this, OnFrame);
        SyncState(snap: true);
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
        if (change.Property == IsCheckedProperty || change.Property == ShowIconsProperty || change.Property == IsEnabledProperty)
        {
            SyncState(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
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
        SyncState(snap: false);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isHovered = false;
        _isPressed = false;
        SyncState(snap: false);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _isPressed = true;
        SyncState(snap: false);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        if (wasPressed && IsEnabled && _isHovered)
            IsChecked = !IsChecked;
        else
            SyncState(snap: false);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsEnabled && e.Key is Key.Enter or Key.Space)
        {
            IsChecked = !IsChecked;
            e.Handled = true;
        }
    }

    private void SyncState(bool snap)
    {
        _row.Opacity = IsEnabled ? 1.0 : 0.38;

        if (IsChecked)
        {
            M3BrushBind.SetResource(_track, Border.BackgroundProperty, this, "M3Primary");
            M3BrushBind.SetResource(_track, Border.BorderBrushProperty, this, "M3Primary");
            _track.BorderThickness = new Thickness(0);
            M3BrushBind.SetResource(_thumb, Border.BackgroundProperty, this, "M3OnPrimary");
            _thumbIcon.Kind = M3IconKind.Check;
            M3BrushBind.SetResource(_thumbIcon, M3Icon.ForegroundProperty, this, "M3OnPrimaryContainer");
            _thumbIcon.IsVisible = ShowIcons;
        }
        else
        {
            M3BrushBind.SetResource(_track, Border.BackgroundProperty, this, "M3SurfaceContainerHighest");
            M3BrushBind.SetResource(_track, Border.BorderBrushProperty, this, "M3Outline");
            _track.BorderThickness = new Thickness(2);
            M3BrushBind.SetResource(_thumb, Border.BackgroundProperty, this, "M3Outline");
            _thumbIcon.Kind = M3IconKind.Close;
            M3BrushBind.SetResource(_thumbIcon, M3Icon.ForegroundProperty, this, "M3SurfaceContainerHighest");
            _thumbIcon.IsVisible = false;
        }

        double targetSize = _isPressed ? 28.0 : (IsChecked ? 24.0 : (ShowIcons ? 20.0 : 16.0));
        if (!IsChecked && ShowIcons && !_isPressed)
            _thumbIcon.IsVisible = true;

        double trackInnerW = IsChecked ? 52.0 : 48.0; // account for 2px border on unchecked
        double targetLeft = IsChecked
            ? trackInnerW - 4.0 - targetSize
            : (28.0 - targetSize) * 0.5;

        _posSolver.ConfigureForCurrentScheme(0.66, 560, 0.92, 920);
        _sizeSolver.ConfigureForCurrentScheme(0.62, 620, 0.92, 980);
        _posSolver.SetTarget(targetLeft);
        _sizeSolver.SetTarget(targetSize);

        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _posSolver.Snap(targetLeft);
            _sizeSolver.Snap(targetSize);
            ApplyThumb();
        }
        else
        {
            _loop.Start();
        }
    }

    private void ApplyThumb()
    {
        double sz = Math.Clamp(_sizeSolver.Value, 12.0, 30.0);
        double left = Math.Max(2.0, _posSolver.Value);
        double stretchW = _isPressed ? sz + 2.0 : sz;
        _thumb.Width = stretchW;
        _thumb.Height = sz;
        _thumb.CornerRadius = new CornerRadius(sz * 0.5);
        _thumb.Margin = new Thickness(left, 0, 0, 0);
        _thumbIcon.Size = Math.Clamp(sz * 0.56, 10, 16);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool mp = _posSolver.Step(dt);
        bool ms = _sizeSolver.Step(dt);
        ApplyThumb();
        return mp || ms;
    }
}
