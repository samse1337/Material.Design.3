using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Vsync-driven Material 3 radial ripple overlay originating at pointer press coordinates.
/// Enforces wall-clock lifetime bounds and clears immediately on hide so ripples never freeze.
/// </summary>
public sealed class M3RippleLayer : Control
{
    private sealed class RippleInstance
    {
        public required Point Origin { get; init; }
        public required double MaxRadius { get; init; }
        public required DateTime CreatedUtc { get; init; }
        public DateTime? ReleasedUtc { get; set; }
    }

    public static readonly StyledProperty<IBrush?> RippleBrushProperty =
        AvaloniaProperty.Register<M3RippleLayer, IBrush?>(nameof(RippleBrush));

    public static readonly StyledProperty<CornerRadius> ClipCornerRadiusProperty =
        AvaloniaProperty.Register<M3RippleLayer, CornerRadius>(nameof(ClipCornerRadius));

    public static readonly StyledProperty<Control?> HostControlProperty =
        AvaloniaProperty.Register<M3RippleLayer, Control?>(nameof(HostControl));

    public IBrush? RippleBrush
    {
        get => GetValue(RippleBrushProperty);
        set => SetValue(RippleBrushProperty, value);
    }

    public CornerRadius ClipCornerRadius
    {
        get => GetValue(ClipCornerRadiusProperty);
        set => SetValue(ClipCornerRadiusProperty, value);
    }

    public Control? HostControl
    {
        get => GetValue(HostControlProperty);
        set => SetValue(HostControlProperty, value);
    }

    private readonly List<RippleInstance> _ripples = [];
    private readonly M3VsyncLoop _loop;
    private Control? _host;
    private int _cleanupGeneration;

    public M3RippleLayer()
    {
        IsHitTestVisible = false;
        _loop = new M3VsyncLoop(this, OnFrame, ClearRipples);
        EffectiveViewportChanged += (_, _) =>
        {
            if (!IsEffectivelyVisible)
            {
                ClearRipples();
                return;
            }

            if (_ripples.Count > 0)
            {
                PruneExpired(DateTime.UtcNow);
                if (_ripples.Count == 0)
                    ClearRipples();
                else
                {
                    InvalidateVisual();
                    _loop.Start();
                }
            }
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachHost(HostControl ?? FindInteractiveHost());
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        DetachHost();
        ClearRipples();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HostControlProperty && TopLevel.GetTopLevel(this) is not null)
        {
            AttachHost(HostControl ?? FindInteractiveHost());
        }
    }

    private void ClearRipples()
    {
        _cleanupGeneration++;
        _loop.Stop();
        if (_ripples.Count > 0)
        {
            _ripples.Clear();
            InvalidateVisual();
        }
    }

    private Control? FindInteractiveHost()
    {
        if (TemplatedParent is Control templatedControl)
            return templatedControl;

        Control? firstBorder = null;
        for (var p = Parent as Control; p is not null; p = p.Parent as Control)
        {
            if (p is Button or ToggleButton or RadioButton or M3Card or M3ListItem or M3Chip or M3Button or M3IconButton or M3Fab)
                return p;
            firstBorder ??= p as Border;
        }
        return firstBorder ?? Parent as Control;
    }

    private void AttachHost(Control? host)
    {
        if (ReferenceEquals(_host, host)) return;
        DetachHost();
        _host = host;
        if (_host is null) return;

        _host.AddHandler(PointerPressedEvent, OnHostPointerPressed, RoutingStrategies.Tunnel, true);
        _host.AddHandler(PointerReleasedEvent, OnHostPointerReleased, RoutingStrategies.Tunnel, true);
        _host.AddHandler(PointerCaptureLostEvent, OnHostPointerCaptureLost, RoutingStrategies.Tunnel, true);
        _host.AddHandler(PointerExitedEvent, OnHostPointerExited, RoutingStrategies.Tunnel, true);
    }

    private void DetachHost()
    {
        if (_host is null) return;
        _host.RemoveHandler(PointerPressedEvent, OnHostPointerPressed);
        _host.RemoveHandler(PointerReleasedEvent, OnHostPointerReleased);
        _host.RemoveHandler(PointerCaptureLostEvent, OnHostPointerCaptureLost);
        _host.RemoveHandler(PointerExitedEvent, OnHostPointerExited);
        _host = null;
    }

    private void OnHostPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        TriggerRipple(e.GetPosition(this));
    }

    public void TriggerRipple(Point origin)
    {
        double dx = Math.Max(origin.X, Bounds.Width - origin.X);
        double dy = Math.Max(origin.Y, Bounds.Height - origin.Y);
        double maxR = Math.Sqrt(dx * dx + dy * dy) + 12.0;

        _ripples.Add(new RippleInstance
        {
            Origin = origin,
            MaxRadius = Math.Max(24.0, maxR),
            CreatedUtc = DateTime.UtcNow
        });

        int gen = ++_cleanupGeneration;
        Avalonia.Threading.DispatcherTimer.RunOnce(() =>
        {
            if (gen != _cleanupGeneration) return;
            PruneExpired(DateTime.UtcNow);
            if (_ripples.Count == 0)
            {
                _loop.Stop();
                InvalidateVisual();
            }
        }, TimeSpan.FromMilliseconds(600));

        _loop.Start();
        InvalidateVisual();
    }

    private void OnHostPointerReleased(object? sender, PointerReleasedEventArgs e) => ReleaseActiveRipples();
    private void OnHostPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e) => ReleaseActiveRipples();
    private void OnHostPointerExited(object? sender, PointerEventArgs e) => ReleaseActiveRipples();

    private void ReleaseActiveRipples()
    {
        var now = DateTime.UtcNow;
        foreach (var r in _ripples)
            r.ReleasedUtc ??= now;
    }

    private bool PruneExpired(DateTime now)
    {
        bool pruned = false;
        for (int i = _ripples.Count - 1; i >= 0; i--)
        {
            var r = _ripples[i];
            double totalElapsed = (now - r.CreatedUtc).TotalSeconds;
            if (totalElapsed > 0.55)
            {
                _ripples.RemoveAt(i);
                pruned = true;
                continue;
            }

            if (!r.ReleasedUtc.HasValue && totalElapsed > 0.28)
                r.ReleasedUtc = r.CreatedUtc.AddSeconds(0.28);

            if (r.ReleasedUtc.HasValue && (now - r.ReleasedUtc.Value).TotalSeconds > 0.22)
            {
                _ripples.RemoveAt(i);
                pruned = true;
            }
        }
        return pruned;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
        {
            ClearRipples();
            return false;
        }

        PruneExpired(DateTime.UtcNow);
        InvalidateVisual();
        return _ripples.Count > 0;
    }

    public override void Render(DrawingContext context)
    {
        if (_ripples.Count == 0 || Bounds.Width <= 0 || Bounds.Height <= 0)
            return;

        if (!IsEffectivelyVisible)
        {
            ClearRipples();
            return;
        }

        var now = DateTime.UtcNow;
        bool pruned = PruneExpired(now);
        if (_ripples.Count == 0)
        {
            if (pruned) _loop.Stop();
            return;
        }

        if (!_loop.IsRunning)
            _loop.Start();

        var clipRect = new RoundedRect(new Rect(Bounds.Size), ClipCornerRadius);
        using (context.PushClip(clipRect))
        {
            IBrush baseBrush = RippleBrush
                ?? this.FindResource("M3OnSurface") as IBrush
                ?? Brushes.White;

            Color ink = (baseBrush as ISolidColorBrush)?.Color ?? Colors.White;

            foreach (var r in _ripples)
            {
                double elapsedSeconds = Math.Max(0, (now - r.CreatedUtc).TotalSeconds);
                double expandProgress = Math.Clamp(elapsedSeconds / 0.28, 0, 1);
                double easedRadius = M3SpringEasing.DefaultEffects.Ease(expandProgress) * r.MaxRadius;

                double releaseElapsed = r.ReleasedUtc.HasValue
                    ? Math.Max(0, (now - r.ReleasedUtc.Value).TotalSeconds)
                    : 0.0;
                double fadeProgress = r.ReleasedUtc.HasValue
                    ? Math.Clamp(releaseElapsed / 0.20, 0, 1)
                    : 0.0;
                double alphaFactor = 1.0 - M3SpringEasing.FastEffects.Ease(fadeProgress);

                byte alpha = (byte)Math.Clamp(32.0 * alphaFactor, 0, 36);
                if (alpha == 0) continue;

                var brush = new SolidColorBrush(Color.FromArgb(alpha, ink.R, ink.G, ink.B));
                context.DrawEllipse(brush, null, r.Origin, easedRadius, easedRadius);
            }
        }
    }
}
