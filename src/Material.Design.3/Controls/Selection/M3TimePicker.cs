using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Time Picker featuring an interactive 12h/24h radial clock dial
/// with spring-sweeping selector arm, AM/PM segmented toggle, and Dial &lt;-&gt; Keyboard input mode.
/// </summary>
public sealed class M3TimePicker : Control
{
    public static readonly StyledProperty<int> HourProperty =
        AvaloniaProperty.Register<M3TimePicker, int>(nameof(Hour), 9, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<int> MinuteProperty =
        AvaloniaProperty.Register<M3TimePicker, int>(nameof(Minute), 30, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> Is24HourProperty =
        AvaloniaProperty.Register<M3TimePicker, bool>(nameof(Is24Hour), false);

    public static readonly StyledProperty<bool> IsSelectingMinutesProperty =
        AvaloniaProperty.Register<M3TimePicker, bool>(nameof(IsSelectingMinutes), false);

    public static readonly StyledProperty<bool> IsInputModeProperty =
        AvaloniaProperty.Register<M3TimePicker, bool>(nameof(IsInputMode), false);

    public int Hour
    {
        get => GetValue(HourProperty);
        set => SetValue(HourProperty, Math.Clamp(value, 0, 23));
    }

    public int Minute
    {
        get => GetValue(MinuteProperty);
        set => SetValue(MinuteProperty, Math.Clamp(value, 0, 59));
    }

    public bool Is24Hour
    {
        get => GetValue(Is24HourProperty);
        set => SetValue(Is24HourProperty, value);
    }

    public bool IsSelectingMinutes
    {
        get => GetValue(IsSelectingMinutesProperty);
        set => SetValue(IsSelectingMinutesProperty, value);
    }

    public bool IsInputMode
    {
        get => GetValue(IsInputModeProperty);
        set => SetValue(IsInputModeProperty, value);
    }

    public string FormattedTime => Is24Hour
        ? $"{Hour:00}:{Minute:00}"
        : $"{(Hour % 12 == 0 ? 12 : Hour % 12):00}:{Minute:00} {(Hour >= 12 ? "PM" : "AM")}";

    private sealed class ClockDialCanvas : Control
    {
        private readonly M3TimePicker _owner;
        private readonly M3SpringSolver _angleSolver = new(0, 0.72, 540);
        private readonly M3VsyncLoop _loop;
        private bool _dragging;
        private double _currentTargetDeg;

        public ClockDialCanvas(M3TimePicker owner)
        {
            _owner = owner;
            Width = 240;
            Height = 240;
            Cursor = M3Cursors.Hand;
            _loop = new M3VsyncLoop(this, OnFrame);
            SnapToOwner();
        }

        public void SyncAngle(bool snap)
        {
            double target = ComputeTargetDegrees();
            double delta = target - _currentTargetDeg;
            while (delta > 180) delta -= 360;
            while (delta < -180) delta += 360;
            _currentTargetDeg += delta;

            _angleSolver.ConfigureForCurrentScheme(0.70, 560, 0.92, 920);
            _angleSolver.SetTarget(_currentTargetDeg);
            if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
            {
                _angleSolver.Snap(_currentTargetDeg);
                InvalidateVisual();
            }
            else
            {
                _loop.Start();
            }
        }

        private void SnapToOwner()
        {
            _currentTargetDeg = ComputeTargetDegrees();
            _angleSolver.Snap(_currentTargetDeg);
        }

        private double ComputeTargetDegrees()
        {
            if (_owner.IsSelectingMinutes)
                return _owner.Minute * 6.0;
            int h12 = _owner.Hour % 12;
            return h12 * 30.0;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            _loop.Stop();
            base.OnDetachedFromVisualTree(e);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            _dragging = true;
            e.Pointer.Capture(this);
            UpdateValueFromPoint(e.GetPosition(this));
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (_dragging) UpdateValueFromPoint(e.GetPosition(this));
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (!_dragging) return;
            _dragging = false;
            e.Pointer.Capture(null);
            if (!_owner.IsSelectingMinutes)
                _owner.IsSelectingMinutes = true;
        }

        private void UpdateValueFromPoint(Point pt)
        {
            double cx = Bounds.Width * 0.5;
            double cy = Bounds.Height * 0.5;
            double dx = pt.X - cx;
            double dy = pt.Y - cy;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            double angleRad = Math.Atan2(dy, dx) + Math.PI * 0.5;
            double deg = (angleRad * 180.0 / Math.PI + 360.0) % 360.0;

            if (_owner.IsSelectingMinutes)
            {
                int min = ((int)Math.Round(deg / 6.0)) % 60;
                _owner.Minute = min;
            }
            else
            {
                int step = ((int)Math.Round(deg / 30.0)) % 12;
                if (_owner.Is24Hour)
                {
                    bool inner = dist < (Math.Min(Bounds.Width, Bounds.Height) * 0.31);
                    _owner.Hour = inner ? (step == 0 ? 0 : step + 12) : (step == 0 ? 12 : step);
                }
                else
                {
                    bool pm = _owner.Hour >= 12;
                    int h12 = step == 0 ? 12 : step;
                    _owner.Hour = pm ? (h12 == 12 ? 12 : h12 + 12) : (h12 == 12 ? 0 : h12);
                }
            }
            InvalidateVisual();
        }

        private bool OnFrame(double dt, TimeSpan _)
        {
            bool moving = _angleSolver.Step(dt);
            InvalidateVisual();
            return moving;
        }

        public override void Render(DrawingContext context)
        {
            double size = Math.Min(Bounds.Width, Bounds.Height);
            if (size < 40) return;
            double r = size * 0.5;
            var center = new Point(Bounds.Width * 0.5, Bounds.Height * 0.5);

            IBrush dialBg = this.FindResource("M3SurfaceContainerHighest") as IBrush ?? Brushes.DimGray;
            IBrush primary = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
            IBrush onPrimary = this.FindResource("M3OnPrimary") as IBrush ?? Brushes.White;
            IBrush onSurface = this.FindResource("M3OnSurface") as IBrush ?? Brushes.White;

            context.DrawEllipse(dialBg, null, center, r, r);

            bool innerRing24 = !_owner.IsSelectingMinutes && _owner.Is24Hour && (_owner.Hour == 0 || _owner.Hour >= 13);
            double outerR = r - 24.0;
            double innerR = r - 58.0;
            double armR = innerRing24 ? innerR : outerR;

            double armRad = (_angleSolver.Value - 90.0) * Math.PI / 180.0;
            var knobPt = new Point(center.X + Math.Cos(armRad) * armR, center.Y + Math.Sin(armRad) * armR);

            context.DrawEllipse(primary, null, center, 4.0, 4.0);
            context.DrawLine(new Pen(primary, 2.0), center, knobPt);
            context.DrawEllipse(primary, null, knobPt, 18.0, 18.0);

            if (_owner.IsSelectingMinutes)
            {
                for (int i = 0; i < 12; i++)
                {
                    int val = (i * 5) % 60;
                    double rad = (i * 30.0 - 90.0) * Math.PI / 180.0;
                    var p = new Point(center.X + Math.Cos(rad) * outerR, center.Y + Math.Sin(rad) * outerR);
                    bool active = Math.Abs(val - _owner.Minute) < 3;
                    DrawDialLabel(context, val.ToString("00", CultureInfo.InvariantCulture), p, 13, active ? onPrimary : onSurface);
                }
            }
            else
            {
                for (int i = 1; i <= 12; i++)
                {
                    double rad = (i * 30.0 - 90.0) * Math.PI / 180.0;
                    var p = new Point(center.X + Math.Cos(rad) * outerR, center.Y + Math.Sin(rad) * outerR);
                    int cmp = _owner.Is24Hour ? i : (i == 12 ? (_owner.Hour % 12 == 0 ? i : -1) : (_owner.Hour % 12 == i ? i : -1));
                    bool activeOuter = _owner.Is24Hour ? _owner.Hour == i : (i == (_owner.Hour % 12 == 0 ? 12 : _owner.Hour % 12));
                    DrawDialLabel(context, i.ToString(CultureInfo.InvariantCulture), p, 14, activeOuter ? onPrimary : onSurface);

                    if (_owner.Is24Hour)
                    {
                        int h24 = i == 12 ? 0 : i + 12;
                        var pi = new Point(center.X + Math.Cos(rad) * innerR, center.Y + Math.Sin(rad) * innerR);
                        bool activeInner = _owner.Hour == h24;
                        DrawDialLabel(context, h24.ToString("00", CultureInfo.InvariantCulture), pi, 11.5, activeInner ? onPrimary : onSurface);
                    }
                }
            }
        }

        private static void DrawDialLabel(DrawingContext context, string text, Point center, double fontSize, IBrush brush)
        {
            var ft = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Medium), fontSize, brush);
            context.DrawText(ft, new Point(center.X - ft.Width * 0.5, center.Y - ft.Height * 0.5));
        }
    }

    private readonly Border _card;
    private readonly Border _hourPill;
    private readonly TextBlock _hourText;
    private readonly Border _minPill;
    private readonly TextBlock _minText;
    private readonly StackPanel _ampmStack;
    private readonly Border _amBtn;
    private readonly Border _pmBtn;
    private readonly ClockDialCanvas _dial;
    private readonly M3IconButton _modeBtn;
    private readonly StackPanel _inputRow;
    private readonly TextBox _hourInput;
    private readonly TextBox _minInput;

    public M3TimePicker()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;

        var eyebrow = new TextBlock { Text = "SELECT TIME", FontSize = 11, FontWeight = FontWeight.SemiBold };
        eyebrow.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _hourText = new TextBlock { FontSize = 36, FontWeight = FontWeight.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        _hourPill = new Border
        {
            Width = 84,
            Height = 68,
            CornerRadius = new CornerRadius(12),
            Cursor = M3Cursors.Hand,
            Child = _hourText
        };
        _hourPill.PointerPressed += (_, _) => IsSelectingMinutes = false;

        var colon = new TextBlock { Text = ":", FontSize = 36, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0) };
        colon.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _minText = new TextBlock { FontSize = 36, FontWeight = FontWeight.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        _minPill = new Border
        {
            Width = 84,
            Height = 68,
            CornerRadius = new CornerRadius(12),
            Cursor = M3Cursors.Hand,
            Child = _minText
        };
        _minPill.PointerPressed += (_, _) => IsSelectingMinutes = true;

        _amBtn = CreatePeriodButton("AM", isPm: false);
        _pmBtn = CreatePeriodButton("PM", isPm: true);
        _ampmStack = new StackPanel
        {
            Spacing = 2,
            Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _amBtn, _pmBtn }
        };

        var displayRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Children = { _hourPill, colon, _minPill, _ampmStack }
        };

        _dial = new ClockDialCanvas(this) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 6) };

        _hourInput = new TextBox { Classes = { "m3-outlined" }, Width = 84, PlaceholderText = "HH" };
        _minInput = new TextBox { Classes = { "m3-outlined" }, Width = 84, PlaceholderText = "MM" };
        var applyBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Apply" };
        applyBtn.Click += (_, _) =>
        {
            if (int.TryParse(_hourInput.Text, out int h) && int.TryParse(_minInput.Text, out int m))
            {
                if (!Is24Hour)
                {
                    h = Math.Clamp(h, 1, 12);
                    bool pm = Hour >= 12;
                    Hour = pm ? (h == 12 ? 12 : h + 12) : (h == 12 ? 0 : h);
                }
                else
                {
                    Hour = Math.Clamp(h, 0, 23);
                }
                Minute = Math.Clamp(m, 0, 59);
                IsInputMode = false;
            }
        };

        _inputRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsVisible = false,
            Margin = new Thickness(0, 8),
            Children = { _hourInput, _minInput, applyBtn }
        };

        _modeBtn = new M3IconButton { IconKind = M3IconKind.Edit, ButtonSize = 36, IconSize = 18 };
        _modeBtn.Click += (_, _) => IsInputMode = !IsInputMode;

        var statusLbl = new TextBlock { FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
        statusLbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        var footer = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*"),
            Children = { _modeBtn, statusLbl }
        };
        Grid.SetColumn(statusLbl, 1);

        var stack = new StackPanel
        {
            Spacing = 12,
            Children = { eyebrow, displayRow, _dial, _inputRow, footer }
        };

        _card = new Border
        {
            Width = 310,
            CornerRadius = new CornerRadius(28),
            Padding = new Thickness(24, 20),
            BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 6 20 0 #26000000"),
            Child = stack
        };
        _card.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _card.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        VisualChildren.Add(_card);
        LogicalChildren.Add(_card);
        SyncDisplay(snap: true);
    }

    private Border CreatePeriodButton(string text, bool isPm)
    {
        var lbl = new TextBlock
        {
            Text = text,
            FontSize = 13,
            FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        var btn = new Border
        {
            Width = 48,
            Height = 32,
            CornerRadius = isPm ? new CornerRadius(0, 0, 8, 8) : new CornerRadius(8, 8, 0, 0),
            BorderThickness = new Thickness(1),
            Cursor = M3Cursors.Hand,
            Child = lbl
        };
        btn.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3Outline"));
        btn.PointerPressed += (_, _) =>
        {
            if (isPm && Hour < 12) Hour += 12;
            else if (!isPm && Hour >= 12) Hour -= 12;
        };
        return btn;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _card.Measure(availableSize);
        return _card.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _card.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == HourProperty
            || change.Property == MinuteProperty
            || change.Property == Is24HourProperty
            || change.Property == IsSelectingMinutesProperty
            || change.Property == IsInputModeProperty)
        {
            SyncDisplay(snap: change.Property == Is24HourProperty);
        }
    }

    private void SyncDisplay(bool snap)
    {
        int dispH = Is24Hour ? Hour : (Hour % 12 == 0 ? 12 : Hour % 12);
        _hourText.Text = dispH.ToString("00", CultureInfo.InvariantCulture);
        _minText.Text = Minute.ToString("00", CultureInfo.InvariantCulture);

        M3BrushBind.SetResource(_hourPill, Border.BackgroundProperty, this, !IsSelectingMinutes ? "M3PrimaryContainer" : "M3SurfaceContainerHighest");
        M3BrushBind.SetResource(_hourText, TextBlock.ForegroundProperty, this, !IsSelectingMinutes ? "M3OnPrimaryContainer" : "M3OnSurface");

        M3BrushBind.SetResource(_minPill, Border.BackgroundProperty, this, IsSelectingMinutes ? "M3PrimaryContainer" : "M3SurfaceContainerHighest");
        M3BrushBind.SetResource(_minText, TextBlock.ForegroundProperty, this, IsSelectingMinutes ? "M3OnPrimaryContainer" : "M3OnSurface");

        _ampmStack.IsVisible = !Is24Hour;
        bool isPm = Hour >= 12;
        M3BrushBind.SetResource(_amBtn, Border.BackgroundProperty, this, !isPm ? "M3TertiaryContainer" : "M3SurfaceContainerHighest");
        M3BrushBind.SetResource((TextBlock)_amBtn.Child!, TextBlock.ForegroundProperty, this, !isPm ? "M3OnTertiaryContainer" : "M3OnSurfaceVariant");
        M3BrushBind.SetResource(_pmBtn, Border.BackgroundProperty, this, isPm ? "M3TertiaryContainer" : "M3SurfaceContainerHighest");
        M3BrushBind.SetResource((TextBlock)_pmBtn.Child!, TextBlock.ForegroundProperty, this, isPm ? "M3OnTertiaryContainer" : "M3OnSurfaceVariant");

        _dial.IsVisible = !IsInputMode;
        _inputRow.IsVisible = IsInputMode;
        _modeBtn.IconKind = IsInputMode ? M3IconKind.Clock : M3IconKind.Edit;
        if (IsInputMode)
        {
            _hourInput.Text = _hourText.Text;
            _minInput.Text = _minText.Text;
        }

        _dial.SyncAngle(snap);
        _dial.InvalidateVisual();
    }
}
