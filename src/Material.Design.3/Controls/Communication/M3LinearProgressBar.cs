using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Linear Progress Indicator (flat or wavy, indeterminate or determinate)
/// implementing 4dp track stroke, 4dp active/track split gaps, 1800ms two-segment keyframes,
/// and 4dp terminal stop indicator dot for determinate states.
/// Zero CPU usage when inactive or hidden.
/// </summary>
public sealed class M3LinearProgressBar : Control
{
    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, bool>(nameof(IsRunning), false);

    public static readonly StyledProperty<bool> IsIndeterminateProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, bool>(nameof(IsIndeterminate), true);

    public static readonly StyledProperty<bool> IsWavyProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, bool>(nameof(IsWavy), false);

    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, double>(nameof(Value), 0.0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, double>(nameof(Maximum), 100.0);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, double>(nameof(StrokeThickness), 4.0);

    public static readonly StyledProperty<double> GapSizeProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, double>(nameof(GapSize), 4.0);

    public static readonly StyledProperty<IBrush?> ActiveBrushProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, IBrush?>(nameof(ActiveBrush));

    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<M3LinearProgressBar, IBrush?>(nameof(TrackBrush));

    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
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

    public IBrush? ActiveBrush
    {
        get => GetValue(ActiveBrushProperty);
        set => SetValue(ActiveBrushProperty, value);
    }

    public IBrush? TrackBrush
    {
        get => GetValue(TrackBrushProperty);
        set => SetValue(TrackBrushProperty, value);
    }

    private readonly M3VsyncLoop _loop;
    private double _elapsed = 0.22;
    private double _displayProgress;
    private double _reveal;
    private bool _hasDisplayInit;

    static M3LinearProgressBar()
    {
        AffectsRender<M3LinearProgressBar>(
            IsRunningProperty,
            IsIndeterminateProperty,
            IsWavyProperty,
            ValueProperty,
            MaximumProperty,
            StrokeThicknessProperty,
            GapSizeProperty,
            ActiveBrushProperty,
            TrackBrushProperty);
    }

    public M3LinearProgressBar()
    {
        Height = 4.0;
        IsHitTestVisible = false;
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (!_hasDisplayInit)
        {
            _displayProgress = TargetProgress();
            _reveal = (IsIndeterminate && !IsRunning) ? 0.0 : 1.0;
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
        if (change.Property == IsRunningProperty
            || change.Property == IsIndeterminateProperty
            || change.Property == IsWavyProperty
            || change.Property == ValueProperty
            || change.Property == MaximumProperty
            || change.Property == IsVisibleProperty)
        {
            if (change.Property == IsRunningProperty && IsRunning && IsIndeterminate && _reveal <= 0.01)
                _elapsed = 0.14;

            SyncLoop();
            InvalidateVisual();
        }
    }

    private double TargetProgress() => Maximum <= 0 ? 0.0 : Math.Clamp(Value / Maximum, 0.0, 1.0);

    private bool NeedsAnimation()
        => (IsIndeterminate && (IsRunning || _reveal > 0.004))
           || (!IsIndeterminate && ((IsRunning && IsWavy) || Math.Abs(TargetProgress() - _displayProgress) > 0.001));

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

        bool keepGoing = false;
        if (!IsIndeterminate)
        {
            _reveal = 1.0;
            double target = TargetProgress();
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

            if (IsRunning && IsWavy)
            {
                _elapsed += dt;
                keepGoing = true;
            }
        }
        else
        {
            double targetReveal = IsRunning ? 1.0 : 0.0;
            double rate = IsRunning ? 14.0 : 12.0;
            double revealDiff = targetReveal - _reveal;
            if (Math.Abs(revealDiff) > 0.004)
            {
                _reveal += revealDiff * (1.0 - Math.Exp(-dt * rate));
                keepGoing = true;
            }
            else
            {
                _reveal = targetReveal;
            }

            if (IsRunning || _reveal > 0.004)
            {
                _elapsed += dt;
                if (IsRunning)
                    keepGoing = true;
            }
            else
            {
                _elapsed = 0.14;
            }
        }

        InvalidateVisual();
        return keepGoing;
    }

    public override void Render(DrawingContext context)
    {
        if (NeedsAnimation() && !_loop.IsRunning)
            _loop.Start();

        if (IsIndeterminate && !IsRunning && _reveal <= 0.004)
            return;

        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 8 || h <= 0) return;

        double reveal = IsIndeterminate ? Math.Clamp(_reveal, 0.0, 1.0) : 1.0;
        double stroke = Math.Min(StrokeThickness, h) * (IsIndeterminate ? Math.Max(0.15, reveal) : 1.0);
        double midY = h * 0.5;
        double barTop = midY - stroke * 0.5;
        float capR = (float)(stroke * 0.5);

        IBrush active = ActiveBrush ?? this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
        IBrush track = TrackBrush ?? this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.DimGray;

        if (!IsIndeterminate)
        {
            RenderDeterminate(context, active, track, w, h, stroke, midY, barTop, capR);
            return;
        }

        using var opacityState = context.PushOpacity(Math.Clamp(reveal * 1.15, 0.0, 1.0));

        const double cycleSec = 1.8;
        double phase = (_elapsed % cycleSec) / cycleSec;

        double l1Head = EvalSegment(phase, 0.0, 0.4167, 0.2, 0.0, 0.8, 1.0) * w;
        double l1Tail = EvalSegment(phase, 0.185, 0.6572, 0.4, 0.0, 1.0, 1.0) * w;
        double l2Head = EvalSegment(phase, 0.5556, 0.8706, 0.0, 0.0, 0.65, 1.0) * w;
        double l2Tail = EvalSegment(phase, 0.7039, 1.0, 0.1, 0.0, 0.45, 1.0) * w;

        var activeSegs = new List<(double Start, double End)>(2);
        if (l1Head - l1Tail > 2.0)
            activeSegs.Add((Math.Clamp(l1Tail, 0, w), Math.Clamp(l1Head, 0, w)));
        if (l2Head - l2Tail > 2.0)
            activeSegs.Add((Math.Clamp(l2Tail, 0, w), Math.Clamp(l2Head, 0, w)));

        var trackSegs = SubtractIntervals(0, w, activeSegs, GapSize);
        foreach (var (ts, te) in trackSegs)
        {
            if (te - ts >= stroke)
                context.FillRectangle(track, new Rect(ts, barTop, te - ts, stroke), capR);
        }

        double maxAmp = IsWavy ? Math.Clamp((h - stroke) * 0.46, 0.0, 3.4) * reveal : 0.0;
        if (maxAmp > 0.4)
        {
            var pen = new Pen(active, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
            double waveShift = -_elapsed * 42.0;
            foreach (var (s, e) in activeSegs)
            {
                double cs = s + stroke * 0.5;
                double ce = e - stroke * 0.5;
                if (ce - cs <= 1.0)
                {
                    context.DrawEllipse(active, null, new Point((s + e) * 0.5, midY), capR, capR);
                    continue;
                }
                DrawWaveSegment(context, pen, cs, ce, midY, maxAmp, 28.0, waveShift);
            }
        }
        else
        {
            foreach (var (s, e) in activeSegs)
            {
                double len = Math.Max(stroke, e - s);
                double drawX = Math.Min(s, w - len);
                context.FillRectangle(active, new Rect(drawX, barTop, len, stroke), capR);
            }
        }
    }

    private void RenderDeterminate(
        DrawingContext context,
        IBrush active,
        IBrush track,
        double w,
        double h,
        double stroke,
        double midY,
        double barTop,
        float capR)
    {
        double p = _hasDisplayInit ? _displayProgress : TargetProgress();

        if (p >= 0.995)
        {
            context.FillRectangle(active, new Rect(0, barTop, w, stroke), capR);
            return;
        }

        if (p <= 0.005)
        {
            context.FillRectangle(track, new Rect(0, barTop, w, stroke), capR);
            context.DrawEllipse(active, null, new Point(w - capR, midY), capR, capR);
            return;
        }

        double activeEnd = Math.Clamp(Math.Max(stroke, p * w), stroke, w);
        double maxAmp = (IsWavy && IsRunning)
            ? Math.Clamp((h - stroke) * 0.46, 0.0, 3.4) * SmoothStep(0.0, 0.08, p) * (1.0 - SmoothStep(0.92, 1.0, p))
            : 0.0;

        double trackStart = activeEnd + GapSize;
        if (w - trackStart >= stroke)
            context.FillRectangle(track, new Rect(trackStart, barTop, w - trackStart, stroke), capR);

        if (maxAmp > 0.4)
        {
            var pen = new Pen(active, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
            DrawWaveSegment(context, pen, capR, activeEnd - capR, midY, maxAmp, 28.0, -_elapsed * 42.0);
        }
        else
        {
            context.FillRectangle(active, new Rect(0, barTop, activeEnd, stroke), capR);
        }

        context.DrawEllipse(active, null, new Point(w - capR, midY), capR, capR);
    }

    private static void DrawWaveSegment(
        DrawingContext context,
        Pen pen,
        double startX,
        double endX,
        double midY,
        double amplitude,
        double wavelength,
        double shiftPx)
    {
        if (endX <= startX) return;
        var geom = new StreamGeometry();
        using var ctx = geom.Open();
        int steps = Math.Max(10, (int)Math.Ceiling((endX - startX) / 2.2));
        for (int i = 0; i <= steps; i++)
        {
            double frac = i / (double)steps;
            double x = startX + (endX - startX) * frac;
            double env = SmoothStep(0.0, 0.14, frac) * SmoothStep(0.0, 0.14, 1.0 - frac);
            double y = midY + Math.Sin(((x + shiftPx) / wavelength) * Math.PI * 2.0) * amplitude * env;
            if (i == 0) ctx.BeginFigure(new Point(x, y), isFilled: false);
            else ctx.LineTo(new Point(x, y));
        }
        ctx.EndFigure(isClosed: false);
        context.DrawGeometry(null, pen, geom);
    }

    private static List<(double Start, double End)> SubtractIntervals(
        double min,
        double max,
        List<(double Start, double End)> cuts,
        double gap)
    {
        var result = new List<(double Start, double End)> { (min, max) };
        foreach (var (cs, ce) in cuts)
        {
            double cutStart = cs - gap;
            double cutEnd = ce + gap;
            var next = new List<(double Start, double End)>(result.Count + 1);
            foreach (var (rs, re) in result)
            {
                if (cutEnd <= rs || cutStart >= re)
                {
                    next.Add((rs, re));
                    continue;
                }
                if (cutStart > rs) next.Add((rs, cutStart));
                if (cutEnd < re) next.Add((cutEnd, re));
            }
            result = next;
        }
        return result;
    }

    private static double EvalSegment(double phase, double start, double end, double x1, double y1, double x2, double y2)
    {
        if (phase <= start) return 0.0;
        if (phase >= end) return 1.0;
        double u = (phase - start) / (end - start);
        return EvalCubicBezier(u, x1, y1, x2, y2);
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
