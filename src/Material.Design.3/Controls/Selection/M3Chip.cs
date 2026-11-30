using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3ChipVariant
{
    Assist,
    Filter,
    Input,
    Suggestion
}

/// <summary>
/// Official Material Design 3 Chip supporting Assist, Filter, Input, and Suggestion variants,
/// Flat vs Elevated, Leading Icon/Avatar, animated Filter checkmark, Input close button, and ripple.
/// </summary>
public sealed class M3Chip : Control
{
    public static readonly StyledProperty<M3ChipVariant> VariantProperty =
        AvaloniaProperty.Register<M3Chip, M3ChipVariant>(nameof(Variant), M3ChipVariant.Filter);

    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<M3Chip, string>(nameof(Text), string.Empty);

    public static readonly StyledProperty<bool> IsSelectedProperty =
        AvaloniaProperty.Register<M3Chip, bool>(nameof(IsSelected), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsElevatedProperty =
        AvaloniaProperty.Register<M3Chip, bool>(nameof(IsElevated), false);

    public static readonly StyledProperty<M3IconKind?> LeadingIconProperty =
        AvaloniaProperty.Register<M3Chip, M3IconKind?>(nameof(LeadingIcon));

    public static readonly StyledProperty<string?> AvatarTextProperty =
        AvaloniaProperty.Register<M3Chip, string?>(nameof(AvatarText));

    public static readonly StyledProperty<bool> ShowCloseButtonProperty =
        AvaloniaProperty.Register<M3Chip, bool>(nameof(ShowCloseButton), false);

    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<M3Chip, ICommand?>(nameof(Command));

    public static readonly RoutedEvent<RoutedEventArgs> ClickEvent =
        RoutedEvent.Register<M3Chip, RoutedEventArgs>(nameof(Click), RoutingStrategies.Bubble);

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public M3ChipVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public bool IsSelected
    {
        get => GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public bool IsElevated
    {
        get => GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    public M3IconKind? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    public string? AvatarText
    {
        get => GetValue(AvatarTextProperty);
        set => SetValue(AvatarTextProperty, value);
    }

    public bool ShowCloseButton
    {
        get => GetValue(ShowCloseButtonProperty);
        set => SetValue(ShowCloseButtonProperty, value);
    }

    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? Click
    {
        add => AddHandler(ClickEvent, value);
        remove => RemoveHandler(ClickEvent, value);
    }

    public event EventHandler? CloseClicked;

    private readonly Border _root;
    private readonly Border _stateLayer;
    private readonly M3RippleLayer _ripple;
    private readonly Border _avatarCircle;
    private readonly TextBlock _avatarLabel;
    private readonly M3Icon _leadingIcon;
    private readonly TextBlock _label;
    private readonly Border _closeBtn;
    private bool _isHovered;
    private bool _isPressed;

    public M3Chip()
    {
        Cursor = M3Cursors.Hand;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _stateLayer = M3StateLayerHelper.Create(new CornerRadius(8));
        _ripple = new M3RippleLayer { ClipCornerRadius = new CornerRadius(8), HostControl = this };

        _avatarLabel = new TextBlock { FontSize = 11, FontWeight = FontWeight.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        _avatarLabel.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnPrimaryContainer"));
        _avatarCircle = new Border
        {
            Width = 22,
            Height = 22,
            CornerRadius = new CornerRadius(11),
            IsVisible = false,
            Margin = new Thickness(-4, 0, 0, 0),
            Child = _avatarLabel
        };
        _avatarCircle.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3PrimaryContainer"));

        _leadingIcon = new M3Icon { Size = 16, VerticalAlignment = VerticalAlignment.Center, IsVisible = false };
        _label = new TextBlock { FontSize = 13, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center };

        var closeIcon = new M3Icon { Kind = M3IconKind.Close, Size = 14, VerticalAlignment = VerticalAlignment.Center };
        _closeBtn = new Border
        {
            Width = 20,
            Height = 20,
            CornerRadius = new CornerRadius(10),
            Background = Brushes.Transparent,
            Margin = new Thickness(0, 0, -4, 0),
            IsVisible = false,
            Child = closeIcon
        };
        closeIcon.Bind(M3Icon.ForegroundProperty, _label.GetObservable(TextBlock.ForegroundProperty));
        _closeBtn.PointerPressed += (_, e) =>
        {
            e.Handled = true;
            CloseClicked?.Invoke(this, EventArgs.Empty);
        };

        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            Margin = new Thickness(12, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _avatarCircle, _leadingIcon, _label, _closeBtn }
        };

        var clipHost = new Border
        {
            CornerRadius = new CornerRadius(8),
            ClipToBounds = true,
            Child = new Panel { Children = { _stateLayer, _ripple, row } }
        };

        _root = new Border
        {
            Height = 32,
            CornerRadius = new CornerRadius(8),
            ClipToBounds = false,
            Child = clipHost
        };

        VisualChildren.Add(_root);
        LogicalChildren.Add(_root);
        ApplyState();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _root.Measure(availableSize);
        return _root.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _root.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty
            || change.Property == TextProperty
            || change.Property == IsSelectedProperty
            || change.Property == IsElevatedProperty
            || change.Property == LeadingIconProperty
            || change.Property == AvatarTextProperty
            || change.Property == ShowCloseButtonProperty
            || change.Property == IsEnabledProperty)
        {
            ApplyState();
            InvalidateMeasure();
        }
    }

    private void ApplyState()
    {
        _root.Opacity = IsEnabled ? 1.0 : 0.38;
        _label.Text = Text ?? string.Empty;

        bool selected = IsSelected && Variant is M3ChipVariant.Filter or M3ChipVariant.Input or M3ChipVariant.Suggestion;
        if (selected)
        {
            M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, "M3SecondaryContainer");
            M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, null, Brushes.Transparent);
            _root.BorderThickness = new Thickness(0);
            _root.BoxShadow = IsElevated ? BoxShadows.Parse("0 2 8 0 #26000000") : default;
        }
        else if (IsElevated)
        {
            M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, "M3SurfaceContainerLow");
            M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, null, Brushes.Transparent);
            _root.BorderThickness = new Thickness(0);
            _root.BoxShadow = BoxShadows.Parse("0 2 8 0 #26000000");
        }
        else
        {
            M3BrushBind.SetResource(_root, Border.BackgroundProperty, this, null, Brushes.Transparent);
            M3BrushBind.SetResource(_root, Border.BorderBrushProperty, this, "M3Outline");
            _root.BorderThickness = new Thickness(1);
            _root.BoxShadow = default;
        }

        string fgKey = selected ? "M3OnSecondaryContainer" : (Variant == M3ChipVariant.Assist ? "M3OnSurface" : "M3OnSurfaceVariant");
        M3BrushBind.SetResource(_label, TextBlock.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(_stateLayer, Border.BackgroundProperty, this, fgKey);
        M3BrushBind.SetResource(_ripple, M3RippleLayer.RippleBrushProperty, this, fgKey);

        bool hasAvatar = !string.IsNullOrWhiteSpace(AvatarText);
        _avatarCircle.IsVisible = hasAvatar;
        _avatarLabel.Text = AvatarText ?? string.Empty;

        if (selected && Variant == M3ChipVariant.Filter)
        {
            _leadingIcon.IsVisible = true;
            _leadingIcon.Kind = M3IconKind.Check;
            M3BrushBind.SetResource(_leadingIcon, M3Icon.ForegroundProperty, this, fgKey);
        }
        else if (!hasAvatar && LeadingIcon.HasValue)
        {
            _leadingIcon.IsVisible = true;
            _leadingIcon.Kind = LeadingIcon.Value;
            M3BrushBind.SetResource(_leadingIcon, M3Icon.ForegroundProperty, this, selected ? "M3OnSecondaryContainer" : "M3Primary");
        }
        else
        {
            _leadingIcon.IsVisible = false;
        }

        _closeBtn.IsVisible = ShowCloseButton || Variant == M3ChipVariant.Input;
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isHovered = true;
        _stateLayer.Opacity = 0.08;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isHovered = false;
        _isPressed = false;
        _stateLayer.Opacity = 0.0;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!IsEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _isPressed = true;
        _stateLayer.Opacity = 0.12;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        bool wasPressed = _isPressed;
        _isPressed = false;
        _stateLayer.Opacity = _isHovered ? 0.08 : 0.0;

        if (wasPressed && IsEnabled && _isHovered)
        {
            if (Variant == M3ChipVariant.Filter)
                IsSelected = !IsSelected;
            RaiseEvent(new RoutedEventArgs(ClickEvent, this));
            if (Command?.CanExecute(null) == true)
                Command.Execute(null);
        }
    }
}
