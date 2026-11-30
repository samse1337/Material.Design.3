using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Material Design 3 Expressive Slider with 4dp track gaps around a vertical pill handle,
/// discrete step tick marks, optional centered anchor, and spring-animated floating value indicator.
/// </summary>
public sealed class M3Slider : Control
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<M3Slider, double>(nameof(Minimum), 0.0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<M3Slider, double>(nameof(Maximum), 100.0);

    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<M3Slider, double>(nameof(Value), 40.0, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<double> StepFrequencyProperty =
        AvaloniaProperty.Register<M3Slider, double>(nameof(StepFrequency), 0.0);

    public static readonly StyledProperty<bool> IsCenteredProperty =
        AvaloniaProperty.Register<M3Slider, bool>(nameof(IsCentered), false);

    public static readonly StyledProperty<bool> ShowValueIndicatorProperty =
        AvaloniaProperty.Register<M3Slider, bool>(nameof(ShowValueIndicator), true);

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double StepFrequency
    {
        get => GetValue(StepFrequencyProperty);
        set => SetValue(StepFrequencyProperty, value);
    }

    public bool IsCentered
    {
        get => GetValue(IsCenteredProperty);
        set => SetValue(IsCenteredProperty, value);
    }

    public bool ShowValueIndicator
    {
        get => GetValue(ShowValueIndicatorProperty);
        set => SetValue(ShowValueIndicatorProperty, value);
    }

    private readonly M3SpringSolver _bubbleSolver = new(0.0, 0.64, 580);
    private readonly M3SpringSolver _handleWidthSolver = new(4.0, 0.72, 680);
    private readonly M3VsyncLoop _loop;
    private bool _dragging;

    static M3Slider()
    {
        AffectsRender<M3Slider>(MinimumProperty, MaximumProperty, ValueProperty, StepFrequencyProperty, IsCenteredProperty, IsEnabledProperty);
    }

    public M3Slider()
    {
        Height = 48;
        Cursor = M3Cursors.Hand;
        ClipToBounds = false;
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _dragging = true;
        e.Pointer.Capture(this);
        UpdateFromPointer(e.GetPosition(this).X);
        RetargetInteraction();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_dragging)
            UpdateFromPointer(e.GetPosition(this).X);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_dragging) return;
        _dragging = false;
        e.Pointer.Capture(null);
        RetargetInteraction();
    }

    private void UpdateFromPointer(double x)
    {
        double pad = 12.0;
        double trackW = Math.Max(1.0, Bounds.Width - pad * 2.0);
        double frac = Math.Clamp((x - pad) / trackW, 0.0, 1.0);
        double raw = Minimum + frac * (Maximum - Minimum);
        if (StepFrequency > 0.0001)
            raw = Minimum + Math.Round((raw - Minimum) / StepFrequency) * StepFrequency;
        Value = Math.Clamp(raw, Minimum, Maximum);
    }

    private void RetargetInteraction()
    {
        _bubbleSolver.ConfigureForCurrentScheme(0.62, 580, 0.92, 960);
        _handleWidthSolver.ConfigureForCurrentScheme(0.70, 680, 0.92, 980);
        _bubbleSolver.SetTarget(_dragging && ShowValueIndicator ? 1.0 : 0.0);
        _handleWidthSolver.SetTarget(_dragging ? 2.5 : 4.0);
        _loop.Start();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool m1 = _bubbleSolver.Step(dt);
        bool m2 = _handleWidthSolver.Step(dt);
        InvalidateVisual();
        return m1 || m2;
    }

    public override void Render(DrawingContext context)
    {
        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 24) return;

        double pad = 12.0;
        double left = pad;
        double right = w - pad;
        double span = Math.Max(1.0, right - left);
        double midY = h * 0.5;
        double trackH = 12.0;
        double trackR = 6.0;
        double gap = 6.0;

        double frac = Maximum > Minimum ? Math.Clamp((Value - Minimum) / (Maximum - Minimum), 0.0, 1.0) : 0.0;
        double thumbX = left + frac * span;

        IBrush primary = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
        IBrush trackBg = this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.DimGray;
        IBrush onPrimary = this.FindResource("M3OnPrimary") as IBrush ?? Brushes.White;
        IBrush invSurface = this.FindResource("M3InverseSurface") as IBrush ?? Brushes.Black;
        IBrush invOnSurface = this.FindResource("M3InverseOnSurface") as IBrush ?? Brushes.White;

        using var disabledOp = IsEnabled ? default : context.PushOpacity(0.38);

        if (IsCentered)
        {
            double centerX = left + span * 0.5;
            if (left < Math.Min(centerX, thumbX) - gap)
            {
                double segEnd = Math.Max(left, Math.Min(centerX, thumbX) - gap);
                if (segEnd - left > 4)
                    context.FillRectangle(trackBg, new Rect(left, midY - trackH * 0.5, segEnd - left, trackH), (float)trackR);
            }
            if (right > Math.Max(centerX, thumbX) + gap)
            {
                double segStart = Math.Min(right, Math.Max(centerX, thumbX) + gap);
                if (right - segStart > 4)
                    context.FillRectangle(trackBg, new Rect(segStart, midY - trackH * 0.5, right - segStart, trackH), (float)trackR);
            }
            double actStart = Math.Min(centerX, thumbX);
            double actEnd = Math.Max(centerX, thumbX);
            if (thumbX > centerX) actEnd = Math.Max(actStart, thumbX - gap);
            else actStart = Math.Min(actEnd, thumbX + gap);

            if (actEnd - actStart > 2)
                context.FillRectangle(primary, new Rect(actStart, midY - trackH * 0.5, actEnd - actStart, trackH), 4);
        }
        else
        {
            double activeEnd = Math.Max(left, thumbX - gap);
            if (activeEnd - left > 4)
                context.FillRectangle(primary, new Rect(left, midY - trackH * 0.5, activeEnd - left, trackH), (float)trackR);

            double inactiveStart = Math.Min(right, thumbX + gap);
            if (right - inactiveStart > 4)
                context.FillRectangle(trackBg, new Rect(inactiveStart, midY - trackH * 0.5, right - inactiveStart, trackH), (float)trackR);
        }

        // Discrete tick dots
        if (StepFrequency > 0.0001 && Maximum > Minimum)
        {
            int steps = (int)Math.Floor((Maximum - Minimum) / StepFrequency);
            if (steps is > 1 and <= 40)
            {
                for (int i = 0; i <= steps; i++)
                {
                    double tf = i / (double)steps;
                    double tx = left + tf * span;
                    if (Math.Abs(tx - thumbX) < 10) continue;
                    bool inActive = IsCentered
                        ? (tx >= Math.Min(left + span * 0.5, thumbX) && tx <= Math.Max(left + span * 0.5, thumbX))
                        : tx <= thumbX;
                    context.DrawEllipse(inActive ? onPrimary : primary, null, new Point(tx, midY), 2.0, 2.0);
                }
            }
        }

        // Expressive vertical pill handle
        double hw = Math.Clamp(_handleWidthSolver.Value, 2.0, 6.0);
        double hh = 36.0;
        context.FillRectangle(primary, new Rect(thumbX - hw * 0.5, midY - hh * 0.5, hw, hh), (float)(hw * 0.5));

        // Floating pill value indicator bubble during drag
        double b = Math.Clamp(_bubbleSolver.Value, 0.0, 1.15);
        if (b > 0.02)
        {
            using (context.PushOpacity(Math.Clamp(b, 0, 1)))
            {
                string labelText = StepFrequency >= 1 || StepFrequency <= 0
                    ? Math.Round(Value).ToString(CultureInfo.InvariantCulture)
                    : Value.ToString("0.#", CultureInfo.InvariantCulture);

                var ft = new FormattedText(labelText, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold), 12, invOnSurface);
                double bw = Math.Max(34, ft.Width + 18);
                double bh = 28;
                double by = midY - hh * 0.5 - 8 - bh * b;
                var bubbleRect = new Rect(thumbX - bw * 0.5, by, bw, bh);
                context.FillRectangle(invSurface, bubbleRect, 14);
                context.DrawText(ft, new Point(bubbleRect.X + (bw - ft.Width) * 0.5, bubbleRect.Y + (bh - ft.Height) * 0.5));
            }
        }
    }
}

/// <summary>
/// Material Design 3 Expressive Range Slider with dual vertical pill handles and gapped active segment.
/// </summary>
public sealed class M3RangeSlider : Control
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<M3RangeSlider, double>(nameof(Minimum), 0.0);

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<M3RangeSlider, double>(nameof(Maximum), 100.0);

    public static readonly StyledProperty<double> RangeStartProperty =
        AvaloniaProperty.Register<M3RangeSlider, double>(nameof(RangeStart), 25.0, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<double> RangeEndProperty =
        AvaloniaProperty.Register<M3RangeSlider, double>(nameof(RangeEnd), 75.0, defaultBindingMode: BindingMode.TwoWay);

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double RangeStart
    {
        get => GetValue(RangeStartProperty);
        set => SetValue(RangeStartProperty, value);
    }

    public double RangeEnd
    {
        get => GetValue(RangeEndProperty);
        set => SetValue(RangeEndProperty, value);
    }

    private int _activeThumb; // 0 = none, 1 = start, 2 = end

    static M3RangeSlider()
    {
        AffectsRender<M3RangeSlider>(MinimumProperty, MaximumProperty, RangeStartProperty, RangeEndProperty);
    }

    public M3RangeSlider()
    {
        Height = 48;
        Cursor = M3Cursors.Hand;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        double x = e.GetPosition(this).X;
        double val = PositionToValue(x);
        _activeThumb = Math.Abs(val - RangeStart) <= Math.Abs(val - RangeEnd) ? 1 : 2;
        e.Pointer.Capture(this);
        ApplyValue(val);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_activeThumb != 0)
            ApplyValue(PositionToValue(e.GetPosition(this).X));
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        _activeThumb = 0;
        e.Pointer.Capture(null);
    }

    private double PositionToValue(double x)
    {
        double pad = 12.0;
        double trackW = Math.Max(1.0, Bounds.Width - pad * 2.0);
        double frac = Math.Clamp((x - pad) / trackW, 0.0, 1.0);
        return Minimum + frac * (Maximum - Minimum);
    }

    private void ApplyValue(double val)
    {
        if (_activeThumb == 1)
            RangeStart = Math.Clamp(val, Minimum, RangeEnd);
        else if (_activeThumb == 2)
            RangeEnd = Math.Clamp(val, RangeStart, Maximum);
    }

    public override void Render(DrawingContext context)
    {
        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 24) return;

        double pad = 12.0;
        double left = pad;
        double right = w - pad;
        double span = Math.Max(1.0, right - left);
        double midY = h * 0.5;
        double trackH = 12.0;
        double gap = 6.0;

        double total = Math.Max(1e-6, Maximum - Minimum);
        double x1 = left + Math.Clamp((RangeStart - Minimum) / total, 0, 1) * span;
        double x2 = left + Math.Clamp((RangeEnd - Minimum) / total, 0, 1) * span;

        IBrush primary = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
        IBrush trackBg = this.FindResource("M3SecondaryContainer") as IBrush ?? Brushes.DimGray;

        if (x1 - gap - left > 4)
            context.FillRectangle(trackBg, new Rect(left, midY - trackH * 0.5, x1 - gap - left, trackH), 6);
        if (x2 - gap - (x1 + gap) > 2)
            context.FillRectangle(primary, new Rect(x1 + gap, midY - trackH * 0.5, (x2 - gap) - (x1 + gap), trackH), 4);
        if (right - (x2 + gap) > 4)
            context.FillRectangle(trackBg, new Rect(x2 + gap, midY - trackH * 0.5, right - (x2 + gap), trackH), 6);

        context.FillRectangle(primary, new Rect(x1 - 2, midY - 18, 4, 36), 2);
        context.FillRectangle(primary, new Rect(x2 - 2, midY - 18, 4, 36), 2);
    }
}
