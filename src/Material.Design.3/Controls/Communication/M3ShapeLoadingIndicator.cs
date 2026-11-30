using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Shapes;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material 3 Expressive Shape-Morphing Loading Indicator.
/// Continuously rotates while spring-morphing across the official 7-polygon sequence.
/// Supports Uncontained and Contained variants with zero idle CPU usage when inactive or hidden.
/// </summary>
public sealed class M3ShapeLoadingIndicator : Control
{
    private const double StepIntervalSeconds = 0.65;
    private const double BaseRotationDegPerSec = 54.0;
    private const double StepTwistDegrees = 52.0;

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<M3ShapeLoadingIndicator, bool>(nameof(IsActive), true);

    public static readonly StyledProperty<bool> IsContainedProperty =
        AvaloniaProperty.Register<M3ShapeLoadingIndicator, bool>(nameof(IsContained), false);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<M3ShapeLoadingIndicator, IBrush?>(nameof(Foreground));

    public static readonly StyledProperty<IBrush?> ContainerBrushProperty =
        AvaloniaProperty.Register<M3ShapeLoadingIndicator, IBrush?>(nameof(ContainerBrush));

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public bool IsContained
    {
        get => GetValue(IsContainedProperty);
        set => SetValue(IsContainedProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public IBrush? ContainerBrush
    {
        get => GetValue(ContainerBrushProperty);
        set => SetValue(ContainerBrushProperty, value);
    }

    private readonly M3SpringSolver _morphSolver = new(0.0, 0.58, 340);
    private readonly M3VsyncLoop _loop;
    private int _shapeIndex;
    private double _stepTimer;
    private double _baseRotationDeg;
    private double _cumulativeTwistDeg;

    static M3ShapeLoadingIndicator()
    {
        AffectsRender<M3ShapeLoadingIndicator>(
            IsActiveProperty,
            IsContainedProperty,
            ForegroundProperty,
            ContainerBrushProperty);
    }

    public M3ShapeLoadingIndicator()
    {
        Width = 48;
        Height = 48;
        IsHitTestVisible = false;
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        SyncLoop();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsActiveProperty || change.Property == IsVisibleProperty)
        {
            if (IsActive)
            {
                _stepTimer = 0;
                _morphSolver.ConfigureForCurrentScheme(0.58, 340, 0.88, 680);
                _morphSolver.Snap(0.0);
                _morphSolver.SetTarget(1.0);
            }
            SyncLoop();
            InvalidateVisual();
        }
    }

    private void SyncLoop()
    {
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is null || !IsActive)
        {
            _loop.Stop();
            return;
        }
        _loop.Start();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible || !IsActive)
            return false;

        _baseRotationDeg = (_baseRotationDeg + dt * BaseRotationDegPerSec) % 360.0;
        _stepTimer += dt;
        if (_stepTimer >= StepIntervalSeconds)
        {
            _stepTimer -= StepIntervalSeconds;
            var seq = M3ExpressiveShapes.DefaultLoadingSequence;
            _shapeIndex = (_shapeIndex + 1) % seq.Length;
            _cumulativeTwistDeg = (_cumulativeTwistDeg + StepTwistDegrees) % 360.0;
            _morphSolver.ConfigureForCurrentScheme(0.58, 340, 0.88, 680);
            _morphSolver.Snap(0.0);
            _morphSolver.SetTarget(1.0);
        }

        _morphSolver.Step(dt);
        InvalidateVisual();
        return true;
    }

    public override void Render(DrawingContext context)
    {
        if (IsActive && IsEffectivelyVisible && !_loop.IsRunning)
            _loop.Start();

        double size = Math.Min(Bounds.Width, Bounds.Height);
        if (size <= 4) return;

        var seq = M3ExpressiveShapes.DefaultLoadingSequence;
        var from = seq[_shapeIndex % seq.Length];
        var to = seq[(_shapeIndex + 1) % seq.Length];
        double t = _morphSolver.Value;

        if (IsContained)
        {
            IBrush containerBrush = ContainerBrush
                ?? this.FindResource("M3PrimaryContainer") as IBrush
                ?? Brushes.SlateBlue;
            double r = size * 0.5;
            context.DrawEllipse(containerBrush, null, new Point(Bounds.Width * 0.5, Bounds.Height * 0.5), r, r);
        }

        IBrush fillBrush = Foreground
            ?? (IsContained
                ? this.FindResource("M3OnPrimaryContainer") as IBrush
                : this.FindResource("M3Primary") as IBrush)
            ?? Brushes.CornflowerBlue;

        double shapeScale = IsContained ? 0.66 : 0.86;
        double rotation = _baseRotationDeg + _cumulativeTwistDeg + t * StepTwistDegrees;

        var geometry = M3ExpressiveShapes.BuildMorphedGeometry(
            from,
            to,
            t,
            Bounds.Width,
            Bounds.Height,
            rotationDegrees: rotation,
            scale: shapeScale);

        context.DrawGeometry(fillBrush, null, geometry);
    }
}
