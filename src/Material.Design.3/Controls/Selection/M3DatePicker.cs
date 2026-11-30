using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Docked/Modal Calendar Date Picker supporting Single Date &amp; Date Range modes,
/// Year Grid selector, Month navigation, Today ring, Range highlight band, and Calendar &lt;-&gt; Input toggle.
/// </summary>
public sealed class M3DatePicker : Control
{
    public static readonly StyledProperty<DateTime?> SelectedDateProperty =
        AvaloniaProperty.Register<M3DatePicker, DateTime?>(nameof(SelectedDate), DateTime.Today, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<DateTime?> RangeEndDateProperty =
        AvaloniaProperty.Register<M3DatePicker, DateTime?>(nameof(RangeEndDate), default, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsRangeModeProperty =
        AvaloniaProperty.Register<M3DatePicker, bool>(nameof(IsRangeMode), false);

    public static readonly StyledProperty<DateTime> DisplayMonthProperty =
        AvaloniaProperty.Register<M3DatePicker, DateTime>(nameof(DisplayMonth), new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));

    public static readonly StyledProperty<bool> IsInputModeProperty =
        AvaloniaProperty.Register<M3DatePicker, bool>(nameof(IsInputMode), false);

    public DateTime? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public DateTime? RangeEndDate
    {
        get => GetValue(RangeEndDateProperty);
        set => SetValue(RangeEndDateProperty, value);
    }

    public bool IsRangeMode
    {
        get => GetValue(IsRangeModeProperty);
        set => SetValue(IsRangeModeProperty, value);
    }

    public DateTime DisplayMonth
    {
        get => GetValue(DisplayMonthProperty);
        set => SetValue(DisplayMonthProperty, new DateTime(value.Year, value.Month, 1));
    }

    public bool IsInputMode
    {
        get => GetValue(IsInputModeProperty);
        set => SetValue(IsInputModeProperty, value);
    }

    private readonly Border _card;
    private readonly TextBlock _headerTitle;
    private readonly TextBlock _monthYearLabel;
    private readonly M3IconButton _modeToggleBtn;
    private readonly Grid _calendarGrid;
    private readonly WrapPanel _yearsWrap;
    private readonly ScrollViewer _yearsScroll;
    private readonly StackPanel _calendarView;
    private readonly StackPanel _inputView;
    private readonly TextBox _dateInputBox;
    private bool _selectingYears;

    public M3DatePicker()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;

        var eyebrow = new TextBlock { Text = "SELECT DATE", FontSize = 11, FontWeight = FontWeight.SemiBold };
        eyebrow.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _headerTitle = new TextBlock { FontSize = 24, FontWeight = FontWeight.SemiBold };
        _headerTitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _modeToggleBtn = new M3IconButton { IconKind = M3IconKind.Edit, ButtonSize = 36, IconSize = 18 };
        _modeToggleBtn.Click += (_, _) => IsInputMode = !IsInputMode;

        var headerGrid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
            Children =
            {
                new StackPanel { Spacing = 4, Children = { eyebrow, _headerTitle } },
                _modeToggleBtn
            }
        };
        Grid.SetColumn(_modeToggleBtn, 1);

        _monthYearLabel = new TextBlock { FontSize = 14, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        _monthYearLabel.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        var yearToggleBtn = new Border
        {
            Background = Brushes.Transparent,
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(8, 4),
            Cursor = M3Cursors.Hand,
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                Children = { _monthYearLabel, new M3Icon { Kind = M3IconKind.ChevronDown, Size = 16, VerticalAlignment = VerticalAlignment.Center } }
            }
        };
        yearToggleBtn.PointerPressed += (_, _) =>
        {
            _selectingYears = !_selectingYears;
            SyncPanels();
        };

        var prevMonthBtn = new M3IconButton { IconKind = M3IconKind.ChevronLeft, ButtonSize = 34, IconSize = 18 };
        prevMonthBtn.Click += (_, _) => DisplayMonth = DisplayMonth.AddMonths(-1);
        var nextMonthBtn = new M3IconButton { IconKind = M3IconKind.ChevronRight, ButtonSize = 34, IconSize = 18 };
        nextMonthBtn.Click += (_, _) => DisplayMonth = DisplayMonth.AddMonths(1);

        var navRow = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto,Auto"),
            Margin = new Thickness(0, 6, 0, 8),
            Children = { yearToggleBtn, prevMonthBtn, nextMonthBtn }
        };
        Grid.SetColumn(prevMonthBtn, 1);
        Grid.SetColumn(nextMonthBtn, 2);

        _calendarGrid = new Grid
        {
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        for (int c = 0; c < 7; c++)
            _calendarGrid.ColumnDefinitions.Add(new ColumnDefinition(40, GridUnitType.Pixel));
        for (int r = 0; r < 7; r++)
            _calendarGrid.RowDefinitions.Add(new RowDefinition(38, GridUnitType.Pixel));

        _yearsWrap = new WrapPanel { ItemWidth = 84, ItemHeight = 40, Margin = new Thickness(4) };
        _yearsScroll = new ScrollViewer { Height = 266, IsVisible = false, Content = _yearsWrap };
        M3ScrollGuard.IsolateWheel(_yearsScroll);

        _calendarView = new StackPanel { Children = { navRow, _calendarGrid, _yearsScroll } };

        _dateInputBox = new TextBox
        {
            Classes = { "m3-outlined" },
            PlaceholderText = "YYYY-MM-DD",
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        var inputError = new TextBlock
        {
            Text = "Invalid date — use YYYY-MM-DD",
            FontSize = 11.5,
            IsVisible = false
        };
        inputError.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3Error"));

        void TryApplyDateInput()
        {
            if (DateTime.TryParse(_dateInputBox.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            {
                inputError.IsVisible = false;
                SelectSingleOrRange(dt.Date);
                DisplayMonth = new DateTime(dt.Year, dt.Month, 1);
                IsInputMode = false;
            }
            else
            {
                inputError.IsVisible = true;
            }
        }

        _dateInputBox.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter)
            {
                TryApplyDateInput();
                e.Handled = true;
            }
        };
        var applyBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Apply" };
        applyBtn.Click += (_, _) => TryApplyDateInput();

        _inputView = new StackPanel
        {
            Spacing = 10,
            Margin = new Thickness(0, 12, 0, 4),
            IsVisible = false,
            Children = { _dateInputBox, inputError, applyBtn }
        };

        var rootStack = new StackPanel
        {
            Spacing = 10,
            Children =
            {
                headerGrid,
                new M3Divider(),
                _calendarView,
                _inputView
            }
        };

        _card = new Border
        {
            Width = 328,
            CornerRadius = new CornerRadius(24),
            Padding = new Thickness(22, 18),
            BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 6 20 0 #26000000"),
            Child = rootStack
        };
        _card.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _card.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        VisualChildren.Add(_card);
        LogicalChildren.Add(_card);

        BuildYears();
        RebuildCalendar();
        UpdateHeader();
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
        if (change.Property == SelectedDateProperty || change.Property == RangeEndDateProperty || change.Property == IsRangeModeProperty)
        {
            UpdateHeader();
            RebuildCalendar();
        }
        else if (change.Property == DisplayMonthProperty)
        {
            RebuildCalendar();
        }
        else if (change.Property == IsInputModeProperty)
        {
            _modeToggleBtn.IconKind = IsInputMode ? M3IconKind.Calendar : M3IconKind.Edit;
            _dateInputBox.Text = SelectedDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
            SyncPanels();
        }
    }

    private void SyncPanels()
    {
        _calendarView.IsVisible = !IsInputMode;
        _inputView.IsVisible = IsInputMode;
        _calendarGrid.IsVisible = !_selectingYears;
        _yearsScroll.IsVisible = _selectingYears;
    }

    private void UpdateHeader()
    {
        if (IsRangeMode)
        {
            string s = SelectedDate?.ToString("MMM d", CultureInfo.InvariantCulture) ?? "Start";
            string e = RangeEndDate?.ToString("MMM d", CultureInfo.InvariantCulture) ?? "End";
            _headerTitle.Text = $"{s} \u2013 {e}";
        }
        else
        {
            _headerTitle.Text = SelectedDate?.ToString("ddd, MMM d", CultureInfo.InvariantCulture) ?? "Pick a date";
        }
    }

    public void SelectSingleOrRange(DateTime day)
    {
        day = day.Date;
        if (!IsRangeMode)
        {
            SelectedDate = day;
            RangeEndDate = null;
            return;
        }

        if (!SelectedDate.HasValue || RangeEndDate.HasValue)
        {
            SelectedDate = day;
            RangeEndDate = null;
        }
        else if (day < SelectedDate.Value)
        {
            RangeEndDate = SelectedDate.Value;
            SelectedDate = day;
        }
        else
        {
            RangeEndDate = day;
        }
    }

    private void BuildYears()
    {
        _yearsWrap.Children.Clear();
        int baseYear = DateTime.Today.Year;
        for (int y = baseYear - 12; y <= baseYear + 12; y++)
        {
            int yr = y;
            bool isCurrent = y == DisplayMonth.Year;
            var lbl = new TextBlock
            {
                Text = y.ToString(CultureInfo.InvariantCulture),
                FontSize = 14,
                FontWeight = isCurrent ? FontWeight.SemiBold : FontWeight.Normal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            lbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable(isCurrent ? "M3OnPrimary" : "M3OnSurface"));

            var cell = new Border
            {
                Width = 76,
                Height = 34,
                CornerRadius = new CornerRadius(17),
                Cursor = M3Cursors.Hand,
                Child = lbl
            };
            if (isCurrent)
                cell.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Primary"));
            else
                cell.Background = Brushes.Transparent;

            cell.PointerPressed += (_, _) =>
            {
                DisplayMonth = new DateTime(yr, DisplayMonth.Month, 1);
                _selectingYears = false;
                BuildYears();
                SyncPanels();
            };
            _yearsWrap.Children.Add(cell);
        }
    }

    private void RebuildCalendar()
    {
        _calendarGrid.Children.Clear();
        _monthYearLabel.Text = DisplayMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

        string[] days = ["S", "M", "T", "W", "T", "F", "S"];
        for (int c = 0; c < 7; c++)
        {
            var dow = new TextBlock
            {
                Text = days[c],
                FontSize = 12,
                FontWeight = FontWeight.Medium,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            dow.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
            Grid.SetColumn(dow, c);
            Grid.SetRow(dow, 0);
            _calendarGrid.Children.Add(dow);
        }

        DateTime first = new(DisplayMonth.Year, DisplayMonth.Month, 1);
        int startCol = (int)first.DayOfWeek;
        int daysInMonth = DateTime.DaysInMonth(DisplayMonth.Year, DisplayMonth.Month);
        DateTime today = DateTime.Today;

        for (int d = 1; d <= daysInMonth; d++)
        {
            int idx = startCol + (d - 1);
            int row = 1 + idx / 7;
            int col = idx % 7;
            DateTime date = new(DisplayMonth.Year, DisplayMonth.Month, d);

            bool isSelectedStart = SelectedDate.HasValue && date == SelectedDate.Value.Date;
            bool isSelectedEnd = IsRangeMode && RangeEndDate.HasValue && date == RangeEndDate.Value.Date;
            bool isEndpoint = isSelectedStart || isSelectedEnd;
            bool inRange = IsRangeMode && SelectedDate.HasValue && RangeEndDate.HasValue
                           && date > SelectedDate.Value.Date && date < RangeEndDate.Value.Date;
            bool isToday = date == today;

            var numText = new TextBlock
            {
                Text = d.ToString(CultureInfo.InvariantCulture),
                FontSize = 13,
                FontWeight = isEndpoint ? FontWeight.SemiBold : FontWeight.Normal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            numText.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable(
                isEndpoint ? "M3OnPrimary" : (inRange ? "M3OnPrimaryContainer" : (isToday ? "M3Primary" : "M3OnSurface"))));

            var circle = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(17),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = M3Cursors.Hand,
                Child = numText
            };

            if (isEndpoint)
            {
                circle.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Primary"));
            }
            else if (isToday)
            {
                circle.Background = Brushes.Transparent;
                circle.BorderThickness = new Thickness(1.2);
                circle.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3Primary"));
            }
            else
            {
                circle.Background = Brushes.Transparent;
            }

            var cellWrapper = new Panel();
            bool hasMultiRange = IsRangeMode && SelectedDate.HasValue && RangeEndDate.HasValue
                                 && RangeEndDate.Value.Date > SelectedDate.Value.Date;
            if (inRange)
            {
                var band = new Border { Height = 34, VerticalAlignment = VerticalAlignment.Center };
                band.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3PrimaryContainer"));
                cellWrapper.Children.Add(band);
            }
            else if (hasMultiRange && (isSelectedStart || isSelectedEnd))
            {
                var halfBand = new Grid { ColumnDefinitions = ColumnDefinitions.Parse("*,*"), Height = 34, VerticalAlignment = VerticalAlignment.Center };
                var bandHalf = new Border();
                bandHalf.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3PrimaryContainer"));
                Grid.SetColumn(bandHalf, isSelectedStart ? 1 : 0);
                halfBand.Children.Add(bandHalf);
                cellWrapper.Children.Add(halfBand);
            }
            cellWrapper.Children.Add(circle);

            var captured = date;
            circle.PointerEntered += (_, _) =>
            {
                if (!isEndpoint) M3BrushBind.SetResource(circle, Border.BackgroundProperty, this, "M3StateHover");
            };
            circle.PointerExited += (_, _) =>
            {
                if (!isEndpoint) M3BrushBind.SetResource(circle, Border.BackgroundProperty, this, null, Brushes.Transparent);
            };
            circle.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(circle).Properties.IsLeftButtonPressed) return;
                SelectSingleOrRange(captured);
            };

            Grid.SetColumn(cellWrapper, col);
            Grid.SetRow(cellWrapper, row);
            _calendarGrid.Children.Add(cellWrapper);
        }
    }
}
