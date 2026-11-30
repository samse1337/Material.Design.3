using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public enum M3CarouselLayout
{
    MultiBrowse,
    Hero,
    CenterAligned,
    Uncontained
}

public sealed class M3CarouselItem
{
    public string Title { get; init; } = string.Empty;
    public string? Subtitle { get; init; }
    public string? Tag { get; init; }
    public Bitmap? Image { get; init; }
    public Color? AccentColor { get; init; }
}

/// <summary>
/// Official Material 3 Expressive Carousel (Multi-Browse, Hero, Center-Aligned, Uncontained)
/// with continuous 120Hz spring width reallocation, subtle horizontal parallax, and optional captions.
/// </summary>
public sealed class M3ExpressiveCarousel : Control
{
    private const double CardGap = 10.0;
    private const double ParallaxMagnitude = 22.0;

    private static readonly IBrush CaptionScrimBrush = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0.38, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0, 1.0, RelativeUnit.Relative),
        GradientStops =
        {
            new(Color.FromArgb(0, 0, 0, 0), 0.0),
            new(Color.FromArgb(205, 0, 0, 0), 1.0)
        }
    };

    private static readonly IBrush SubtitleBrush = new SolidColorBrush(Color.FromArgb(215, 255, 255, 255));

    public static readonly StyledProperty<IList<M3CarouselItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3ExpressiveCarousel, IList<M3CarouselItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3ExpressiveCarousel, int>(
            nameof(SelectedIndex),
            0,
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<M3CarouselLayout> CarouselLayoutProperty =
        AvaloniaProperty.Register<M3ExpressiveCarousel, M3CarouselLayout>(nameof(CarouselLayout), M3CarouselLayout.MultiBrowse);

    public static readonly StyledProperty<ICommand?> SelectItemCommandProperty =
        AvaloniaProperty.Register<M3ExpressiveCarousel, ICommand?>(nameof(SelectItemCommand));

    public IList<M3CarouselItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public M3CarouselLayout CarouselLayout
    {
        get => GetValue(CarouselLayoutProperty);
        set => SetValue(CarouselLayoutProperty, value);
    }

    public ICommand? SelectItemCommand
    {
        get => GetValue(SelectItemCommandProperty);
        set => SetValue(SelectItemCommandProperty, value);
    }

    private readonly M3SpringSolver _focusSolver = new(0.0, 0.78, 360);
    private readonly M3VsyncLoop _loop;
    private readonly List<(int Index, Rect Rect)> _hitRects = new(8);
    private INotifyCollectionChanged? _subscribedCollection;
    private int _hoveredIndex = -1;
    private bool _hasInitialized;

    static M3ExpressiveCarousel()
    {
        AffectsRender<M3ExpressiveCarousel>(ItemsSourceProperty, SelectedIndexProperty, CarouselLayoutProperty);
    }

    public M3ExpressiveCarousel()
    {
        ClipToBounds = true;
        Cursor = M3Cursors.Hand;
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
    }

    public int ClampIndex(int idx)
    {
        int count = ItemsSource?.Count ?? 0;
        return count <= 0 ? 0 : Math.Clamp(idx, 0, count - 1);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachCollection(ItemsSource);
        UpdateCursor();
        int clamped = ClampIndex(SelectedIndex);
        if (!_hasInitialized)
        {
            _focusSolver.Snap(clamped);
            _hasInitialized = true;
        }
        else
        {
            _focusSolver.SetTarget(clamped);
        }
        SyncLoop();
        InvalidateVisual();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        DetachCollection();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            AttachCollection(ItemsSource);
            UpdateCursor();
            int clamped = ClampIndex(SelectedIndex);
            _focusSolver.Snap(clamped);
            InvalidateVisual();
        }
        else if (change.Property == SelectedIndexProperty)
        {
            int clamped = ClampIndex(SelectedIndex);
            if (!_hasInitialized || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
            {
                _focusSolver.Snap(clamped);
                InvalidateVisual();
            }
            else
            {
                _focusSolver.ConfigureForCurrentScheme(0.76, 360, 0.92, 680);
                _focusSolver.SetTarget(clamped);
                _loop.Start();
            }
        }
        else if (change.Property == IsVisibleProperty)
        {
            SyncLoop();
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        int hit = HitTestCard(e.GetPosition(this));
        if (hit != _hoveredIndex)
        {
            _hoveredIndex = hit;
            InvalidateVisual();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (_hoveredIndex != -1)
        {
            _hoveredIndex = -1;
            InvalidateVisual();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        int hit = HitTestCard(e.GetPosition(this));
        if (hit >= 0 && ItemsSource is { } items && hit < items.Count)
        {
            SelectIndex(hit);
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (ItemsSource is not { Count: > 1 } items)
            return;

        double delta = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? -e.Delta.X : -e.Delta.Y;
        if (Math.Abs(delta) < 0.05)
            return;

        int next = delta > 0
            ? (ClampIndex(SelectedIndex) + 1) % items.Count
            : (ClampIndex(SelectedIndex) - 1 + items.Count) % items.Count;
        SelectIndex(next);
        e.Handled = true;
    }

    public void SelectIndex(int index)
    {
        if (ItemsSource is not { Count: > 0 } items)
            return;

        int clamped = Math.Clamp(index, 0, items.Count - 1);
        SelectedIndex = clamped;
        if (SelectItemCommand?.CanExecute(items[clamped]) == true)
            SelectItemCommand.Execute(items[clamped]);
    }

    private int HitTestCard(Point pos)
    {
        for (int i = _hitRects.Count - 1; i >= 0; i--)
        {
            if (_hitRects[i].Rect.Contains(pos))
                return _hitRects[i].Index;
        }
        return -1;
    }

    private void AttachCollection(IList<M3CarouselItem>? source)
    {
        DetachCollection();
        if (source is INotifyCollectionChanged observable)
        {
            _subscribedCollection = observable;
            _subscribedCollection.CollectionChanged += OnCollectionChanged;
        }
    }

    private void DetachCollection()
    {
        if (_subscribedCollection is not null)
        {
            _subscribedCollection.CollectionChanged -= OnCollectionChanged;
            _subscribedCollection = null;
        }
    }

    private void UpdateCursor()
    {
        Cursor = (ItemsSource?.Count ?? 0) > 1
            ? M3Cursors.Hand
            : M3Cursors.Default;
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        UpdateCursor();
        int clamped = ClampIndex(SelectedIndex);
        if (e.Action == NotifyCollectionChangedAction.Reset)
            _focusSolver.Snap(clamped);
        else
            _focusSolver.SetTarget(clamped);

        SyncLoop();
        InvalidateVisual();
    }

    private void SyncLoop()
    {
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is null)
        {
            _loop.Stop();
            return;
        }

        if (!_focusSolver.IsSettled)
            _loop.Start();
        else
            _loop.Stop();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
            return false;

        bool moving = _focusSolver.Step(dt);
        InvalidateVisual();
        return moving;
    }

    public override void Render(DrawingContext context)
    {
        if (IsEffectivelyVisible && !_focusSolver.IsSettled && !_loop.IsRunning)
            _loop.Start();

        _hitRects.Clear();
        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 8 || h <= 8 || ItemsSource is not { Count: > 0 } items)
            return;

        int count = items.Count;
        IBrush surfaceBg = this.FindResource("M3SurfaceContainerLowest") as IBrush ?? Brushes.Black;
        IBrush cardBg = this.FindResource("M3SurfaceContainer") as IBrush ?? Brushes.DimGray;
        IBrush outlineBrush = this.FindResource("M3OutlineVariant") as IBrush ?? Brushes.Gray;
        IBrush primaryBrush = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;

        if (count == 1)
        {
            var singleRect = new Rect(0, 0, w, h);
            DrawCardContent(context, items[0], singleRect, 20.0, 1.0, 0.0, surfaceBg, cardBg);
            context.DrawRectangle(null, new Pen(outlineBrush, 1.0), singleRect.Deflate(0.5), 20.0, 20.0);
            _hitRects.Add((0, singleRect));
            return;
        }

        double focus = Math.Clamp(_focusSolver.Value, 0.0, Math.Max(0, count - 1));
        var slots = new List<(int Index, double Weight, double Dist)>(5);
        double totalWeight = 0;

        for (int i = 0; i < count; i++)
        {
            double dist = i - focus;
            double absDist = Math.Abs(dist);
            double weight = ComputeSlotWeight(absDist, count, CarouselLayout);
            if (weight > 0.004)
            {
                slots.Add((i, weight, dist));
                totalWeight += weight;
            }
        }

        if (slots.Count == 0 || totalWeight <= 0)
            return;

        double totalGaps = Math.Max(0, slots.Count - 1) * CardGap;
        double usableWidth = Math.Max(1.0, w - totalGaps);

        double cursorX = 0;
        for (int s = 0; s < slots.Count; s++)
        {
            var (idx, weight, dist) = slots[s];
            double absDist = Math.Abs(dist);
            double cardW = usableWidth * (weight / totalWeight);
            var cardRect = new Rect(cursorX, 0, cardW, h);
            cursorX += cardW + CardGap;

            if (cardW < 4)
                continue;

            _hitRects.Add((idx, cardRect));

            double heroFactor = Math.Clamp(1.0 - absDist, 0.0, 1.0);
            double radius = 12.0 + 10.0 * heroFactor;

            DrawCardContent(context, items[idx], cardRect, radius, heroFactor, dist, surfaceBg, cardBg);

            if (idx == _hoveredIndex && heroFactor <= 0.72)
            {
                context.DrawRectangle(null, new Pen(primaryBrush, 1.75), cardRect.Deflate(1.0), radius, radius);
            }
            else
            {
                context.DrawRectangle(null, new Pen(outlineBrush, 1.0), cardRect.Deflate(0.5), radius, radius);
            }
        }
    }

    private static void DrawCardContent(
        DrawingContext context,
        M3CarouselItem item,
        Rect cardRect,
        double radius,
        double heroFactor,
        double dist,
        IBrush surfaceBg,
        IBrush cardBg)
    {
        var rounded = new RoundedRect(cardRect, radius);
        using (context.PushClip(rounded))
        {
            Color accent = item.AccentColor ?? Color.FromRgb(103, 80, 164);
            var gradient = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new(accent, 0.0),
                    new(Color.FromRgb((byte)(accent.R / 2), (byte)(accent.G / 2), (byte)Math.Min(255, accent.B / 2 + 24)), 1.0)
                }
            };

            context.FillRectangle(item.Image is not null ? (heroFactor > 0.5 ? surfaceBg : cardBg) : gradient, cardRect);

            if (item.Image is { } bmp && bmp.Size.Width > 0 && bmp.Size.Height > 0)
            {
                double parallaxX = Math.Clamp(-dist * ParallaxMagnitude, -ParallaxMagnitude * 1.4, ParallaxMagnitude * 1.4);
                Rect dest = ComputeUniformToFill(bmp.Size, cardRect, parallaxX);
                context.DrawImage(bmp, dest);
            }

            if (heroFactor <= 0.65)
            {
                double dimAlpha = 0.28 + 0.14 * Math.Min(1.0, Math.Abs(dist) - 0.35);
                context.FillRectangle(new SolidColorBrush(Colors.Black, dimAlpha), cardRect);
            }

            // Bottom gradient scrim + Title/Subtitle for cards wide enough to display labels
            if (!string.IsNullOrEmpty(item.Title) && cardRect.Width >= 110)
            {
                context.FillRectangle(CaptionScrimBrush, cardRect);

                double alpha = Math.Clamp((cardRect.Width - 100) / 80.0, 0.2, 1.0);
                using (context.PushOpacity(alpha))
                {
                    double textWidth = Math.Max(40, cardRect.Width - 28);
                    const double bottomPad = 14.0;
                    bool showSubtitle = !string.IsNullOrEmpty(item.Subtitle) && cardRect.Width >= 160;
                    FormattedText? subFt = null;
                    double subHeight = 0;

                    if (showSubtitle)
                    {
                        subFt = new FormattedText(
                            item.Subtitle!,
                            CultureInfo.CurrentCulture,
                            FlowDirection.LeftToRight,
                            new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Normal),
                            12,
                            SubtitleBrush)
                        {
                            MaxTextWidth = textWidth,
                            MaxLineCount = 2,
                            Trimming = TextTrimming.CharacterEllipsis
                        };
                        subHeight = subFt.Height;
                    }

                    var titleFt = new FormattedText(
                        item.Title,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold),
                        16,
                        Brushes.White)
                    {
                        MaxTextWidth = textWidth,
                        MaxLineCount = 1,
                        Trimming = TextTrimming.CharacterEllipsis
                    };

                    double subY = cardRect.Bottom - bottomPad - subHeight;
                    double titleY = showSubtitle
                        ? subY - 4.0 - titleFt.Height
                        : cardRect.Bottom - bottomPad - titleFt.Height;

                    context.DrawText(titleFt, new Point(cardRect.X + 14, titleY));
                    if (subFt is not null)
                    {
                        context.DrawText(subFt, new Point(cardRect.X + 14, subY));
                    }
                }
            }
        }
    }

    private static double ComputeSlotWeight(double absDist, int count, M3CarouselLayout layout)
    {
        if (count == 1) return 1.0;

        if (count == 2)
        {
            double t = Math.Clamp(absDist, 0.0, 1.0);
            return Lerp(0.76, 0.24, SmoothStep(t));
        }

        return layout switch
        {
            M3CarouselLayout.Hero => absDist <= 1.0
                ? Lerp(1.00, 0.16, SmoothStep(absDist))
                : (absDist <= 1.8 ? Lerp(0.16, 0.0, SmoothStep((absDist - 1.0) / 0.8)) : 0.0),

            M3CarouselLayout.CenterAligned => absDist <= 1.0
                ? Lerp(0.86, 0.34, SmoothStep(absDist))
                : (absDist <= 2.1 ? Lerp(0.34, 0.0, SmoothStep((absDist - 1.0) / 1.1)) : 0.0),

            M3CarouselLayout.Uncontained => absDist <= 1.0
                ? Lerp(0.60, 0.56, SmoothStep(absDist))
                : (absDist <= 2.4 ? Lerp(0.56, 0.0, SmoothStep((absDist - 1.0) / 1.4)) : 0.0),

            _ => absDist <= 1.0
                ? Lerp(1.00, 0.28, SmoothStep(absDist))
                : (absDist <= 2.0
                    ? Lerp(0.28, 0.12, SmoothStep(absDist - 1.0))
                    : (absDist <= 2.45 ? Lerp(0.12, 0.0, SmoothStep((absDist - 2.0) / 0.45)) : 0.0))
        };
    }

    private static Rect ComputeUniform(Size src, Rect bounds, double shiftX)
    {
        double scale = Math.Min(bounds.Width / src.Width, bounds.Height / src.Height);
        double dw = src.Width * scale;
        double dh = src.Height * scale;
        double x = bounds.X + (bounds.Width - dw) * 0.5 + shiftX;
        double y = bounds.Y + (bounds.Height - dh) * 0.5;
        return new Rect(x, y, dw, dh);
    }

    private static Rect ComputeUniformToFill(Size src, Rect bounds, double shiftX)
    {
        double scale = Math.Max(bounds.Width / src.Width, bounds.Height / src.Height);
        double dw = Math.Max(src.Width * scale, bounds.Width + ParallaxMagnitude * 3.0);
        double dh = dw * (src.Height / src.Width);
        if (dh < bounds.Height)
        {
            dh = bounds.Height;
            dw = dh * (src.Width / src.Height);
        }
        double x = bounds.X + (bounds.Width - dw) * 0.5 + shiftX;
        double y = bounds.Y + (bounds.Height - dh) * 0.5;
        return new Rect(x, y, dw, dh);
    }

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
    private static double SmoothStep(double t)
    {
        t = Math.Clamp(t, 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }
}
