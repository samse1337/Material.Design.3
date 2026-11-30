using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public enum M3SideSheetPlacement
{
    Right,
    Left
}

/// <summary>
/// Official Material Design 3 Side Sheet (Standard or Modal, Left or Right anchored)
/// with scrim fade and 120Hz spring horizontal slide reveal.
/// </summary>
public sealed class M3SideSheet : ContentControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<M3SideSheet, bool>(nameof(IsOpen), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsModalProperty =
        AvaloniaProperty.Register<M3SideSheet, bool>(nameof(IsModal), true);

    public static readonly StyledProperty<M3SideSheetPlacement> PlacementProperty =
        AvaloniaProperty.Register<M3SideSheet, M3SideSheetPlacement>(nameof(Placement), M3SideSheetPlacement.Right);

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<M3SideSheet, string?>(nameof(Title));

    public static readonly StyledProperty<double> SheetWidthProperty =
        AvaloniaProperty.Register<M3SideSheet, double>(nameof(SheetWidth), 340.0);

    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<M3SideSheet, object?>(nameof(Footer));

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

    public M3SideSheetPlacement Placement
    {
        get => GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public double SheetWidth
    {
        get => GetValue(SheetWidthProperty);
        set => SetValue(SheetWidthProperty, value);
    }

    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    private readonly Panel _rootPanel;
    private readonly Border _scrim;
    private readonly Border _sheet;
    private readonly TextBlock _titleBlock;
    private readonly ContentControl _bodyHost;
    private readonly ContentControl _footerHost;
    private readonly M3SpringSolver _openSolver = new(0, 0.78, 460);
    private readonly TranslateTransform _translate = new(340, 0);
    private readonly M3VsyncLoop _loop;

    public M3SideSheet()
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

        _titleBlock = new TextBlock { FontSize = 20, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        _titleBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        var closeBtn = new M3IconButton { IconKind = M3IconKind.Close, ButtonSize = 36, IconSize = 20 };
        closeBtn.Click += (_, _) => IsOpen = false;

        var header = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
            Margin = new Thickness(24, 20, 16, 12),
            Children = { _titleBlock, closeBtn }
        };
        Grid.SetColumn(closeBtn, 1);

        _bodyHost = new ContentControl { Margin = new Thickness(24, 8) };
        _footerHost = new ContentControl { Margin = new Thickness(24, 12, 24, 20), IsVisible = false };

        var bodyScroll = new ScrollViewer { Content = _bodyHost, [Grid.RowProperty] = 2 };
        var grid = new Grid
        {
            RowDefinitions = RowDefinitions.Parse("Auto,Auto,*,Auto"),
            Children =
            {
                header,
                new M3Divider { [Grid.RowProperty] = 1 },
                bodyScroll,
                _footerHost
            }
        };
        Grid.SetRow(_footerHost, 3);

        _sheet = new Border
        {
            Width = SheetWidth,
            VerticalAlignment = VerticalAlignment.Stretch,
            BoxShadow = BoxShadows.Parse("-6 0 28 0 #3C000000"),
            RenderTransform = _translate,
            Child = grid
        };
        _sheet.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));
        _sheet.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        _sheet.PointerPressed += (_, e) => e.Handled = true;
        M3ScrollGuard.IsolateWheel(bodyScroll, _sheet, alwaysContain: true);

        _rootPanel = new Panel { Children = { _scrim, _sheet } };
        M3ScrollGuard.BlockWheelPropagation(_rootPanel, () => IsModal && IsOpen);
        base.Content = _rootPanel;
        _loop = new M3VsyncLoop(this, OnFrame);
        ApplyPlacement();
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
        else if (change.Property == TitleProperty)
        {
            _titleBlock.Text = Title ?? string.Empty;
        }
        else if (change.Property == FooterProperty)
        {
            _footerHost.Content = Footer;
            _footerHost.IsVisible = Footer is not null;
        }
        else if (change.Property == SheetWidthProperty)
        {
            _sheet.Width = SheetWidth;
        }
        else if (change.Property == PlacementProperty)
        {
            ApplyPlacement();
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

    private void ApplyPlacement()
    {
        bool right = Placement == M3SideSheetPlacement.Right;
        _sheet.HorizontalAlignment = right ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        _sheet.CornerRadius = right ? new CornerRadius(16, 0, 0, 16) : new CornerRadius(0, 16, 16, 0);
        _sheet.BorderThickness = right ? new Thickness(1, 0, 0, 0) : new Thickness(0, 0, 1, 0);
        ApplyAnim(_openSolver.Value);
    }

    private void SyncOpenState()
    {
        _scrim.IsVisible = IsModal;
        if (IsOpen)
        {
            IsVisible = true;
            _openSolver.ConfigureForCurrentScheme(0.76, 460, 0.92, 820);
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
                _openSolver.ConfigureForCurrentScheme(0.92, 860, 0.95, 1050);
                _openSolver.SetTarget(0.0);
                _loop.Start();
            }
            else
            {
                IsVisible = false;
            }
        }
    }

    private void ApplyAnim(double v)
    {
        double dir = Placement == M3SideSheetPlacement.Right ? 1.0 : -1.0;
        _scrim.Opacity = Math.Clamp(v, 0, 1);
        _translate.X = dir * SheetWidth * (1.0 - v);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _openSolver.Step(dt);
        ApplyAnim(_openSolver.Value);
        if (!moving && !IsOpen)
            IsVisible = false;
        return moving;
    }
}
