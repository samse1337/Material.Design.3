using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Standalone M3 Expressive wavy linear progress bar with smoothed value &amp; amplitude envelope.
/// </summary>
public sealed class M3WavyProgressBar : Control
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, double>(nameof(Value), 0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, double>(nameof(Maximum), 100);

    public static readonly StyledProperty<bool> IsRunningProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, bool>(nameof(IsRunning), true);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, double>(nameof(StrokeThickness), 4.0);

    public static readonly StyledProperty<double> GapSizeProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, double>(nameof(GapSize), 4.0);

    public static readonly StyledProperty<double> WavelengthProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, double>(nameof(Wavelength), 32.0);

    public static readonly StyledProperty<IBrush?> ActiveBrushProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, IBrush?>(nameof(ActiveBrush));

    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<M3WavyProgressBar, IBrush?>(nameof(TrackBrush));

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

    public bool IsRunning
    {
        get => GetValue(IsRunningProperty);
        set => SetValue(IsRunningProperty, value);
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

    public double Wavelength
    {
        get => GetValue(WavelengthProperty);
        set => SetValue(WavelengthProperty, value);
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
    private double _waveOffsetPx;
    private double _displayProgress;
    private double _displayAmpFactor;
    private bool _hasDisplayInit;

    static M3WavyProgressBar()
    {
        AffectsRender<M3WavyProgressBar>(
            ValueProperty,
            MaximumProperty,
            IsRunningProperty,
            StrokeThicknessProperty,
            GapSizeProperty,
            WavelengthProperty,
            ActiveBrushProperty,
            TrackBrushProperty);
    }

    public M3WavyProgressBar()
    {
        Height = 14;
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
            _displayAmpFactor = TargetAmplitudeFactor(_displayProgress);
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
        if (change.Property == ValueProperty
            || change.Property == MaximumProperty
            || change.Property == IsRunningProperty
            || change.Property == IsVisibleProperty)
        {
            SyncLoop();
            InvalidateVisual();
        }
    }

    private double TargetProgress() => Maximum <= 0 ? 0.0 : Math.Clamp(Value / Maximum, 0.0, 1.0);

    private double TargetAmplitudeFactor(double progress)
    {
        if (!IsRunning) return 0.0;
        return SmoothStep(0.0, 0.10, progress) * (1.0 - SmoothStep(0.92, 1.0, progress));
    }

    private bool NeedsAnimation()
    {
        double targetP = TargetProgress();
        double targetAmp = TargetAmplitudeFactor(targetP);
        return IsRunning
               || Math.Abs(targetP - _displayProgress) > 0.001
               || Math.Abs(targetAmp - _displayAmpFactor) > 0.005;
    }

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

        double targetP = TargetProgress();
        double targetAmp = TargetAmplitudeFactor(targetP);
        double lerpAlpha = 1.0 - Math.Exp(-dt * 12.0);
        bool keepGoing = IsRunning;

        if (Math.Abs(targetP - _displayProgress) > 0.0008)
        {
            _displayProgress += (targetP - _displayProgress) * lerpAlpha;
            keepGoing = true;
        }
        else
        {
            _displayProgress = targetP;
        }

        if (Math.Abs(targetAmp - _displayAmpFactor) > 0.004)
        {
            _displayAmpFactor += (targetAmp - _displayAmpFactor) * lerpAlpha;
            keepGoing = true;
        }
        else
        {
            _displayAmpFactor = targetAmp;
        }

        if (IsRunning && _displayAmpFactor > 0.01)
        {
            double waveLen = Math.Max(16.0, Wavelength);
            _waveOffsetPx = (_waveOffsetPx - dt * 42.0) % waveLen;
        }

        InvalidateVisual();
        return keepGoing;
    }

    public override void Render(DrawingContext context)
    {
        if (NeedsAnimation() && !_loop.IsRunning)
            _loop.Start();

        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 8 || h <= 4) return;

        double p = _hasDisplayInit ? _displayProgress : TargetProgress();
        double stroke = Math.Clamp(StrokeThickness, 2.0, h);
        double capR = stroke * 0.5;
        double midY = h * 0.5;

        IBrush active = ActiveBrush ?? this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
        IBrush track = TrackBrush ?? this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.DimGray;

        double activeRightEdge = p * w;
        double trackStart = p > 0.005 ? Math.Min(w, activeRightEdge + GapSize) : 0.0;

        if (w - trackStart >= stroke)
            context.FillRectangle(track, new Rect(trackStart, midY - capR, w - trackStart, stroke), (float)capR);

        if (p < 0.995)
            context.DrawEllipse(active, null, new Point(w - capR, midY), capR, capR);

        if (p <= 0.005)
            return;

        double waveLen = Math.Max(16.0, Wavelength);
        double maxAmp = Math.Clamp((h - stroke) * 0.46, 0.0, 3.4);
        double amp = maxAmp * (_hasDisplayInit ? _displayAmpFactor : TargetAmplitudeFactor(p));

        double startX = capR;
        double endX = Math.Clamp(activeRightEdge - capR, startX, w - capR);

        if (endX - startX <= 1.0)
        {
            context.DrawEllipse(active, null, new Point(startX, midY), capR, capR);
            return;
        }

        if (amp <= 0.25)
        {
            context.FillRectangle(active, new Rect(0, midY - capR, Math.Max(stroke, activeRightEdge), stroke), (float)capR);
            return;
        }

        var waveGeometry = new StreamGeometry();
        using (var ctx = waveGeometry.Open())
        {
            int steps = Math.Max(12, (int)Math.Ceiling((endX - startX) / 2.2));
            for (int i = 0; i <= steps; i++)
            {
                double x = startX + (endX - startX) * (i / (double)steps);
                double y = midY + Math.Sin(((x + _waveOffsetPx) / waveLen) * Math.PI * 2.0) * amp;
                if (i == 0) ctx.BeginFigure(new Point(x, y), isFilled: false);
                else ctx.LineTo(new Point(x, y));
            }
            ctx.EndFigure(isClosed: false);
        }

        var activePen = new Pen(active, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
        context.DrawGeometry(null, activePen, waveGeometry);
    }

    private static double SmoothStep(double edge0, double edge1, double x)
    {
        double t = Math.Clamp((x - edge0) / (edge1 - edge0), 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }
}
