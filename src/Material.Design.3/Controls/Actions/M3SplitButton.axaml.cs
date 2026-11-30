using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3SplitButtonVariant
{
    Filled,
    Tonal,
    Elevated,
    Outlined
}

/// <summary>
/// Official Material Design 3 Expressive Split Button combining a primary action trigger
/// with a trailing dropdown trigger whose chevron rotates via 120Hz spring physics.
/// </summary>
public partial class M3SplitButton : UserControl
{
    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<M3SplitButton, string>(nameof(Text), "Action");

    public static readonly StyledProperty<M3IconKind> IconKindProperty =
        AvaloniaProperty.Register<M3SplitButton, M3IconKind>(nameof(IconKind), M3IconKind.Play);

    public static readonly StyledProperty<M3SplitButtonVariant> VariantProperty =
        AvaloniaProperty.Register<M3SplitButton, M3SplitButtonVariant>(nameof(Variant), M3SplitButtonVariant.Filled);

    public static readonly StyledProperty<M3ButtonSize> SizeProperty =
        AvaloniaProperty.Register<M3SplitButton, M3ButtonSize>(nameof(Size), M3ButtonSize.Small);

    public static readonly StyledProperty<ICommand?> PrimaryCommandProperty =
        AvaloniaProperty.Register<M3SplitButton, ICommand?>(nameof(PrimaryCommand));

    public static readonly StyledProperty<object?> PrimaryCommandParameterProperty =
        AvaloniaProperty.Register<M3SplitButton, object?>(nameof(PrimaryCommandParameter));

    public static readonly StyledProperty<FlyoutBase?> SecondaryFlyoutProperty =
        AvaloniaProperty.Register<M3SplitButton, FlyoutBase?>(nameof(SecondaryFlyout));

    private readonly M3SpringSolver _chevronSolver = new(0, 0.72, 560);
    private readonly RotateTransform _chevronRotate = new(0);
    private readonly M3VsyncLoop _chevronLoop;

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public M3IconKind IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public M3SplitButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public M3ButtonSize Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public ICommand? PrimaryCommand
    {
        get => GetValue(PrimaryCommandProperty);
        set => SetValue(PrimaryCommandProperty, value);
    }

    public object? PrimaryCommandParameter
    {
        get => GetValue(PrimaryCommandParameterProperty);
        set => SetValue(PrimaryCommandParameterProperty, value);
    }

    public FlyoutBase? SecondaryFlyout
    {
        get => GetValue(SecondaryFlyoutProperty);
        set => SetValue(SecondaryFlyoutProperty, value);
    }

    public event EventHandler<RoutedEventArgs>? PrimaryClick;

    public M3SplitButton()
    {
        InitializeComponent();
        PART_Chevron.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        PART_Chevron.RenderTransform = _chevronRotate;
        _chevronLoop = new M3VsyncLoop(this, OnChevronFrame, () =>
        {
            _chevronSolver.Snap(_chevronSolver.Target);
            _chevronRotate.Angle = _chevronSolver.Value;
        });
        UpdateVisualParts();
        ApplyVariant();
        ApplySize();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _chevronLoop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TextProperty || change.Property == IconKindProperty)
            UpdateVisualParts();
        else if (change.Property == VariantProperty)
            ApplyVariant();
        else if (change.Property == SizeProperty)
            ApplySize();
    }

    private void UpdateVisualParts()
    {
        if (PART_Label is not null)
            PART_Label.Text = Text;

        if (PART_LeadingIcon is not null)
            PART_LeadingIcon.Kind = IconKind;
    }

    private void ApplyVariant()
    {
        if (PART_Container is null) return;

        (string bgKey, string fgKey, string borderKey, Thickness borderThick, BoxShadows shadow) = Variant switch
        {
            M3SplitButtonVariant.Tonal => ("M3SecondaryContainer", "M3OnSecondaryContainer", "", new Thickness(0), default),
            M3SplitButtonVariant.Elevated => ("M3SurfaceContainerLow", "M3Primary", "", new Thickness(0), BoxShadows.Parse("0 2 8 0 #2A000000")),
            M3SplitButtonVariant.Outlined => ("", "M3Primary", "M3OutlineVariant", new Thickness(1), default),
            _ => ("M3Primary", "M3OnPrimary", "", new Thickness(0), default)
        };

        M3BrushBind.SetResource(PART_Container, Border.BackgroundProperty, this, bgKey, Brushes.Transparent);
        M3BrushBind.SetResource(PART_Container, Border.BorderBrushProperty, this, borderKey, Brushes.Transparent);

        PART_Container.BorderThickness = borderThick;
        PART_Container.BoxShadow = shadow;

        M3BrushBind.SetResource(PART_PrimaryButton, Button.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(PART_MenuButton, Button.ForegroundProperty, this, fgKey);
        M3BrushBind.SetResource(PART_Divider, Border.BackgroundProperty, this, fgKey);
    }

    private void ApplySize()
    {
        if (PART_Container is null) return;
        double h = Size switch
        {
            M3ButtonSize.ExtraSmall => 32,
            M3ButtonSize.Medium => 48,
            M3ButtonSize.Large => 56,
            M3ButtonSize.ExtraLarge => 64,
            _ => 40
        };
        PART_Container.Height = h;
        PART_Container.CornerRadius = new CornerRadius(h * 0.5);
        PART_PrimaryButton.Height = h;
        PART_MenuButton.Height = h;
        PART_MenuButton.Width = h * 0.95;
        PART_Divider.Height = h * 0.5;
    }

    private void OnPrimaryButtonClick(object? sender, RoutedEventArgs e)
    {
        PrimaryClick?.Invoke(this, e);
        if (PrimaryCommand?.CanExecute(PrimaryCommandParameter) == true)
            PrimaryCommand.Execute(PrimaryCommandParameter);
    }

    private void OnMenuButtonClick(object? sender, RoutedEventArgs e)
    {
        if (SecondaryFlyout is null || PART_MenuButton is null)
            return;

        SetChevronTarget(180.0);
        void Restore(object? s, EventArgs args)
        {
            SecondaryFlyout.Closed -= Restore;
            SetChevronTarget(0.0);
        }
        SecondaryFlyout.Closed += Restore;
        SecondaryFlyout.ShowAt(PART_MenuButton);
    }

    private void SetChevronTarget(double angle)
    {
        _chevronSolver.ConfigureForCurrentScheme(0.70, 560, 0.92, 920);
        _chevronSolver.SetTarget(angle);
        _chevronLoop.Start();
    }

    private bool OnChevronFrame(double dt, TimeSpan _)
    {
        bool moving = _chevronSolver.Step(dt);
        _chevronRotate.Angle = _chevronSolver.Value;
        return moving;
    }
}
