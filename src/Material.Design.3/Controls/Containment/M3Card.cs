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
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3CardVariant
{
    Elevated,
    Filled,
    Outlined,
    Tonal,
    Hero
}

/// <summary>
/// Official Material Design 3 Card container supporting Elevated, Filled, Outlined, Tonal, and Hero variants,
/// optional clickability with 8%/12% state layer, radial ripple, and tonal surface lift on hover.
/// </summary>
public sealed class M3Card : ContentControl
{
    public static readonly StyledProperty<M3CardVariant> VariantProperty =
        AvaloniaProperty.Register<M3Card, M3CardVariant>(nameof(Variant), M3CardVariant.Filled);

    public static readonly StyledProperty<bool> IsClickableProperty =
        AvaloniaProperty.Register<M3Card, bool>(nameof(IsClickable), false);

    public static readonly StyledProperty<CornerRadius> CardCornerRadiusProperty =
        AvaloniaProperty.Register<M3Card, CornerRadius>(nameof(CardCornerRadius), new CornerRadius(12));

    public static readonly StyledProperty<Thickness> CardPaddingProperty =
        AvaloniaProperty.Register<M3Card, Thickness>(nameof(CardPadding), new Thickness(20));

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3Card, ICommand?>(nameof(Command));

    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<M3Card, object?>(nameof(CommandParameter));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3Card, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public M3CardVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public bool IsClickable
    {
        get => GetValue(IsClickableProperty);
        set => SetValue(IsClickableProperty, value);
    }

    public CornerRadius CardCornerRadius
    {
        get => GetValue(CardCornerRadiusProperty);
        set => SetValue(CardCornerRadiusProperty, value);
    }

    public Thickness CardPadding
    {
        get => GetValue(CardPaddingProperty);
        set => SetValue(CardPaddingProperty, value);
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
    private readonly Border _innerContent;
    private bool _isHovered;
    private bool _isPressed;

    public M3Card()
    {
        _stateLayer = M3StateLayerHelper.Create();
        _ripple = new M3RippleLayer { HostControl = this, IsVisible = false };
        _innerContent = new Border { Padding = CardPadding };

        _clipHost = new Border
        {
            CornerRadius = CardCornerRadius,
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, _innerContent } }
        };
        _root = new Border
        {
            CornerRadius = CardCornerRadius,
            ClipToBounds = false,
            Child = _clipHost
        };

        base.Content = _root;
        ApplyVariant();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && !ReferenceEquals(change.NewValue, _root))
        {
            var userContent = change.NewValue;
            base.Content = _root;
            _innerContent.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
        }
        else if (change.Property == VariantProperty)
        {
            ApplyVariant();
        }
        else if (change.Property == IsClickableProperty)
        {
            Cursor = IsClickable ? M3Cursors.Hand : M3Cursors.Default;
            _ripple.IsVisible = IsClickable;
            UpdateState();
        }
        else if (change.Property == CardCornerRadiusProperty)
        {
            _root.CornerRadius = CardCornerRadius;
            _clipHost.CornerRadius = CardCornerRadius;
            _stateLayer.CornerRadius = CardCornerRadius;
            _ripple.ClipCornerRadius = CardCornerRadius;
        }
        else if (change.Property == CardPaddingProperty)
        {
            _innerContent.Padding = CardPadding;
        }
    }

    private void ApplyVariant()
    {
        (string bgKey, string fgKey, string borderKey, Thickness borderThick, BoxShadows shadow) = Variant switch
        {
            M3CardVariant.Elevated => ("M3SurfaceContainerLow", "M3OnSurface", "", new Thickness(0), BoxShadows.Parse("0 2 10 0 #26000000")),
            M3CardVariant.Outlined => ("M3Surface", "M3OnSurface", "M3OutlineVariant", new Thickness(1), default),
            M3CardVariant.Tonal => ("M3SecondaryContainer", "M3OnSecondaryContainer", "", new Thickness(0), default),
            M3CardVariant.Hero => ("M3PrimaryContainer", "M3OnPrimaryContainer", "", new Thickness(0), BoxShadows.Parse("0 8 28 0 #22000000")),
            _ => ("M3SurfaceContainerHighest", "M3OnSurface", "", new Thickness(0), default)
        };

        M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, bgKey);
        M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, borderKey, Brushes.Transparent);

        _root.BorderThickness = borderThick;
        _root.BoxShadow = shadow;

        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, fgKey);
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);
        M3BrushBind.SetResource(_innerContent, TextElement.ForegroundProperty, this, fgKey);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (!IsClickable) return;
        _isHovered = true;
        UpdateState();
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (!IsClickable) return;
        _isHovered = false;
        _isPressed = false;
        UpdateState();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsClickable || !IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;
        _isPressed = true;
        UpdateState();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!IsClickable) return;
        bool wasPressed = _isPressed;
        _isPressed = false;
        UpdateState();

        if (wasPressed && IsEnabled && _isHovered)
        {
            RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            if (Command?.CanExecute(CommandParameter) == true)
                Command.Execute(CommandParameter);
        }
    }

    private void UpdateState()
    {
        _stateLayer.Opacity = !IsClickable ? 0.0 : _isPressed ? 0.12 : _isHovered ? 0.08 : 0.0;
    }
}
