using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public enum M3HelloSplashPreset
{
    Twins,
    Hello
}

/// <summary>
/// Pure, backgroundless Apple "hello"-inspired handwritten cursive stroke renderer.
/// Supports both "Twins" and "hello" presets with automatic playback, replay, or manual scrubbing via <see cref="SetElapsed"/>.
/// </summary>
public sealed class M3HelloSplash : Control
{
    private const double LogicalWidth = 504.0;
    private const double LogicalHeight = 200.0;
    private const double InkThickness = 11.0;
    private const double ShadowThickness = 13.5;

    private static readonly HandwrittenStroke[] TwinsStrokes = BuildTwinsStrokes();
    private static readonly HandwrittenStroke[] HelloStrokes = BuildHelloStrokes();

    public static readonly StyledProperty<M3HelloSplashPreset> PresetProperty =
        AvaloniaProperty.Register<M3HelloSplash, M3HelloSplashPreset>(nameof(Preset), M3HelloSplashPreset.Hello);

    public static readonly StyledProperty<bool> AutoPlayProperty =
        AvaloniaProperty.Register<M3HelloSplash, bool>(nameof(AutoPlay), true);

    public static readonly StyledProperty<IBrush?> InkBrushProperty =
        AvaloniaProperty.Register<M3HelloSplash, IBrush?>(nameof(InkBrush));

    public M3HelloSplashPreset Preset
    {
        get => GetValue(PresetProperty);
        set => SetValue(PresetProperty, value);
    }

    public bool AutoPlay
    {
        get => GetValue(AutoPlayProperty);
        set => SetValue(AutoPlayProperty, value);
    }

    public IBrush? InkBrush
    {
        get => GetValue(InkBrushProperty);
        set => SetValue(InkBrushProperty, value);
    }

    private readonly M3VsyncLoop _loop;
    private double _elapsed = 1.85;
    private bool _isPlaying;

    static M3HelloSplash()
    {
        AffectsRender<M3HelloSplash>(PresetProperty, InkBrushProperty);
    }

    public M3HelloSplash()
    {
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (AutoPlay)
            Replay();
        else
            SetElapsed(1.85);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        _isPlaying = false;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PresetProperty && AutoPlay && TopLevel.GetTopLevel(this) is not null)
            Replay();
    }

    public void Play()
    {
        if (_elapsed >= 1.85)
            _elapsed = 0.0;
        _isPlaying = true;
        _loop.Start();
    }

    public void Replay()
    {
        _elapsed = 0.0;
        _isPlaying = true;
        _loop.Start();
        InvalidateVisual();
    }

    public void SetElapsed(double seconds)
    {
        _isPlaying = false;
        _loop.Stop();
        _elapsed = Math.Max(0.0, seconds);
        InvalidateVisual();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!_isPlaying || !IsEffectivelyVisible)
            return false;

        _elapsed += dt;
        InvalidateVisual();
        if (_elapsed >= 1.90)
        {
            _elapsed = 1.90;
            _isPlaying = false;
            return false;
        }
        return true;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Bounds.Width < 4 || Bounds.Height < 4)
            return;

        double scale = Math.Max(0.1, Math.Min(Bounds.Width * 0.86 / LogicalWidth, Bounds.Height * 0.82 / LogicalHeight));
        double originX = (Bounds.Width - LogicalWidth * scale) * 0.5;
        double originY = (Bounds.Height - LogicalHeight * scale) * 0.5;

        using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(originX, originY)))
        {
            var shadowBrush = new SolidColorBrush(Color.FromArgb(68, 0, 0, 0));
            var shadowPen = new Pen(shadowBrush, ShadowThickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

            IBrush inkBrush = InkBrush ?? new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.15, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.85, RelativeUnit.Relative),
                GradientStops =
                {
                    new(Colors.White, 0.0),
                    new(Color.Parse("#D8E6FF"), 1.0)
                }
            };
            var inkPen = new Pen(inkBrush, InkThickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

            var strokes = Preset == M3HelloSplashPreset.Twins ? TwinsStrokes : HelloStrokes;
            double[] progresses = Preset == M3HelloSplashPreset.Twins
                ? [
                    EaseInOutCubic(Interval(_elapsed, 0.06, 0.34)),
                    EaseInOutCubic(Interval(_elapsed, 0.32, 0.56)),
                    EaseCursiveBlend(Interval(_elapsed, 0.60, 1.24)),
                    EaseInOutCubic(Interval(_elapsed, 1.27, 1.50))
                  ]
                : [
                    EaseCursiveBlend(Interval(_elapsed, 0.06, 0.72)),
                    EaseCursiveBlend(Interval(_elapsed, 0.74, 1.58))
                  ];

            var built = new List<StreamGeometry>(strokes.Length);
            for (int i = 0; i < strokes.Length; i++)
            {
                double p = progresses[i];
                if (p <= 0.0005) continue;
                built.Add(strokes[i].BuildGeometry(p));
            }

            double dotR = 0.0;
            var dotCenter = new Point(288.0, 66.0);
            if (Preset == M3HelloSplashPreset.Twins)
            {
                double dotRaw = Interval(_elapsed, 1.46, 1.72);
                dotR = dotRaw > 0.001 ? 6.5 * EaseOutBack(dotRaw) : 0.0;
            }

            using (context.PushTransform(Matrix.CreateTranslation(0.0, 2.5)))
            {
                foreach (var geom in built)
                    context.DrawGeometry(null, shadowPen, geom);

                if (dotR > 0.05)
                    context.DrawEllipse(shadowBrush, null, dotCenter, dotR * 1.12, dotR * 1.12);
            }

            foreach (var geom in built)
                context.DrawGeometry(null, inkPen, geom);

            if (dotR > 0.05)
                context.DrawEllipse(inkBrush, null, dotCenter, dotR, dotR);
        }
    }

    private static double Interval(double elapsed, double start, double end)
        => Math.Clamp((elapsed - start) / (end - start), 0.0, 1.0);

    private static double EaseInOutCubic(double t)
    {
        t = Math.Clamp(t, 0.0, 1.0);
        return t < 0.5
            ? 4.0 * t * t * t
            : 1.0 - Math.Pow(-2.0 * t + 2.0, 3.0) * 0.5;
    }

    private static double EaseCursiveBlend(double t)
    {
        t = Math.Clamp(t, 0.0, 1.0);
        double sine = -(Math.Cos(Math.PI * t) - 1.0) * 0.5;
        double cubic = EaseInOutCubic(t);
        return sine * 0.55 + cubic * 0.45;
    }

    private static double EaseOutBack(double t)
    {
        t = Math.Clamp(t, 0.0, 1.0);
        if (t <= 0.0) return 0.0;
        if (t >= 1.0) return 1.0;
        const double s = 2.4;
        double u = t - 1.0;
        return Math.Max(0.0, 1.0 + (s + 1.0) * u * u * u + s * u * u);
    }

    private static HandwrittenStroke[] BuildTwinsStrokes()
    {
        var s1 = new CubicSegment[]
        {
            new(new Point(46, 47), new Point(78, 40), new Point(112, 39), new Point(144, 41)),
            new(new Point(144, 41), new Point(160, 42), new Point(173, 42), new Point(184, 40))
        };

        var s2 = new CubicSegment[]
        {
            new(new Point(116, 42), new Point(113, 76), new Point(108, 114), new Point(103, 148))
        };

        var s3 = new CubicSegment[]
        {
            new(new Point(150, 108), new Point(154, 98), new Point(160, 92), new Point(166, 92)),
            new(new Point(166, 92), new Point(162, 120), new Point(162, 148), new Point(179, 148)),
            new(new Point(179, 148), new Point(194, 148), new Point(202, 122), new Point(207, 96)),
            new(new Point(207, 96), new Point(202, 122), new Point(203, 148), new Point(221, 148)),
            new(new Point(221, 148), new Point(237, 148), new Point(245, 122), new Point(250, 94)),
            new(new Point(250, 94), new Point(255, 113), new Point(271, 113), new Point(283, 94)),
            new(new Point(283, 94), new Point(277, 118), new Point(272, 148), new Point(287, 148)),
            new(new Point(287, 148), new Point(301, 148), new Point(310, 120), new Point(317, 95)),
            new(new Point(317, 95), new Point(314, 112), new Point(310, 130), new Point(307, 148)),
            new(new Point(307, 148), new Point(313, 120), new Point(325, 92), new Point(343, 92)),
            new(new Point(343, 92), new Point(358, 92), new Point(356, 120), new Point(353, 140)),
            new(new Point(353, 140), new Point(352, 148), new Point(358, 150), new Point(369, 146)),
            new(new Point(369, 146), new Point(373, 144), new Point(376, 141), new Point(378, 138))
        };

        var s4 = new CubicSegment[]
        {
            new(new Point(445, 100), new Point(441, 91), new Point(421, 89), new Point(411, 99)),
            new(new Point(411, 99), new Point(403, 107), new Point(411, 116), new Point(427, 120)),
            new(new Point(427, 120), new Point(443, 124), new Point(451, 134), new Point(441, 143)),
            new(new Point(441, 143), new Point(431, 152), new Point(411, 151), new Point(402, 141))
        };

        return
        [
            HandwrittenStroke.FromSegments(s1, resampleStep: 1.4),
            HandwrittenStroke.FromSegments(s2, resampleStep: 1.4),
            HandwrittenStroke.FromSegments(s3, resampleStep: 1.4),
            HandwrittenStroke.FromSegments(s4, resampleStep: 1.4)
        ];
    }

    private static HandwrittenStroke[] BuildHelloStrokes()
    {
        // "h" loop + stem
        var s1 = new CubicSegment[]
        {
            new(new Point(64, 146), new Point(84, 112), new Point(108, 62), new Point(98, 42)),
            new(new Point(98, 42), new Point(90, 34), new Point(80, 56), new Point(78, 148)),
            new(new Point(78, 148), new Point(84, 112), new Point(98, 92), new Point(116, 92)),
            new(new Point(116, 92), new Point(132, 92), new Point(126, 148), new Point(144, 148))
        };

        // "e - l - l - o"
        var s2 = new CubicSegment[]
        {
            new(new Point(144, 148), new Point(164, 144), new Point(188, 126), new Point(188, 104)),
            new(new Point(188, 104), new Point(188, 90), new Point(162, 92), new Point(162, 124)),
            new(new Point(162, 124), new Point(162, 150), new Point(194, 154), new Point(220, 120)),
            new(new Point(220, 120), new Point(242, 90), new Point(252, 42), new Point(240, 38)),
            new(new Point(240, 38), new Point(228, 36), new Point(222, 148), new Point(248, 148)),
            new(new Point(248, 148), new Point(272, 148), new Point(304, 86), new Point(292, 38)),
            new(new Point(292, 38), new Point(280, 36), new Point(274, 148), new Point(304, 148)),
            new(new Point(304, 148), new Point(322, 148), new Point(332, 118), new Point(352, 96)),
            new(new Point(352, 96), new Point(372, 92), new Point(394, 112), new Point(384, 138)),
            new(new Point(384, 138), new Point(372, 156), new Point(342, 148), new Point(344, 120)),
            new(new Point(344, 120), new Point(346, 96), new Point(376, 98), new Point(414, 118))
        };

        return
        [
            HandwrittenStroke.FromSegments(s1, resampleStep: 1.4),
            HandwrittenStroke.FromSegments(s2, resampleStep: 1.4)
        ];
    }

    private readonly record struct CubicSegment(Point P0, Point P1, Point P2, Point P3)
    {
        public Point Evaluate(double t)
        {
            double u = 1.0 - t;
            double uu = u * u;
            double tt = t * t;
            double uuu = uu * u;
            double ttt = tt * t;
            return new Point(
                uuu * P0.X + 3.0 * uu * t * P1.X + 3.0 * u * tt * P2.X + ttt * P3.X,
                uuu * P0.Y + 3.0 * uu * t * P1.Y + 3.0 * u * tt * P2.Y + ttt * P3.Y);
        }
    }

    private sealed class HandwrittenStroke
    {
        private readonly Point[] _points;
        private readonly double[] _cumLengths;
        private readonly double _totalLength;

        private HandwrittenStroke(Point[] points, double[] cumLengths)
        {
            _points = points;
            _cumLengths = cumLengths;
            _totalLength = cumLengths.Length > 0 ? cumLengths[^1] : 0.0;
        }

        public static HandwrittenStroke FromSegments(CubicSegment[] segments, double resampleStep)
        {
            var raw = new List<Point>(segments.Length * 32);
            foreach (var seg in segments)
            {
                const int sub = 40;
                for (int i = 0; i <= sub; i++)
                {
                    if (i == 0 && raw.Count > 0) continue;
                    raw.Add(seg.Evaluate(i / (double)sub));
                }
            }

            var rawCum = new double[raw.Count];
            for (int i = 1; i < raw.Count; i++)
            {
                double dx = raw[i].X - raw[i - 1].X;
                double dy = raw[i].Y - raw[i - 1].Y;
                rawCum[i] = rawCum[i - 1] + Math.Sqrt(dx * dx + dy * dy);
            }

            double total = rawCum[^1];
            int steps = Math.Max(2, (int)Math.Ceiling(total / resampleStep));
            var resampled = new Point[steps + 1];
            var cumLengths = new double[steps + 1];

            int rawIdx = 1;
            resampled[0] = raw[0];
            cumLengths[0] = 0.0;

            for (int s = 1; s <= steps; s++)
            {
                double target = (s == steps) ? total : s * (total / steps);
                while (rawIdx < rawCum.Length - 1 && rawCum[rawIdx] < target)
                    rawIdx++;

                double prevL = rawCum[rawIdx - 1];
                double nextL = rawCum[rawIdx];
                double span = nextL - prevL;
                double alpha = span > 1e-6 ? Math.Clamp((target - prevL) / span, 0.0, 1.0) : 0.0;

                Point a = raw[rawIdx - 1];
                Point b = raw[rawIdx];
                var pt = new Point(a.X + (b.X - a.X) * alpha, a.Y + (b.Y - a.Y) * alpha);
                resampled[s] = pt;

                double segDx = pt.X - resampled[s - 1].X;
                double segDy = pt.Y - resampled[s - 1].Y;
                cumLengths[s] = cumLengths[s - 1] + Math.Sqrt(segDx * segDx + segDy * segDy);
            }

            return new HandwrittenStroke(resampled, cumLengths);
        }

        public StreamGeometry BuildGeometry(double progress)
        {
            var geom = new StreamGeometry();
            double targetDist = Math.Clamp(progress, 0.0, 1.0) * _totalLength;

            using (var ctx = geom.Open())
            {
                ctx.BeginFigure(_points[0], isFilled: false);
                for (int i = 1; i < _points.Length; i++)
                {
                    if (_cumLengths[i] <= targetDist || progress >= 0.9999)
                    {
                        ctx.LineTo(_points[i]);
                    }
                    else
                    {
                        double prevL = _cumLengths[i - 1];
                        double segLen = _cumLengths[i] - prevL;
                        double alpha = segLen > 1e-6 ? Math.Clamp((targetDist - prevL) / segLen, 0.0, 1.0) : 0.0;
                        ctx.LineTo(new Point(
                            _points[i - 1].X + (_points[i].X - _points[i - 1].X) * alpha,
                            _points[i - 1].Y + (_points[i].Y - _points[i - 1].Y) * alpha));
                        break;
                    }
                }
                ctx.EndFigure(isClosed: false);
            }

            return geom;
        }
    }
}
