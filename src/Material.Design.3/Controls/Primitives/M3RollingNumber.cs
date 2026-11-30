using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Material 3 Expressive spring-driven rolling counter for numeric metrics (e.g. "12.4h", "45m", "1,280").
/// Digit characters ('0'-'9') roll smoothly through vertical odometer drums with right-to-left stagger.
/// </summary>
public sealed class M3RollingNumber : Control
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<M3RollingNumber, string>(nameof(Text), "0");

    public static readonly StyledProperty<double> FontSizeProperty =
        AvaloniaProperty.Register<M3RollingNumber, double>(nameof(FontSize), 20.0);

    public static readonly StyledProperty<FontWeight> FontWeightProperty =
        AvaloniaProperty.Register<M3RollingNumber, FontWeight>(nameof(FontWeight), FontWeight.SemiBold);

    public static readonly StyledProperty<FontFamily> FontFamilyProperty =
        AvaloniaProperty.Register<M3RollingNumber, FontFamily>(nameof(FontFamily), FontFamily.Default);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<M3RollingNumber, IBrush?>(nameof(Foreground));

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public double FontSize
    {
        get => GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public FontWeight FontWeight
    {
        get => GetValue(FontWeightProperty);
        set => SetValue(FontWeightProperty, value);
    }

    public FontFamily FontFamily
    {
        get => GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    private sealed class CharSlot
    {
        public char Char { get; set; }
        public bool IsDigit { get; set; }
        public M3SpringSolver Solver { get; } = new(0.0, 0.72, 340);
        public double StaggerDelay { get; set; }
        public double TargetValue { get; set; }
    }

    private readonly List<CharSlot> _slots = [];
    private readonly M3VsyncLoop _loop;
    private double _elapsedSinceChange;
    private bool _hasAnimatedEntrance;
    private string _lastAppliedText = string.Empty;

    static M3RollingNumber()
    {
        AffectsMeasure<M3RollingNumber>(TextProperty, FontSizeProperty, FontWeightProperty, FontFamilyProperty);
        AffectsRender<M3RollingNumber>(TextProperty, FontSizeProperty, FontWeightProperty, FontFamilyProperty, ForegroundProperty);
    }

    public M3RollingNumber()
    {
        IsHitTestVisible = false;
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => OnVisibilityCheck();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RebuildSlots(Text ?? string.Empty, animateFromBelow: !_hasAnimatedEntrance);
        OnVisibilityCheck();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TextProperty)
        {
            string next = Text ?? string.Empty;
            if (!string.Equals(next, _lastAppliedText, StringComparison.Ordinal))
                RebuildSlots(next, animateFromBelow: false);
        }
        else if (change.Property == IsVisibleProperty)
        {
            OnVisibilityCheck();
        }
    }

    private void OnVisibilityCheck()
    {
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is null)
        {
            _loop.Stop();
            return;
        }

        if (!_hasAnimatedEntrance && _slots.Count > 0)
        {
            _hasAnimatedEntrance = true;
            _elapsedSinceChange = 0;
            bool anyDigit = false;
            foreach (var slot in _slots)
            {
                if (!slot.IsDigit) continue;
                anyDigit = true;
                int d = slot.Char - '0';
                slot.Solver.ConfigureForCurrentScheme(0.72, 320, 0.92, 680);
                slot.Solver.Snap(Math.Max(0, d - 2));
                slot.TargetValue = d;
                slot.Solver.SetTarget(d);
            }
            if (anyDigit)
                _loop.Start();
        }
        else if (AnySlotMoving())
        {
            _loop.Start();
        }
    }

    private void RebuildSlots(string text, bool animateFromBelow)
    {
        var previousDigits = new List<double>(_slots.Count);
        foreach (var s in _slots)
        {
            if (s.IsDigit)
                previousDigits.Add(s.Solver.Value);
        }

        _slots.Clear();
        _lastAppliedText = text;
        _elapsedSinceChange = 0;

        int digitTotal = 0;
        foreach (char c in text)
        {
            if (char.IsAsciiDigit(c)) digitTotal++;
        }

        int digitIdx = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            bool isDigit = char.IsAsciiDigit(c);
            var slot = new CharSlot { Char = c, IsDigit = isDigit };
            if (isDigit)
            {
                int targetDigit = c - '0';
                int fromRight = digitTotal - 1 - digitIdx;
                int prevIdx = previousDigits.Count - 1 - fromRight;

                slot.Solver.ConfigureForCurrentScheme(0.72, 320, 0.92, 680);
                slot.StaggerDelay = fromRight * 0.028;

                if (prevIdx >= 0 && !animateFromBelow)
                {
                    double startVal = previousDigits[prevIdx];
                    double currentMod = ((startVal % 10.0) + 10.0) % 10.0;
                    double delta = targetDigit - currentMod;
                    if (delta < -5.0) delta += 10.0;
                    else if (delta > 5.0) delta -= 10.0;
                    slot.Solver.Snap(startVal);
                    slot.TargetValue = startVal + delta;
                }
                else
                {
                    double startVal = animateFromBelow ? Math.Max(0, targetDigit - 2) : targetDigit;
                    slot.Solver.Snap(startVal);
                    slot.TargetValue = targetDigit;
                }

                slot.Solver.SetTarget(slot.TargetValue);
                digitIdx++;
            }
            _slots.Add(slot);
        }

        InvalidateMeasure();
        InvalidateVisual();

        if (IsEffectivelyVisible && TopLevel.GetTopLevel(this) is not null && AnySlotMoving())
        {
            _hasAnimatedEntrance = true;
            _loop.Start();
        }
    }

    private bool AnySlotMoving()
    {
        foreach (var slot in _slots)
        {
            if (slot.IsDigit && !slot.Solver.IsSettled)
                return true;
        }
        return false;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
            return false;

        _elapsedSinceChange += dt;
        bool anyMoving = false;
        foreach (var slot in _slots)
        {
            if (!slot.IsDigit) continue;
            if (_elapsedSinceChange >= slot.StaggerDelay)
            {
                slot.Solver.SetTarget(slot.TargetValue);
                anyMoving |= slot.Solver.Step(dt);
            }
            else if (Math.Abs(slot.Solver.Value - slot.TargetValue) > 0.002)
            {
                anyMoving = true;
            }
        }

        InvalidateVisual();
        return anyMoving;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        string text = Text ?? string.Empty;
        if (text.Length == 0)
            return new Size(0, FontSize * 1.3);

        var typeface = new Typeface(FontFamily, FontStyle.Normal, FontWeight);
        IBrush brush = ResolveBrush();
        double digitWidth = MeasureDigitCellWidth(typeface, brush);
        double totalWidth = 0;
        double maxHeight = FontSize * 1.28;

        foreach (char c in text)
        {
            if (char.IsAsciiDigit(c))
            {
                totalWidth += digitWidth;
            }
            else
            {
                var ft = CreateFormatted(c.ToString(), typeface, brush);
                totalWidth += ft.WidthIncludingTrailingWhitespace;
                maxHeight = Math.Max(maxHeight, ft.Height);
            }
        }

        return new Size(Math.Ceiling(totalWidth), Math.Ceiling(maxHeight));
    }

    public override void Render(DrawingContext context)
    {
        if (_slots.Count == 0 && !string.IsNullOrEmpty(Text))
            RebuildSlots(Text, animateFromBelow: false);

        if (IsEffectivelyVisible && !_loop.IsRunning && (!_hasAnimatedEntrance || AnySlotMoving()))
            OnVisibilityCheck();

        if (_slots.Count == 0)
            return;

        var typeface = new Typeface(FontFamily, FontStyle.Normal, FontWeight);
        IBrush brush = ResolveBrush();
        double digitWidth = MeasureDigitCellWidth(typeface, brush);
        var sampleFt = CreateFormatted("0", typeface, brush);
        double lineHeight = Math.Max(1.0, sampleFt.Height);
        double clipH = Math.Max(lineHeight, Bounds.Height);
        double baseY = (clipH - lineHeight) * 0.5;

        double x = 0;
        foreach (var slot in _slots)
        {
            if (!slot.IsDigit)
            {
                var ft = CreateFormatted(slot.Char.ToString(), typeface, brush);
                context.DrawText(ft, new Point(x, baseY));
                x += ft.WidthIncludingTrailingWhitespace;
                continue;
            }

            var cellRect = new Rect(x, 0, digitWidth, clipH);
            using (context.PushClip(cellRect))
            {
                double val = slot.Solver.Value;
                int lower = (int)Math.Floor(val);
                double frac = val - lower;
                int upper = lower + 1;

                int dLower = ((lower % 10) + 10) % 10;
                int dUpper = ((upper % 10) + 10) % 10;

                double yLower = baseY - frac * lineHeight;
                double yUpper = yLower + lineHeight;

                double alphaLower = Math.Clamp(1.0 - frac * 0.9, 0.0, 1.0);
                double alphaUpper = Math.Clamp(frac * 1.1, 0.0, 1.0);

                if (alphaLower > 0.02)
                {
                    var ftLow = CreateFormatted(dLower.ToString(CultureInfo.InvariantCulture), typeface, brush);
                    double cx = x + (digitWidth - ftLow.Width) * 0.5;
                    using (context.PushOpacity(alphaLower))
                        context.DrawText(ftLow, new Point(cx, yLower));
                }

                if (alphaUpper > 0.02 && frac > 0.002)
                {
                    var ftUp = CreateFormatted(dUpper.ToString(CultureInfo.InvariantCulture), typeface, brush);
                    double cx = x + (digitWidth - ftUp.Width) * 0.5;
                    using (context.PushOpacity(alphaUpper))
                        context.DrawText(ftUp, new Point(cx, yUpper));
                }
            }

            x += digitWidth;
        }
    }

    private IBrush ResolveBrush() =>
        Foreground ?? this.FindResource("M3OnSurface") as IBrush ?? Brushes.White;

    private double MeasureDigitCellWidth(Typeface typeface, IBrush brush)
    {
        var ft = CreateFormatted("8", typeface, brush);
        return Math.Ceiling(ft.Width + 0.5);
    }

    private FormattedText CreateFormatted(string text, Typeface typeface, IBrush brush) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, FontSize, brush);
}
