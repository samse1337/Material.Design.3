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

public enum M3IconButtonVariant
{
    Standard,
    Filled,
    Tonal,
    Outlined
}

/// <summary>
/// Official Material Design 3 &amp; Expressive Icon Button (Standard, Filled, Tonal, Outlined).
/// Supports toggle selection with Outlined→Filled icon state swap and spring corner-radius morphing.
/// </summary>
public sealed class M3IconButton : Control
{
    public static readonly StyledProperty<M3IconButtonVariant> VariantProperty =
        AvaloniaProperty.Register<M3IconButton, M3IconButtonVariant>(nameof(Variant), M3IconButtonVariant.Standard);

    public static readonly StyledProperty<M3IconKind> IconKindProperty =
        AvaloniaProperty.Register<M3IconButton, M3IconKind>(nameof(IconKind), M3IconKind.Favorite);

    public static readonly StyledProperty<bool> IsToggleableProperty =
        AvaloniaProperty.Register<M3IconButton, bool>(nameof(IsToggleable), false);

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<M3IconButton, bool>(nameof(IsSelected), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<double> ButtonSizeProperty =
        AvaloniaProperty.Register<M3IconButton, double>(nameof(ButtonSize), 40.0);

    public static readonly StyledProperty<double> IconSizeProperty =
        AvaloniaProperty.Register<M3IconButton, double>(nameof(IconSize), 20.0);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3IconButton, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<M3IconButton, object?>(nameof(CommandParameter));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3IconButton, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public M3IconButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public M3IconKind IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public bool IsToggleable
    {
        get => GetValue(IsToggleableProperty);
        set => SetValue(IsToggleableProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public double ButtonSize
    {
        get => GetValue(ButtonSizeProperty);
        set => SetValue(ButtonSizeProperty, value);
    }

    public double IconSize
    {
        get => GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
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
    private readonly Border _stateLayer;
    private readonly M3RippleLayer _ripple;
    private readonly M3Icon _icon;
    private readonly M3SpringSolver _radiusSolver = new(20, 0.64, 620);
    private readonly M3VsyncLoop _loop;
    private bool _isPointerOver;
    private bool _isPressed;

    public M3IconButton()
    {
        Focusable = true;
        Cursor = M3Cursors.Hand;
        Width = 40;
        Height = 40;

        _stateLayer = M3StateLayerHelper.Create();
        _ripple = new M3RippleLayer { HostControl = this };
        _icon = new M3Icon { Kind = IconKind, Size = IconSize, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

        _root = new Border
        {
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, _icon } }
        };

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
        _loop = new M3VsyncLoop(this, OnFrame);
        ApplyStyle(snap: true);
    }

    protected override Size MeasureOverride(Size availableSize) => new(ButtonSize, ButtonSize);

    protected override Size ArrangeOverride(Size finalSize)
    {
        _root.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty || change.Property == IsSelectedProperty || change.Property == IsToggleableProperty)
        {
            ApplyStyle(snap: TopLevel.GetTopLevel(this) is null);
        }
        else if (change.Property == IconKindProperty)
        {
            _icon.Kind = IconKind;
        }
        else if (change.Property == ButtonSizeProperty)
        {
            Width = ButtonSize;
            Height = ButtonSize;
            InvalidateMeasure();
            ApplyStyle(snap: true);
        }
        else if (change.Property == IconSizeProperty)
        {
            _icon.Size = IconSize;
        }
        else if (change.Property == IsEnabledProperty)
        {
            _root.Opacity = IsEnabled ? 1.0 : 0.38;
        }
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateInteraction();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        _isPressed = false;
        UpdateInteraction();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _isPressed = true;
        UpdateInteraction();
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateInteraction();

        if (wasPressed)
        {
            e.Handled = true;
            if (IsEnabled && _isPointerOver)
                InvokeClick();
        }
    }

    public void InvokeClick()
    {
        if (IsToggleable)
            IsSelected = !IsSelected;
        RaiseEvent(new RoutedEventArgs(ClickEvent, this));
        if (Command?.CanExecute(CommandParameter) == true)
            Command.Execute(CommandParameter);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsEnabled && e.Key is Key.Enter or Key.Space)
        {
            if (IsToggleable) IsSelected = !IsSelected;
            RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            if (Command?.CanExecute(CommandParameter) == true)
                Command.Execute(CommandParameter);
            e.Handled = true;
        }
    }

    private void ApplyStyle(bool snap)
    {
        string bgKey = "";
        string fgKey = "M3OnSurfaceVariant";
        string borderKey = "";
        Thickness borderThick = new(0);

        switch (Variant)
        {
            case M3IconButtonVariant.Filled:
                bgKey = (!IsToggleable || IsSelected) ? "M3Primary" : "M3SurfaceContainerHighest";
                fgKey = (!IsToggleable || IsSelected) ? "M3OnPrimary" : "M3Primary";
                break;
            case M3IconButtonVariant.Tonal:
                bgKey = (!IsToggleable || IsSelected) ? "M3SecondaryContainer" : "M3SurfaceContainerHighest";
                fgKey = (!IsToggleable || IsSelected) ? "M3OnSecondaryContainer" : "M3OnSurfaceVariant";
                break;
            case M3IconButtonVariant.Outlined:
                bgKey = (IsToggleable && IsSelected) ? "M3InverseSurface" : "";
                fgKey = (IsToggleable && IsSelected) ? "M3InverseOnSurface" : "M3OnSurfaceVariant";
                borderKey = (IsToggleable && IsSelected) ? "" : "M3OutlineVariant";
                borderThick = (IsToggleable && IsSelected) ? new Thickness(0) : new Thickness(1);
                break;
            default: // Standard
                fgKey = (IsToggleable && IsSelected) ? "M3Primary" : "M3OnSurfaceVariant";
                break;
        }

        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, bgKey, Brushes.Transparent);
        M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, borderKey, Brushes.Transparent);

        _root.BorderThickness = borderThick;
        M3BrushBind.SetResource(_icon, M3Icon.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, fgKey);
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);
        _icon.IsFilled = IsToggleable && IsSelected;

        UpdateInteraction(snap);
    }

    private void UpdateInteraction(bool snap = false)
    {
        _stateLayer.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isPointerOver ? 0.08 : 0.0;
        double half = ButtonSize * 0.5;
        double targetRadius = _isPressed ? half * 0.45 : (IsToggleable && IsSelected ? half * 0.58 : half);

        _radiusSolver.ConfigureForCurrentScheme(0.62, 620, 0.92, 1000);
        _radiusSolver.SetTarget(targetRadius);
        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _radiusSolver.Snap(targetRadius);
            ApplyRadius(targetRadius);
        }
        else
        {
            _loop.Start();
        }
    }

    private void ApplyRadius(double r)
    {
        var cr = new CornerRadius(Math.Max(4, r));
        _root.CornerRadius = cr;
        _stateLayer.CornerRadius = cr;
        _ripple.ClipCornerRadius = cr;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _radiusSolver.Step(dt);
        ApplyRadius(_radiusSolver.Value);
        return moving;
    }
}
