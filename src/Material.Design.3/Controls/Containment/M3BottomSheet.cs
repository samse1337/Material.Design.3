using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Bottom Sheet (Standard or Modal) with drag handle,
/// interactive vertical swipe-to-dismiss with spring snap-back, and scrim backdrop.
/// </summary>
public sealed class M3BottomSheet : ContentControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<M3BottomSheet, bool>(nameof(IsOpen), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsModalProperty =
        AvaloniaProperty.Register<M3BottomSheet, bool>(nameof(IsModal), true);

    public static readonly StyledProperty<bool> ShowDragHandleProperty =
        AvaloniaProperty.Register<M3BottomSheet, bool>(nameof(ShowDragHandle), true);

    public static readonly StyledProperty<string?> HeaderProperty =
        AvaloniaProperty.Register<M3BottomSheet, string?>(nameof(Header));

    public static readonly StyledProperty<double> MaxSheetHeightProperty =
        AvaloniaProperty.Register<M3BottomSheet, double>(nameof(MaxSheetHeight), 460.0);

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public bool IsModal
    {
        get => GetValue(IsModalProperty);
        set => SetValue(IsModalProperty, value);
    }

    public bool ShowDragHandle
    {
        get => GetValue(ShowDragHandleProperty);
        set => SetValue(ShowDragHandleProperty, value);
    }

    public string? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public double MaxSheetHeight
    {
        get => GetValue(MaxSheetHeightProperty);
        set => SetValue(MaxSheetHeightProperty, value);
    }

    private readonly Panel _rootPanel;
    private readonly Border _scrim;
    private readonly Border _sheet;
    private readonly Border _handlePill;
    private readonly TextBlock _headerBlock;
    private readonly M3IconButton _closeBtn;
    private readonly ContentControl _bodyHost;
    private readonly M3SpringSolver _openSolver = new(0, 0.76, 440);
    private readonly TranslateTransform _translate = new(0, 420);
    private readonly M3VsyncLoop _loop;
    private bool _dragging;
    private double _dragStartY;
    private double _dragOffset;

    public M3BottomSheet()
    {
        IsVisible = false;

        _scrim = new Border { Opacity = 0, IsHitTestVisible = true };
        _scrim.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Scrim"));
        _scrim.PointerPressed += (_, e) =>
        {
            if (IsModal && IsOpen)
            {
                IsOpen = false;
                e.Handled = true;
            }
        };

        _handlePill = new Border
        {
            Width = 36,
            Height = 4,
            CornerRadius = new CornerRadius(2),
            HorizontalAlignment = HorizontalAlignment.Center,
            Opacity = 0.48
        };
        _handlePill.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _headerBlock = new TextBlock
        {
            FontSize = 18,
            FontWeight = FontWeight.SemiBold,
            IsVisible = false
        };
        _headerBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _closeBtn = new M3IconButton { IconKind = M3IconKind.Close, ButtonSize = 32, IconSize = 18 };
        _closeBtn.Click += (_, _) => Close();

        var headerRow = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
            Children = { _headerBlock, _closeBtn }
        };
        Grid.SetColumn(_closeBtn, 1);

        var handleZone = new Border
        {
            Background = Brushes.Transparent,
            Padding = new Thickness(24, 12, 24, 8),
            Cursor = M3Cursors.SizeNorthSouth,
            Child = new StackPanel
            {
                Spacing = 12,
                Children = { _handlePill, headerRow }
            }
        };
        handleZone.PointerPressed += OnHandlePressed;
        handleZone.PointerMoved += OnHandleMoved;
        handleZone.PointerReleased += OnHandleReleased;
        handleZone.PointerCaptureLost += (_, _) => _dragging = false;

        _bodyHost = new ContentControl { Margin = new Thickness(24, 4, 24, 24) };

        var bodyScroll = new ScrollViewer { Content = _bodyHost, [Grid.RowProperty] = 1 };
        _sheet = new Border
        {
            CornerRadius = new CornerRadius(28, 28, 0, 0),
            MaxWidth = 640,
            MaxHeight = MaxSheetHeight,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            BorderThickness = new Thickness(1, 1, 1, 0),
            BoxShadow = BoxShadows.Parse("0 -6 28 0 #44000000"),
            RenderTransform = _translate,
            Child = new Grid
            {
                RowDefinitions = RowDefinitions.Parse("Auto,*"),
                Children =
                {
                    handleZone,
                    bodyScroll
                }
            }
        };
        _sheet.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));
        _sheet.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        _sheet.PointerPressed += (_, e) => e.Handled = true;
        M3ScrollGuard.IsolateWheel(bodyScroll, _sheet, alwaysContain: true);

        _rootPanel = new Panel { Children = { _scrim, _sheet } };
        M3ScrollGuard.BlockWheelPropagation(_rootPanel, () => IsModal && IsOpen);
        base.Content = _rootPanel;
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && !ReferenceEquals(change.NewValue, _rootPanel))
        {
            var userContent = change.NewValue;
            base.Content = _rootPanel;
            _bodyHost.Content = userContent;
        }
        else if (change.Property == HeaderProperty)
        {
            _headerBlock.Text = Header ?? string.Empty;
            _headerBlock.IsVisible = !string.IsNullOrWhiteSpace(Header);
        }
        else if (change.Property == ShowDragHandleProperty)
        {
            _handlePill.IsVisible = ShowDragHandle;
        }
        else if (change.Property == MaxSheetHeightProperty)
        {
            _sheet.MaxHeight = MaxSheetHeight;
        }
        else if (change.Property == IsModalProperty)
        {
            _scrim.IsVisible = IsModal;
        }
        else if (change.Property == IsOpenProperty)
        {
            SyncOpenState();
        }
    }

    private void SyncOpenState()
    {
        _dragOffset = 0;
        _scrim.IsVisible = IsModal;
        if (IsOpen)
        {
            IsVisible = true;
            _openSolver.ConfigureForCurrentScheme(0.76, 440, 0.92, 780);
            if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
            {
                _openSolver.Snap(0.0);
                _openSolver.SetTarget(1.0);
                _loop.Start();
            }
            else
            {
                _openSolver.Snap(1.0);
                ApplyAnim(1.0);
            }
        }
        else
        {
            if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
            {
                _openSolver.ConfigureForCurrentScheme(0.92, 820, 0.95, 1000);
                _openSolver.SetTarget(0.0);
                _loop.Start();
            }
            else
            {
                IsVisible = false;
            }
        }
    }

    public void Close() => IsOpen = false;

    private static bool IsSourceInside(object? source, Visual target)
    {
        for (var v = source as Visual; v is not null; v = v.GetVisualParent())
        {
            if (ReferenceEquals(v, target))
                return true;
        }
        return false;
    }

    private void OnHandlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled || IsSourceInside(e.Source, _closeBtn))
            return;
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _dragging = true;
        _dragStartY = e.GetPosition(this).Y;
        e.Pointer.Capture(sender as IInputElement);
    }

    private void OnHandleMoved(object? sender, PointerEventArgs e)
    {
        if (!_dragging) return;
        _dragOffset = Math.Max(0, e.GetPosition(this).Y - _dragStartY);
        double sheetH = Math.Max(180, _sheet.Bounds.Height);
        _translate.Y = _dragOffset;
        _scrim.Opacity = Math.Clamp(1.0 - _dragOffset / sheetH, 0, 1);
    }

    private void OnHandleReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_dragging) return;
        _dragging = false;
        e.Pointer.Capture(null);

        double sheetH = Math.Max(180, _sheet.Bounds.Height);
        if (_dragOffset > sheetH * 0.30 || _dragOffset > 96)
        {
            IsOpen = false;
        }
        else
        {
            _dragOffset = 0;
            _openSolver.Snap(Math.Clamp(1.0 - _translate.Y / sheetH, 0.0, 1.0));
            _openSolver.SetTarget(1.0);
            _loop.Start();
        }
    }

    private void ApplyAnim(double v)
    {
        double h = _sheet.Bounds.Height > 20 ? _sheet.Bounds.Height : MaxSheetHeight;
        _scrim.Opacity = Math.Clamp(v, 0, 1);
        _translate.Y = Math.Max(0, h * (1.0 - v));
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (_dragging) return false;
        bool moving = _openSolver.Step(dt);
        ApplyAnim(_openSolver.Value);
        if (!moving && !IsOpen)
            IsVisible = false;
        return moving;
    }
}
