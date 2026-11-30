using System;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public sealed record M3FabMenuItem(string Label, M3IconKind IconKind, ICommand? Command = null, Action? OnClick = null);

/// <summary>
/// Official Material 3 Expressive FAB Menu.
/// Morphs the Expressive 16dp Rounded Square FAB into a circular close button while rotating the icon
/// and cascading 2–6 pill-shaped secondary actions upward via 120Hz spring physics.
/// </summary>
public partial class M3FabMenu : UserControl
{
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<M3FabMenu, bool>(
            nameof(IsOpen),
            false,
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<IReadOnlyList<M3FabMenuItem>?> ItemsProperty =
        AvaloniaProperty.Register<M3FabMenu, IReadOnlyList<M3FabMenuItem>?>(nameof(Items));

    public static readonly StyledProperty<M3FabColorRole> ColorRoleProperty =
        AvaloniaProperty.Register<M3FabMenu, M3FabColorRole>(nameof(ColorRole), M3FabColorRole.Primary);

    public static readonly StyledProperty<M3IconKind> TriggerIconProperty =
        AvaloniaProperty.Register<M3FabMenu, M3IconKind>(nameof(TriggerIcon), M3IconKind.Add);

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public IReadOnlyList<M3FabMenuItem>? Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public M3FabColorRole ColorRole
    {
        get => GetValue(ColorRoleProperty);
        set => SetValue(ColorRoleProperty, value);
    }

    public M3IconKind TriggerIcon
    {
        get => GetValue(TriggerIconProperty);
        set => SetValue(TriggerIconProperty, value);
    }

    private readonly M3SpringSolver _openSolver = new(0.0, 0.66, 480);
    private readonly List<(Button Pill, M3SpringSolver Solver, ScaleTransform Scale, TranslateTransform Translate, double DelaySec)> _pillStates = [];
    private readonly RotateTransform _iconRotate = new(0);
    private readonly M3VsyncLoop _loop;
    private double _staggerElapsed;

    public M3FabMenu()
    {
        InitializeComponent();
        PART_TriggerIcon.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        PART_TriggerIcon.RenderTransform = _iconRotate;
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RebuildPills();
        ApplyTriggerColors();
        ApplyVisualState();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsProperty)
        {
            RebuildPills();
        }
        else if (change.Property == ColorRoleProperty)
        {
            RebuildPills();
            ApplyTriggerColors();
        }
        else if (change.Property == TriggerIconProperty && PART_TriggerIcon is not null)
        {
            PART_TriggerIcon.Kind = TriggerIcon;
        }
        else if (change.Property == IsOpenProperty)
        {
            SyncOpenState();
        }
        else if (change.Property == IsVisibleProperty && !IsVisible && IsOpen)
        {
            IsOpen = false;
        }
    }

    private void OnTriggerClick(object? sender, RoutedEventArgs e) => IsOpen = !IsOpen;

    private void OnBackdropPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (IsOpen)
        {
            IsOpen = false;
            e.Handled = true;
        }
    }

    private (string ContainerBg, string ContainerFg, string OpenBg, string OpenFg) GetRoleKeys() => ColorRole switch
    {
        M3FabColorRole.Secondary => ("M3SecondaryContainer", "M3OnSecondaryContainer", "M3Secondary", "M3OnSecondary"),
        M3FabColorRole.Tertiary => ("M3TertiaryContainer", "M3OnTertiaryContainer", "M3Tertiary", "M3OnTertiary"),
        _ => ("M3PrimaryContainer", "M3OnPrimaryContainer", "M3Primary", "M3OnPrimary")
    };

    private void ApplyTriggerColors()
    {
        if (PART_TriggerButton is null) return;
        var (cBg, cFg, oBg, oFg) = GetRoleKeys();
        M3BrushBind.SetResource(PART_TriggerButton, Button.BackgroundProperty, this, IsOpen ? oBg : cBg);
        M3BrushBind.SetResource(PART_TriggerButton, Button.ForegroundProperty, this, IsOpen ? oFg : cFg);
    }

    private void RebuildPills()
    {
        if (PART_MenuList is null) return;
        PART_MenuList.Children.Clear();
        _pillStates.Clear();

        if (Items is not { Count: > 0 } items)
            return;

        var (cBg, cFg, _, _) = GetRoleKeys();
        int total = items.Count;
        for (int i = 0; i < total; i++)
        {
            var item = items[i];
            var icon = new M3Icon
            {
                Kind = item.IconKind,
                Size = 18,
                VerticalAlignment = VerticalAlignment.Center
            };

            var content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                VerticalAlignment = VerticalAlignment.Center
            };

            var pill = new Button
            {
                Classes = { "fab-menu-pill" },
                Opacity = IsOpen ? 1.0 : 0.0
            };
            pill.Bind(Button.BackgroundProperty, this.GetResourceObservable(cBg));
            pill.Bind(Button.ForegroundProperty, this.GetResourceObservable(cFg));

            icon.Bind(M3Icon.ForegroundProperty, pill.GetObservable(Button.ForegroundProperty));
            content.Children.Add(icon);
            content.Children.Add(new TextBlock
            {
                Text = item.Label,
                FontSize = 13.5,
                FontWeight = FontWeight.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            });
            pill.Content = content;

            var capturedItem = item;
            pill.Click += (_, _) =>
            {
                IsOpen = false;
                capturedItem.OnClick?.Invoke();
                if (capturedItem.Command?.CanExecute(null) == true)
                    capturedItem.Command.Execute(null);
            };

            var scale = new ScaleTransform(IsOpen ? 1.0 : 0.84, IsOpen ? 1.0 : 0.84);
            var translate = new TranslateTransform(0, IsOpen ? 0.0 : 18.0);
            var group = new TransformGroup();
            group.Children.Add(scale);
            group.Children.Add(translate);
            pill.RenderTransformOrigin = new RelativePoint(1.0, 0.5, RelativeUnit.Relative);
            pill.RenderTransform = group;

            double delay = (total - 1 - i) * 0.032;
            var solver = new M3SpringSolver(IsOpen ? 1.0 : 0.0, 0.64, 520);
            _pillStates.Add((pill, solver, scale, translate, delay));
            PART_MenuList.Children.Add(pill);
        }
    }

    private void SyncOpenState()
    {
        bool open = IsOpen;
        _staggerElapsed = 0.0;

        _openSolver.ConfigureForCurrentScheme(0.64, 480, 0.92, 860);
        _openSolver.SetTarget(open ? 1.0 : 0.0);

        foreach (var (_, solver, _, _, _) in _pillStates)
        {
            solver.ConfigureForCurrentScheme(0.64, 520, 0.92, 920);
            if (!open)
                solver.SetTarget(0.0);
        }

        ApplyTriggerColors();

        if (PART_Backdrop is not null)
            PART_Backdrop.IsHitTestVisible = open;

        if (PART_MenuList is not null)
        {
            if (open)
                PART_MenuList.IsVisible = true;
            PART_MenuList.IsHitTestVisible = open;
        }

        _loop.Start();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
            return false;

        bool open = IsOpen;
        _staggerElapsed += dt;

        bool anyMoving = _openSolver.Step(dt);

        foreach (var (_, solver, _, _, delay) in _pillStates)
        {
            if (open)
            {
                if (_staggerElapsed >= delay)
                {
                    solver.SetTarget(1.0);
                    anyMoving |= solver.Step(dt);
                }
                else
                {
                    anyMoving = true;
                }
            }
            else
            {
                solver.SetTarget(0.0);
                anyMoving |= solver.Step(dt);
            }
        }

        ApplyVisualState();

        if (!anyMoving && !open && PART_MenuList is not null)
            PART_MenuList.IsVisible = false;

        return anyMoving;
    }

    private void ApplyVisualState()
    {
        double t = Math.Clamp(_openSolver.Value, 0.0, 1.15);
        double clamped = Math.Clamp(t, 0.0, 1.0);

        if (PART_TriggerButton is not null)
        {
            double radius = Math.Clamp(16.0 + 10.0 * t, 12.0, 26.0);
            PART_TriggerButton.CornerRadius = new CornerRadius(radius);
        }

        _iconRotate.Angle = 135.0 * t;

        if (PART_Backdrop is not null)
            PART_Backdrop.Opacity = 0.28 * clamped;

        foreach (var (pill, solver, scale, translate, _) in _pillStates)
        {
            double p = solver.Value;
            double pClamped = Math.Clamp(p, 0.0, 1.0);
            double s = 0.82 + 0.18 * p;
            scale.ScaleX = Math.Max(0.1, s);
            scale.ScaleY = Math.Max(0.1, s);
            translate.Y = 18.0 * (1.0 - p);
            pill.Opacity = pClamped;
        }
    }
}
