using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public enum M3SkeletonVariant
{
    Rounded,
    Circle,
    Text,
    Pill
}

/// <summary>
/// Material Design 3 Skeleton placeholder loader with smooth 1.4s diagonal shimmer sweep
/// supporting Rounded, Circle, Pill, and multi-line Text variants with automatic vsync suspension.
/// </summary>
public sealed class M3Skeleton : Control
{
    public static readonly StyledProperty<M3SkeletonVariant> VariantProperty =
        AvaloniaProperty.Register<M3Skeleton, M3SkeletonVariant>(nameof(Variant), M3SkeletonVariant.Rounded);

    public static readonly StyledProperty<double> CornerRadiusProperty =
        AvaloniaProperty.Register<M3Skeleton, double>(nameof(CornerRadius), 12.0);

    public static readonly StyledProperty<bool> IsAnimatingProperty =
        AvaloniaProperty.Register<M3Skeleton, bool>(nameof(IsAnimating), true);

    public static readonly StyledProperty<int> LineCountProperty =
        AvaloniaProperty.Register<M3Skeleton, int>(nameof(LineCount), 1);

    public static readonly StyledProperty<double> LineHeightProperty =
        AvaloniaProperty.Register<M3Skeleton, double>(nameof(LineHeight), 14.0);

    public static readonly StyledProperty<double> LineSpacingProperty =
        AvaloniaProperty.Register<M3Skeleton, double>(nameof(LineSpacing), 8.0);

    public M3SkeletonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public double CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public new bool IsAnimating
    {
        get => GetValue(IsAnimatingProperty);
        set => SetValue(IsAnimatingProperty, value);
    }

    public int LineCount
    {
        get => GetValue(LineCountProperty);
        set => SetValue(LineCountProperty, value);
    }

    public double LineHeight
    {
        get => GetValue(LineHeightProperty);
        set => SetValue(LineHeightProperty, value);
    }

    public double LineSpacing
    {
        get => GetValue(LineSpacingProperty);
        set => SetValue(LineSpacingProperty, value);
    }

    private readonly M3VsyncLoop _loop;
    private double _elapsed;

    static M3Skeleton()
    {
        AffectsRender<M3Skeleton>(
            VariantProperty,
            CornerRadiusProperty,
            IsAnimatingProperty,
            LineCountProperty,
            LineHeightProperty,
            LineSpacingProperty);
        AffectsMeasure<M3Skeleton>(
            VariantProperty,
            LineCountProperty,
            LineHeightProperty,
            LineSpacingProperty);
    }

    public M3Skeleton()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;
        ClipToBounds = true;

        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Variant == M3SkeletonVariant.Text)
        {
            int lines = Math.Max(1, LineCount);
            double lh = Math.Max(6.0, LineHeight);
            double ls = Math.Max(2.0, LineSpacing);
            double totalH = lines * lh + Math.Max(0, lines - 1) * ls;
            double w = double.IsInfinity(availableSize.Width) ? 240.0 : availableSize.Width;
            return new Size(w, totalH);
        }

        if (Variant == M3SkeletonVariant.Circle)
        {
            double side = !double.IsNaN(Width) && Width > 0
                ? Width
                : (!double.IsNaN(Height) && Height > 0 ? Height : 44.0);
            return new Size(side, side);
        }

        double rw = !double.IsNaN(Width) && Width > 0
            ? Width
            : (double.IsInfinity(availableSize.Width) ? 200.0 : availableSize.Width);
        double rh = !double.IsNaN(Height) && Height > 0 ? Height : (Variant == M3SkeletonVariant.Pill ? 32.0 : 48.0);
        return new Size(rw, rh);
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
        if (change.Property == IsAnimatingProperty || change.Property == IsVisibleProperty)
            SyncLoop();
    }

    private void SyncLoop()
    {
        if (IsAnimating && IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not null)
            _loop.Start();
        else
            _loop.Stop();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsAnimating || !IsEffectivelyVisible)
            return false;

        _elapsed = (_elapsed + dt) % 1.4;
        InvalidateVisual();
        return true;
    }

    public override void Render(DrawingContext context)
    {
        if (IsAnimating && IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not null && !_loop.IsRunning)
            _loop.Start();

        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 2 || h <= 2)
            return;

        IBrush baseBrush = this.FindResource("M3SurfaceContainerHighest") as IBrush ?? new SolidColorBrush(Color.FromRgb(220, 220, 226));

        double cycleT = IsAnimating ? (_elapsed / 1.4) : 0.35;
        double centerX = -0.45 + cycleT * 1.90;
        IBrush? shimmerBrush = null;
        if (IsAnimating)
        {
            shimmerBrush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(centerX - 0.35, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(centerX + 0.35, 0.35, RelativeUnit.Relative),
                GradientStops =
                {
                    new(Color.FromArgb(0, 255, 255, 255), 0.0),
                    new(Color.FromArgb(68, 255, 255, 255), 0.5),
                    new(Color.FromArgb(0, 255, 255, 255), 1.0)
                }
            };
        }

        if (Variant == M3SkeletonVariant.Text)
        {
            int lines = Math.Max(1, LineCount);
            double lh = Math.Max(6.0, LineHeight);
            double ls = Math.Max(2.0, LineSpacing);
            double r = lh * 0.5;
            for (int i = 0; i < lines; i++)
            {
                double lineW = (lines > 1 && i == lines - 1) ? w * 0.68 : w;
                double y = i * (lh + ls);
                if (y >= h)
                    break;
                var rect = new Rect(0, y, lineW, Math.Min(lh, h - y));
                DrawShimmerBox(context, rect, r, baseBrush, shimmerBrush);
            }
            return;
        }

        if (Variant == M3SkeletonVariant.Circle)
        {
            double side = Math.Min(w, h);
            var rect = new Rect((w - side) * 0.5, (h - side) * 0.5, side, side);
            DrawShimmerBox(context, rect, side * 0.5, baseBrush, shimmerBrush);
            return;
        }

        double radius = Variant == M3SkeletonVariant.Pill ? Math.Min(w, h) * 0.5 : Math.Max(0.0, CornerRadius);
        DrawShimmerBox(context, new Rect(0, 0, w, h), radius, baseBrush, shimmerBrush);
    }

    private static void DrawShimmerBox(DrawingContext context, Rect rect, double radius, IBrush baseBrush, IBrush? shimmerBrush)
    {
        var rounded = new RoundedRect(rect, radius);
        using (context.PushClip(rounded))
        {
            context.FillRectangle(baseBrush, rect);
            if (shimmerBrush is not null)
                context.FillRectangle(shimmerBrush, rect);
        }
    }
}
