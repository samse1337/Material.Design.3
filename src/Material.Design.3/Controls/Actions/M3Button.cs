using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3ButtonVariant
{
    Filled,
    Tonal,
    Elevated,
    Outlined,
    Text,
    Danger
}

public enum M3ButtonSize
{
    ExtraSmall,
    Small,
    Medium,
    Large,
    ExtraLarge
}

/// <summary>
/// Official Material Design 3 &amp; Expressive Common Button supporting 6 variants,
/// 5 Expressive size tokens (XS–XL), leading/trailing icons, radial ripple, state layer,
/// and 120Hz spring corner-radius morphing on press.
/// </summary>
public class M3Button : ContentControl
{
    public static readonly StyledProperty<M3ButtonVariant> VariantProperty =
        AvaloniaProperty.Register<M3Button, M3ButtonVariant>(nameof(Variant), M3ButtonVariant.Filled);

    public static readonly StyledProperty<M3ButtonSize> SizeProperty =
        AvaloniaProperty.Register<M3Button, M3ButtonSize>(nameof(Size), M3ButtonSize.Small);

    public static readonly StyledProperty<M3IconKind?> IconKindProperty =
        AvaloniaProperty.Register<M3Button, M3IconKind?>(nameof(IconKind));

    public static readonly StyledProperty<M3IconKind?> TrailingIconKindProperty =
        AvaloniaProperty.Register<M3Button, M3IconKind?>(nameof(TrailingIconKind));

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<M3Button, string?>(nameof(Text));

    public static readonly StyledProperty<bool> ExpressiveShapeMorphProperty =
        AvaloniaProperty.Register<M3Button, bool>(nameof(ExpressiveShapeMorph), true);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3Button, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<M3Button, object?>(nameof(CommandParameter));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3Button, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public M3ButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public M3ButtonSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public M3IconKind? IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public M3IconKind? TrailingIconKind
    {
        get => GetValue(TrailingIconKindProperty);
        set => SetValue(TrailingIconKindProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool ExpressiveShapeMorph
    {
        get => GetValue(ExpressiveShapeMorphProperty);
        set => SetValue(ExpressiveShapeMorphProperty, value);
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
    private readonly StackPanel _contentRow;
    private readonly M3Icon _leadingIcon;
    private readonly TextBlock _label;
    private readonly Border _customContentHost;
    private readonly M3Icon _trailingIcon;

    private readonly M3SpringSolver _radiusSolver = new(20, 0.72, 680);
    private readonly M3VsyncLoop _loop;
    private double _restingRadius = 20;
    private double _pressedRadius = 8;
    private bool _isPressed;
    private bool _isPointerOver;

    public M3Button()
    {
        Focusable = true;
        Cursor = M3Cursors.Hand;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _stateLayer = M3StateLayerHelper.Create();
        _ripple = new M3RippleLayer { HostControl = this };

        _leadingIcon = new M3Icon { Size = 18, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _label = new TextBlock { FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _customContentHost = new Border { VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _trailingIcon = new M3Icon { Size = 18, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };

        _contentRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _leadingIcon, _label, _customContentHost, _trailingIcon }
        };

        var panel = new Panel { Children = { _stateLayer, _ripple, _contentRow } };
        _clipHost = new Border { ClipToBounds = true, Child = panel };
        _root = new Border { ClipToBounds = false, Child = _clipHost };
        base.Content = _root;

        _loop = new M3VsyncLoop(this, OnFrame);
        ApplyVariant();
        ApplySize(snap: true);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty)
            ApplyVariant();
        else if (change.Property == SizeProperty)
            ApplySize(snap: true);
        else if (change.Property == IconKindProperty || change.Property == TrailingIconKindProperty || change.Property == TextProperty)
            SyncContentSlots();
        else if (change.Property == ContentProperty && !ReferenceEquals(change.NewValue, _root))
        {
            var userContent = change.NewValue;
            base.Content = _root;
            _customContentHost.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
            SyncContentSlots();
        }
        else if (change.Property == IsEnabledProperty)
            UpdateVisualState();
    }

    private void SyncContentSlots()
    {
        _leadingIcon.IsVisible = IconKind.HasValue;
        if (IconKind.HasValue) _leadingIcon.Kind = IconKind.Value;

        _trailingIcon.IsVisible = TrailingIconKind.HasValue;
        if (TrailingIconKind.HasValue) _trailingIcon.Kind = TrailingIconKind.Value;

        bool hasCustom = _customContentHost.Child is not null;
        _customContentHost.IsVisible = hasCustom;
        _label.Text = Text ?? string.Empty;
        _label.IsVisible = !hasCustom && !string.IsNullOrEmpty(Text);
    }

    private void ApplyVariant()
    {
        string bgKey, fgKey, borderKey;
        Thickness borderThick = new(0);
        BoxShadows shadow = default;

        switch (Variant)
        {
            case M3ButtonVariant.Filled:
                bgKey = "M3Primary";
                fgKey = "M3OnPrimary";
                borderKey = "M3Primary";
                break;
            case M3ButtonVariant.Tonal:
                bgKey = "M3SecondaryContainer";
                fgKey = "M3OnSecondaryContainer";
                borderKey = "M3SecondaryContainer";
                break;
            case M3ButtonVariant.Elevated:
                bgKey = "M3SurfaceContainerLow";
                fgKey = "M3Primary";
                borderKey = "M3SurfaceContainerLow";
                shadow = BoxShadows.Parse("0 2 8 0 #2A000000");
                break;
            case M3ButtonVariant.Outlined:
                bgKey = "";
                fgKey = "M3Primary";
                borderKey = "M3OutlineVariant";
                borderThick = new Thickness(1);
                break;
            case M3ButtonVariant.Danger:
                bgKey = "M3ErrorContainer";
                fgKey = "M3OnErrorContainer";
                borderKey = "M3ErrorContainer";
                break;
            default: // Text
                bgKey = "";
                fgKey = "M3Primary";
                borderKey = "";
                break;
        }

        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, bgKey, Brushes.Transparent);
        M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, borderKey, Brushes.Transparent);

        _root.BorderThickness = borderThick;
        _root.BoxShadow = shadow;

        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, fgKey);
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);
        M3BrushBind.SetResource(_leadingIcon, M3Icon.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(_trailingIcon, M3Icon.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(_label, TextBlock.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(_root, TextElement.ForegroundProperty, this, fgKey);
        UpdateVisualState();
    }

    private void ApplySize(bool snap)
    {
        (double h, Thickness pad, double font, double icon, double restR, double pressR) = Size switch
        {
            M3ButtonSize.ExtraSmall => (32.0, new Thickness(12, 0), 12.0, 16.0, 16.0, 8.0),
            M3ButtonSize.Small => (40.0, new Thickness(20, 0), 14.0, 18.0, 20.0, 10.0),
            M3ButtonSize.Medium => (48.0, new Thickness(24, 0), 15.0, 20.0, 24.0, 12.0),
            M3ButtonSize.Large => (56.0, new Thickness(28, 0), 16.0, 22.0, 28.0, 14.0),
            M3ButtonSize.ExtraLarge => (68.0, new Thickness(34, 0), 18.0, 24.0, 34.0, 16.0),
            _ => (40.0, new Thickness(20, 0), 14.0, 18.0, 20.0, 10.0)
        };

        _root.MinHeight = h;
        _contentRow.Margin = pad;
        _label.FontSize = font;
        _leadingIcon.Size = icon;
        _trailingIcon.Size = icon;
        _restingRadius = restR;
        _pressedRadius = pressR;

        if (snap)
        {
            _radiusSolver.Snap(_restingRadius);
            ApplyRadius(_restingRadius);
        }
        SyncContentSlots();
    }

    private void ApplyRadius(double r)
    {
        double clamped = Math.Max(2.0, r);
        var cr = new CornerRadius(clamped);
        _root.CornerRadius = cr;
        _clipHost.CornerRadius = cr;
        _stateLayer.CornerRadius = cr;
        _ripple.ClipCornerRadius = cr;
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isPointerOver = true;
        UpdateVisualState();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isPointerOver = false;
        _isPressed = false;
        UpdateVisualState();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _isPressed = true;
        UpdateVisualState();
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateVisualState();

        if (wasPressed)
        {
            e.Handled = true;
            if (IsEnabled && _isPointerOver)
                InvokeClick();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (IsEnabled && e.Key is Key.Enter or Key.Space)
        {
            InvokeClick();
            e.Handled = true;
        }
    }

    public void InvokeClick()
    {
        RaiseEvent(new RoutedEventArgs(ClickEvent, this));
        if (Command?.CanExecute(CommandParameter) == true)
            Command.Execute(CommandParameter);
    }

    private void UpdateVisualState()
    {
        _root.Opacity = IsEnabled ? 1.0 : 0.38;
        _stateLayer.Opacity = !IsEnabled ? 0.0 : _isPressed ? 0.12 : _isPointerOver ? 0.08 : 0.0;

        double targetR = (_isPressed && ExpressiveShapeMorph) ? _pressedRadius : _restingRadius;
        _radiusSolver.ConfigureForCurrentScheme(0.62, 680, 0.92, 1100);
        _radiusSolver.SetTarget(targetR);

        if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
            _loop.Start();
        else
        {
            _radiusSolver.Snap(targetR);
            ApplyRadius(targetR);
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _radiusSolver.Step(dt);
        ApplyRadius(_radiusSolver.Value);
        return moving;
    }
}
