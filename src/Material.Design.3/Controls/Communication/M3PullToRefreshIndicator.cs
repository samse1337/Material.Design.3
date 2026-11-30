using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public enum M3PullToRefreshState
{
    Idle,
    Pulling,
    Ready,
    Refreshing,
    Completing
}

/// <summary>
/// Material Design 3 Pull-to-Refresh container &amp; floating 44dp spring puck indicator.
/// Tracks pointer drag downward or programmatic <see cref="SetPullDistance"/>/<see cref="TriggerRefresh"/> calls
/// with proportional rotation/arc fill while pulling and continuous 120Hz spinner rotation while refreshing.
/// </summary>
public sealed class M3PullToRefreshIndicator : ContentControl
{
    public static readonly StyledProperty<double> PullProgressProperty =
        AvaloniaProperty.Register<M3PullToRefreshIndicator, double>(nameof(PullProgress), 0.0);

    public static readonly StyledProperty<bool> IsRefreshingProperty =
        AvaloniaProperty.Register<M3PullToRefreshIndicator, bool>(nameof(IsRefreshing), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<double> ThresholdProperty =
        AvaloniaProperty.Register<M3PullToRefreshIndicator, double>(nameof(Threshold), 72.0);

    public double PullProgress
    {
        get => GetValue(PullProgressProperty);
        set => SetValue(PullProgressProperty, value);
    }

    public bool IsRefreshing
    {
        get => GetValue(IsRefreshingProperty);
        set => SetValue(IsRefreshingProperty, value);
    }

    public double Threshold
    {
        get => GetValue(ThresholdProperty);
        set => SetValue(ThresholdProperty, value);
    }

    public M3PullToRefreshState RefreshState { get; private set; } = M3PullToRefreshState.Idle;

    public event EventHandler? RefreshRequested;

    private sealed class RefreshPuckVisual : Control
    {
        public double Progress;
        public bool Refreshing;
        public double SpinElapsed;

        static RefreshPuckVisual()
        {
            AffectsRender<RefreshPuckVisual>();
        }

        public override void Render(DrawingContext context)
        {
            double size = Math.Min(Bounds.Width, Bounds.Height);
            if (size <= 8)
                return;

            IBrush primary = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
            IBrush track = this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.LightGray;

            var center = new Point(Bounds.Width * 0.5, Bounds.Height * 0.5);
            double radius = size * 0.30;
            const double stroke = 2.6;
            var pen = new Pen(primary, stroke, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
            var subtleTrackPen = new Pen(track, stroke, lineCap: PenLineCap.Round);

            context.DrawEllipse(null, subtleTrackPen, center, radius, radius);

            double startDeg;
            double sweepDeg;
            bool drawArrow = false;

            if (Refreshing)
            {
                const double cycleDuration = 1.25;
                double totalCycles = SpinElapsed / cycleDuration;
                double cycleIdx = Math.Floor(totalCycles);
                double phase = totalCycles - cycleIdx;

                double head = SmoothStep(Math.Clamp(phase / 0.5, 0.0, 1.0));
                double tail = SmoothStep(Math.Clamp((phase - 0.5) / 0.5, 0.0, 1.0));
                const double span = 225.0;
                startDeg = -90.0 + (SpinElapsed * 190.0) + (cycleIdx * span) + (tail * span);
                sweepDeg = Math.Clamp(38.0 + (head - tail) * span, 38.0, 275.0);
            }
            else
            {
                double clamped = Math.Clamp(Progress, 0.0, 1.35);
                startDeg = -90.0 + clamped * 165.0;
                sweepDeg = Math.Clamp(clamped * 280.0, 20.0, 295.0);
                drawArrow = clamped > 0.12;
            }

            DrawArc(context, pen, center, radius, startDeg, sweepDeg);

            if (drawArrow)
            {
                double endRad = (startDeg + sweepDeg) * Math.PI / 180.0;
                var tip = new Point(center.X + Math.Cos(endRad) * radius, center.Y + Math.Sin(endRad) * radius);
                double tangentRad = endRad + Math.PI * 0.5;
                double arrowLen = 4.5 * Math.Clamp(Progress, 0.3, 1.0);
                var p1 = new Point(
                    tip.X - Math.Cos(tangentRad - 0.65) * arrowLen,
                    tip.Y - Math.Sin(tangentRad - 0.65) * arrowLen);
                var p2 = new Point(
                    tip.X - Math.Cos(tangentRad + 0.65) * arrowLen,
                    tip.Y - Math.Sin(tangentRad + 0.65) * arrowLen);
                context.DrawLine(pen, p1, tip);
                context.DrawLine(pen, p2, tip);
            }
        }

        private static void DrawArc(DrawingContext context, IPen pen, Point center, double radius, double startDeg, double sweepDeg)
        {
            const int segments = 28;
            var geom = new StreamGeometry();
            using (var ctx = geom.Open())
            {
                for (int i = 0; i <= segments; i++)
                {
                    double deg = startDeg + sweepDeg * (i / (double)segments);
                    double rad = deg * Math.PI / 180.0;
                    var pt = new Point(center.X + Math.Cos(rad) * radius, center.Y + Math.Sin(rad) * radius);
                    if (i == 0)
                        ctx.BeginFigure(pt, false);
                    else
                        ctx.LineTo(pt);
                }
            }
            context.DrawGeometry(null, pen, geom);
        }

        private static double SmoothStep(double t)
        {
            t = Math.Clamp(t, 0.0, 1.0);
            return t * t * (3.0 - 2.0 * t);
        }
    }

    private readonly Border _contentHost;
    private readonly Border _puckBorder;
    private readonly RefreshPuckVisual _puckVisual;
    private readonly TranslateTransform _puckTranslate = new(0, -56);
    private readonly ScaleTransform _puckScale = new(0.65, 0.65);
    private readonly M3SpringSolver _ySolver = new(0.0, 0.72, 460);
    private readonly M3VsyncLoop _loop;
    private Point? _dragStart;
    private bool _isDragging;

    public M3PullToRefreshIndicator()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        ClipToBounds = true;

        _contentHost = new Border { Background = Brushes.Transparent };

        _puckVisual = new RefreshPuckVisual { Width = 36, Height = 36 };
        _puckBorder = new Border
        {
            Width = 44,
            Height = 44,
            CornerRadius = new CornerRadius(22),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
            IsVisible = false,
            Opacity = 0,
            BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 6 16 0 #2B000000"),
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = new TransformGroup { Children = { _puckScale, _puckTranslate } },
            Child = _puckVisual
        };
        _puckBorder.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _puckBorder.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        base.Content = new Panel { Children = { _contentHost, _puckBorder } };
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    public void SetPullDistance(double pixels)
    {
        if (IsRefreshing)
            return;

        double threshold = Math.Max(24.0, Threshold);
        double clampedDist = Math.Max(0.0, pixels);
        double progress = clampedDist / threshold;
        PullProgress = progress;

        RefreshState = progress <= 0.01
            ? M3PullToRefreshState.Idle
            : (progress >= 1.0 ? M3PullToRefreshState.Ready : M3PullToRefreshState.Pulling);

        UpdateVisualTargets(snap: !_isDragging && (TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible));
    }

    public void TriggerRefresh()
    {
        RefreshState = M3PullToRefreshState.Refreshing;
        PullProgress = 1.0;
        if (!IsRefreshing)
            IsRefreshing = true;
        RefreshRequested?.Invoke(this, EventArgs.Empty);
        UpdateVisualTargets(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
    }

    public void CompleteRefresh()
    {
        RefreshState = M3PullToRefreshState.Completing;
        PullProgress = 0.0;
        if (IsRefreshing)
            IsRefreshing = false;

        bool canAnimate = TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible;
        UpdateVisualTargets(snap: !canAnimate);
        if (!canAnimate)
            RefreshState = M3PullToRefreshState.Idle;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (IsRefreshing || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _dragStart = e.GetPosition(this);
        _isDragging = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (!_isDragging || !_dragStart.HasValue || IsRefreshing)
            return;

        double dy = e.GetPosition(this).Y - _dragStart.Value.Y;
        if (dy > 2.0)
        {
            double damped = dy * 0.65;
            SetPullDistance(damped);
        }
        else if (PullProgress > 0)
        {
            SetPullDistance(0);
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_isDragging)
            return;

        _isDragging = false;
        _dragStart = null;

        if (!IsRefreshing && PullProgress >= 1.0)
            TriggerRefresh();
        else if (!IsRefreshing)
            SetPullDistance(0);
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (_isDragging)
        {
            _isDragging = false;
            _dragStart = null;
            if (!IsRefreshing)
                SetPullDistance(0);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && change.NewValue is not Panel)
        {
            var userContent = change.NewValue;
            base.Content = _contentHost.Parent;
            _contentHost.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
        }
        else if (change.Property == IsRefreshingProperty)
        {
            RefreshState = IsRefreshing
                ? M3PullToRefreshState.Refreshing
                : (PullProgress > 0.01 ? M3PullToRefreshState.Completing : M3PullToRefreshState.Idle);
            UpdateVisualTargets(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
        }
        else if (change.Property == PullProgressProperty)
        {
            if (!IsRefreshing)
            {
                RefreshState = PullProgress <= 0.01
                    ? M3PullToRefreshState.Idle
                    : (PullProgress >= 1.0 ? M3PullToRefreshState.Ready : M3PullToRefreshState.Pulling);
            }
            UpdateVisualTargets(snap: !_isDragging && (TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible));
        }
    }

    private void UpdateVisualTargets(bool snap)
    {
        double targetFactor = IsRefreshing ? 1.0 : Math.Clamp(PullProgress, 0.0, 1.35);
        _ySolver.ConfigureForCurrentScheme(0.72, 460, 0.90, 680);
        _ySolver.SetTarget(targetFactor);

        if (snap)
        {
            _ySolver.Snap(targetFactor);
            ApplyVisuals(targetFactor);
            if (!IsRefreshing && targetFactor <= 0.01)
                RefreshState = M3PullToRefreshState.Idle;
            _loop.Stop();
        }
        else
        {
            _puckBorder.IsVisible = true;
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _ySolver.Step(dt);
        if (IsRefreshing)
        {
            _puckVisual.SpinElapsed += dt;
            moving = true;
        }

        ApplyVisuals(_ySolver.Value);

        if (!moving && !IsRefreshing && _ySolver.Target <= 0.01)
            RefreshState = M3PullToRefreshState.Idle;

        return moving;
    }

    private void ApplyVisuals(double factor)
    {
        double clamped = Math.Clamp(factor, 0.0, 1.35);
        bool visible = IsRefreshing || clamped > 0.02;
        _puckBorder.IsVisible = visible;
        _puckBorder.Opacity = IsRefreshing ? 1.0 : Math.Clamp(clamped * 1.25, 0.0, 1.0);

        double y = -52.0 + clamped * 68.0;
        _puckTranslate.Y = y;
        double scale = 0.65 + 0.35 * Math.Min(1.0, clamped);
        _puckScale.ScaleX = scale;
        _puckScale.ScaleY = scale;

        _puckVisual.Progress = clamped;
        _puckVisual.Refreshing = IsRefreshing;
        _puckVisual.InvalidateVisual();
    }
}
