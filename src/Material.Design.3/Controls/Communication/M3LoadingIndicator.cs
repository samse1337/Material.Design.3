using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Circular Progress Indicator (flat or expressive wavy,
/// indeterminate or determinate) with 4dp gapped active/track arcs at 120Hz.
/// Zero idle CPU usage when inactive or hidden.
/// </summary>
public class M3LoadingIndicator : Control
{
    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, IBrush?>(nameof(Foreground));

    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, IBrush?>(nameof(TrackBrush));

    public static readonly StyledProperty<IBrush?> ContainerBrushProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, IBrush?>(nameof(ContainerBrush));

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, bool>(nameof(IsActive), true);

    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, bool>(nameof(IsIndeterminate), true);

    public static readonly StyledProperty<bool> IsWavyProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, bool>(nameof(IsWavy), false);

    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, double>(nameof(Value), 0.0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, double>(nameof(Maximum), 100.0);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, double>(nameof(StrokeThickness), 0.0);

    public static readonly StyledProperty<double> GapSizeProperty =
        AvaloniaProperty.Register<M3LoadingIndicator, double>(nameof(GapSize), 4.0);

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    public IBrush? ContainerBrush
    {
        get => GetValue(ContainerBrushProperty);
        set => SetValue(ContainerBrushProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public bool IsIndeterminate
    {
        get => GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    public bool IsWavy
    {
        get => GetValue(IsWavyProperty);
        set => SetValue(IsWavyProperty, value);
    }

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public double GapSize
    {
        get => GetValue(GapSizeProperty);
        set => SetValue(GapSizeProperty, value);
    }

    private readonly M3VsyncLoop _loop;
    private double _elapsed = 0.25;
    private double _displayProgress;
    private bool _hasDisplayInit;

    static M3LoadingIndicator()
    {
        AffectsRender<M3LoadingIndicator>(
            ForegroundProperty,
            TrackBrushProperty,
            ContainerBrushProperty,
            IsActiveProperty,
            IsIndeterminateProperty,
            IsWavyProperty,
            ValueProperty,
            MaximumProperty,
            StrokeThicknessProperty,
            GapSizeProperty);
    }

    public M3LoadingIndicator()
    {
        Width = 44;
        Height = 44;
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (!_hasDisplayInit)
        {
            _displayProgress = TargetProgress();
            _hasDisplayInit = true;
        }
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
        if (change.Property == IsActiveProperty)
        {
            if (IsActive) _elapsed = 0.25;
            SyncLoop();
            InvalidateVisual();
        }
        else if (change.Property == IsIndeterminateProperty
                 || change.Property == IsWavyProperty
                 || change.Property == ValueProperty
                 || change.Property == MaximumProperty
                 || change.Property == IsVisibleProperty)
        {
            SyncLoop();
            InvalidateVisual();
        }
    }

    private double TargetProgress() => Maximum <= 0 ? 0.0 : Math.Clamp(Value / Maximum, 0.0, 1.0);

    private bool NeedsAnimation()
        => (IsActive && (IsIndeterminate || IsWavy))
           || (!IsIndeterminate && Math.Abs(TargetProgress() - _displayProgress) > 0.001);

    private void SyncLoop()
    {
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is null)
        {
            _loop.Stop();
            return;
        }

        if (NeedsAnimation())
            _loop.Start();
        else
            _loop.Stop();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
            return false;

        double target = TargetProgress();
        bool keepGoing = false;

        if (!IsIndeterminate)
        {
            double diff = target - _displayProgress;
            if (Math.Abs(diff) > 0.001)
            {
                _displayProgress += diff * (1.0 - Math.Exp(-dt * 12.0));
                keepGoing = true;
            }
            else
            {
                _displayProgress = target;
            }
        }

        if (IsActive && (IsIndeterminate || IsWavy))
        {
            _elapsed += dt;
            keepGoing = true;
        }

        InvalidateVisual();
        return keepGoing;
    }

    public override void Render(DrawingContext context)
    {
        if (NeedsAnimation() && !_loop.IsRunning)
            _loop.Start();

        double size = Math.Min(Bounds.Width, Bounds.Height);
        if (size <= 4) return;

        double stroke = StrokeThickness > 0 ? StrokeThickness : Math.Clamp(size * 0.10, 2.4, 4.0);
        double waveAmp = (IsWavy && size >= 28) ? Math.Clamp(size * 0.052, 1.8, 2.6) : 0.0;
        double radius = (size - stroke) * 0.5 - waveAmp;
        if (radius <= 2) return;

        var center = new Point(Bounds.Width * 0.5, Bounds.Height * 0.5);
        IBrush activeBrush = Foreground ?? this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
        IBrush trackBrush = TrackBrush ?? this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.DimGray;

        double startDeg;
        double sweepDeg;

        if (IsIndeterminate)
        {
            const double cycleDuration = 1.332;
            double totalCycles = _elapsed / cycleDuration;
            double cycleIndex = Math.Floor(totalCycles);
            double phase = totalCycles - cycleIndex;

            double headFrac = EvalCubicBezier(Math.Clamp(phase / 0.5, 0.0, 1.0), 0.4, 0.0, 0.2, 1.0);
            double tailFrac = EvalCubicBezier(Math.Clamp((phase - 0.5) / 0.5, 0.0, 1.0), 0.4, 0.0, 0.2, 1.0);

            const double minSweep = 42.0;
            const double span = 228.0;
            double baseRot = (_elapsed * 145.0) + (cycleIndex * span);
            double tailOffset = tailFrac * span;

            startDeg = -90.0 + baseRot + tailOffset;
            sweepDeg = Math.Clamp(minSweep + (headFrac - tailFrac) * span, minSweep, minSweep + span);
        }
        else
        {
            double p = _hasDisplayInit ? _displayProgress : TargetProgress();
            startDeg = -90.0;
            sweepDeg = p * 360.0;
        }

        double effectiveGap = Math.Clamp(size * 0.10, 2.2, GapSize);
        double gapAngleDeg = ((stroke + effectiveGap) / radius) * (180.0 / Math.PI);

        var trackPen = new Pen(trackBrush, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
        var activePen = new Pen(activeBrush, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

        if (sweepDeg <= 0.5)
        {
            context.DrawEllipse(null, trackPen, center, radius, radius);
            return;
        }

        if (sweepDeg >= 359.5)
        {
            if (IsWavy)
                context.DrawGeometry(null, activePen, BuildCircularArc(center, radius, startDeg, 359.9, waveAmp, _elapsed));
            else
                context.DrawEllipse(null, activePen, center, radius, radius);
            return;
        }

        double trackStartDeg = startDeg + sweepDeg + gapAngleDeg;
        double trackSweepDeg = 360.0 - sweepDeg - (2.0 * gapAngleDeg);
        if (trackSweepDeg > 2.0)
            context.DrawGeometry(null, trackPen, BuildCircularArc(center, radius, trackStartDeg, trackSweepDeg, 0.0, 0.0));

        double activeWaveAmp = (IsWavy && IsActive) ? waveAmp * Math.Clamp(sweepDeg / 45.0, 0.0, 1.0) : 0.0;
        context.DrawGeometry(null, activePen, BuildCircularArc(center, radius, startDeg, sweepDeg, activeWaveAmp, _elapsed));
    }

    private static StreamGeometry BuildCircularArc(
        Point center,
        double radius,
        double startDeg,
        double sweepDeg,
        double waveAmp,
        double elapsed)
    {
        var geom = new StreamGeometry();
        using var ctx = geom.Open();

        if (waveAmp <= 0.01 && sweepDeg < 359.0)
        {
            double sRad = startDeg * Math.PI / 180.0;
            double eRad = (startDeg + sweepDeg) * Math.PI / 180.0;
            var p0 = new Point(center.X + Math.Cos(sRad) * radius, center.Y + Math.Sin(sRad) * radius);
            var p1 = new Point(center.X + Math.Cos(eRad) * radius, center.Y + Math.Sin(eRad) * radius);
            ctx.BeginFigure(p0, isFilled: false);
            ctx.ArcTo(p1, new Size(radius, radius), 0.0, sweepDeg > 180.0, SweepDirection.Clockwise);
            ctx.EndFigure(isClosed: false);
            return geom;
        }

        const int lobes = 9;
        int steps = Math.Max(20, (int)Math.Ceiling(sweepDeg / 3.0));
        double phaseShift = elapsed * 5.2;
        for (int i = 0; i <= steps; i++)
        {
            double frac = i / (double)steps;
            double rad = (startDeg + sweepDeg * frac) * Math.PI / 180.0;
            double envelope = SmoothStep(0.0, 0.12, frac) * SmoothStep(0.0, 0.12, 1.0 - frac);
            double r = radius + Math.Sin(rad * lobes - phaseShift) * waveAmp * envelope;
            var pt = new Point(center.X + Math.Cos(rad) * r, center.Y + Math.Sin(rad) * r);
            if (i == 0) ctx.BeginFigure(pt, isFilled: false);
            else ctx.LineTo(pt);
        }
        ctx.EndFigure(isClosed: false);
        return geom;
    }

    private static double EvalCubicBezier(double u, double x1, double y1, double x2, double y2)
    {
        double t = u;
        for (int i = 0; i < 6; i++)
        {
            double omt = 1.0 - t;
            double x = 3.0 * omt * omt * t * x1 + 3.0 * omt * t * t * x2 + t * t * t;
            double dx = 3.0 * omt * omt * x1 + 6.0 * omt * t * (x2 - x1) + 3.0 * t * t * (1.0 - x2);
            if (Math.Abs(dx) < 1e-6) break;
            t = Math.Clamp(t - (x - u) / dx, 0.0, 1.0);
        }
        double oneMinusT = 1.0 - t;
        return 3.0 * oneMinusT * oneMinusT * t * y1 + 3.0 * oneMinusT * t * t * y2 + t * t * t;
    }

    private static double SmoothStep(double edge0, double edge1, double x)
    {
        double t = Math.Clamp((x - edge0) / (edge1 - edge0), 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }
}

/// <summary>
/// Semantic alias for <see cref="M3LoadingIndicator"/> matching M3 Circular Progress Indicator naming.
/// </summary>
public sealed class M3CircularProgressIndicator : M3LoadingIndicator
{
}
