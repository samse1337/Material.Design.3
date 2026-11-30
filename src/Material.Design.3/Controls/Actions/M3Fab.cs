using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3FabSize
{
    Small,
    Medium,
    Large
}

public enum M3FabColorRole
{
    Primary,
    Secondary,
    Tertiary,
    Surface
}

/// <summary>
/// Official Material Design 3 Floating Action Button (Small 40dp, Medium 56dp, Large 96dp)
/// and Extended FAB with smooth 120Hz spring expand/collapse morphing.
/// </summary>
public sealed class M3Fab : Control
{
    public static readonly StyledProperty<M3FabSize> FabSizeProperty =
        AvaloniaProperty.Register<M3Fab, M3FabSize>(nameof(FabSize), M3FabSize.Medium);

    public static readonly StyledProperty<M3FabColorRole> ColorRoleProperty =
        AvaloniaProperty.Register<M3Fab, M3FabColorRole>(nameof(ColorRole), M3FabColorRole.Primary);

    public static readonly StyledProperty<M3IconKind> IconKindProperty =
        AvaloniaProperty.Register<M3Fab, M3IconKind>(nameof(IconKind), M3IconKind.Add);

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<M3Fab, string?>(nameof(Text));

    public static readonly StyledProperty<bool> IsExtendedProperty =
        AvaloniaProperty.Register<M3Fab, bool>(nameof(IsExtended), false);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3Fab, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<M3Fab, object?>(nameof(CommandParameter));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3Fab, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public M3FabSize FabSize
    {
        get => GetValue(FabSizeProperty);
        set => SetValue(FabSizeProperty, value);
    }

    public M3FabColorRole ColorRole
    {
        get => GetValue(ColorRoleProperty);
        set => SetValue(ColorRoleProperty, value);
    }

    public M3IconKind IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsExtended
    {
        get => GetValue(IsExtendedProperty);
        set => SetValue(IsExtendedProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    private readonly Border _root;
    private readonly Border _clipHost;
    private readonly Border _stateLayer;
    private readonly M3RippleLayer _ripple;
    private readonly M3Icon _icon;
    private readonly TextBlock _label;
    private readonly StackPanel _row;
    private readonly M3SpringSolver _extendSolver = new(0, 0.76, 480);
    private readonly M3VsyncLoop _loop;
    private bool _isPointerOver;
    private bool _isPressed;

    public M3Fab()
    {
        Focusable = true;
        Cursor = M3Cursors.Hand;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _stateLayer = M3StateLayerHelper.Create();
        _ripple = new M3RippleLayer { HostControl = this };
        _icon = new M3Icon { Kind = IconKind, Size = 24, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        _label = new TextBlock
        {
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 4, 0),
            ClipToBounds = true
        };

        _row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _icon, _label }
        };

        _clipHost = new Border
        {
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, _row } }
        };

        _root = new Border
        {
            ClipToBounds = false,
            BoxShadow = BoxShadows.Parse("0 3 12 0 #24000000"),
            Child = _clipHost
        };

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
        _loop = new M3VsyncLoop(this, OnFrame);

        ApplyColors();
        ApplyGeometry(snap: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ColorRoleProperty)
            ApplyColors();
        else if (change.Property == IconKindProperty)
            _icon.Kind = IconKind;
        else if (change.Property == FabSizeProperty || change.Property == TextProperty)
        {
            ApplyGeometry(snap: true);
            InvalidateMeasure();
        }
        else if (change.Property == IsExtendedProperty)
        {
            ApplyGeometry(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
        }
        else if (change.Property == IsEnabledProperty)
        {
            _root.Opacity = IsEnabled ? 1.0 : 0.38;
        }
    }

    private void ApplyColors()
    {
        (string bg, string fg) = ColorRole switch
        {
            M3FabColorRole.Secondary => ("M3SecondaryContainer", "M3OnSecondaryContainer"),
            M3FabColorRole.Tertiary => ("M3TertiaryContainer", "M3OnTertiaryContainer"),
            M3FabColorRole.Surface => ("M3SurfaceContainerHigh", "M3Primary"),
            _ => ("M3PrimaryContainer", "M3OnPrimaryContainer")
        };

        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, bg);
        M3BrushBind.SetResource(_icon, M3Icon.ForegroundProperty, this, fg);
        M3BrushBind.SetResource(_label, TextBlock.ForegroundProperty, this, fg);
        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, fg);
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, fg);
    }

    private (double BoxSize, double Corner, double IconSize) GetDimensions() => FabSize switch
    {
        M3FabSize.Small => (40.0, 12.0, 20.0),
        M3FabSize.Large => (96.0, 28.0, 34.0),
        _ => (56.0, 16.0, 24.0)
    };

    private void ApplyGeometry(bool snap)
    {
        var (box, corner, iconSz) = GetDimensions();
        _icon.Size = iconSz;
        _label.Text = Text ?? string.Empty;

        bool wantExt = IsExtended && !string.IsNullOrEmpty(Text);
        double target = wantExt ? 1.0 : 0.0;
        _extendSolver.ConfigureForCurrentScheme(0.74, 480, 0.92, 820);
        _extendSolver.SetTarget(target);

        if (snap)
        {
            _extendSolver.Snap(target);
            ApplyExtendFactor(target, box, corner);
        }
        else
        {
            _loop.Start();
        }
    }

    private void ApplyExtendFactor(double t, double box, double corner)
    {
        double clamped = Math.Clamp(t, 0.0, 1.0);
        double r = corner + (box * 0.5 - corner) * clamped * 0.4;
        var cr = new CornerRadius(r);
        _root.CornerRadius = cr;
        _clipHost.CornerRadius = cr;
        _stateLayer.CornerRadius = cr;
        _ripple.ClipCornerRadius = cr;

        _root.Height = box;
        _root.MinWidth = box;
        _row.Margin = new Thickness(16 * clamped, 0);
        _label.IsVisible = clamped > 0.02;
        _label.Opacity = clamped;
        _label.MaxWidth = clamped > 0.01 ? 360 * clamped : 0;
        InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _root.Measure(availableSize);
        var (box, _, _) = GetDimensions();
        return new Size(Math.Max(box, _root.DesiredSize.Width), box);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _root.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateStateLayer();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        _isPressed = false;
        UpdateStateLayer();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _isPressed = true;
        UpdateStateLayer();
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateStateLayer();

        if (wasPressed)
        {
            e.Handled = true;
            if (IsEnabled && _isPointerOver)
            {
                RaiseEvent(new RoutedEventArgs(ClickEvent, this));
                if (Command?.CanExecute(CommandParameter) == true)
                    Command.Execute(CommandParameter);
            }
        }
    }

    private void UpdateStateLayer()
    {
        _stateLayer.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isPointerOver ? 0.08 : 0.0;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _extendSolver.Step(dt);
        var (box, corner, _) = GetDimensions();
        ApplyExtendFactor(_extendSolver.Value, box, corner);
        return moving;
    }
}
