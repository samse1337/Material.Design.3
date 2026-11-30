using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace MaterialDesign3.Motion;

/// <summary>
/// Attached vsync motion behaviors for M3 Expressive entrance and dropdown animations.
/// </summary>
public static class M3MotionBehavior
{
    private static readonly Dictionary<Visual, M3VsyncLoop> ActiveLoops = [];
    private static readonly Dictionary<Visual, bool> LastEffectiveVisible = [];

    public static readonly AttachedProperty<bool> AnimateOnVisibleProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("AnimateOnVisible", typeof(M3MotionBehavior));

    public static readonly AttachedProperty<bool> AnimateDropdownProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("AnimateDropdown", typeof(M3MotionBehavior));

    public static readonly AttachedProperty<double> FromTranslateYProperty =
        AvaloniaProperty.RegisterAttached<Control, double>("FromTranslateY", typeof(M3MotionBehavior), 18.0);

    public static readonly AttachedProperty<double> FromScaleProperty =
        AvaloniaProperty.RegisterAttached<Control, double>("FromScale", typeof(M3MotionBehavior), 0.98);

    public static readonly AttachedProperty<bool> UseFastSpringProperty =
        AvaloniaProperty.RegisterAttached<Control, bool>("UseFastSpring", typeof(M3MotionBehavior), false);

    static M3MotionBehavior()
    {
        AnimateOnVisibleProperty.Changed.AddClassHandler<Control>(OnAnimationModeChanged);
        AnimateDropdownProperty.Changed.AddClassHandler<Control>(OnAnimationModeChanged);
    }

    public static bool GetAnimateOnVisible(Control element) => element.GetValue(AnimateOnVisibleProperty);
    public static void SetAnimateOnVisible(Control element, bool value) => element.SetValue(AnimateOnVisibleProperty, value);

    public static bool GetAnimateDropdown(Control element) => element.GetValue(AnimateDropdownProperty);
    public static void SetAnimateDropdown(Control element, bool value) => element.SetValue(AnimateDropdownProperty, value);

    public static double GetFromTranslateY(Control element) => element.GetValue(FromTranslateYProperty);
    public static void SetFromTranslateY(Control element, double value) => element.SetValue(FromTranslateYProperty, value);

    public static double GetFromScale(Control element) => element.GetValue(FromScaleProperty);
    public static void SetFromScale(Control element, double value) => element.SetValue(FromScaleProperty, value);

    public static bool GetUseFastSpring(Control element) => element.GetValue(UseFastSpringProperty);
    public static void SetUseFastSpring(Control element, bool value) => element.SetValue(UseFastSpringProperty, value);

    private static void OnAnimationModeChanged(Control control, AvaloniaPropertyChangedEventArgs args)
    {
        bool anyEnabled = GetAnimateOnVisible(control) || GetAnimateDropdown(control);

        control.PropertyChanged -= OnControlPropertyChanged;
        control.AttachedToVisualTree -= OnControlAttached;
        control.DetachedFromVisualTree -= OnControlDetached;
        control.EffectiveViewportChanged -= OnControlEffectiveViewportChanged;
        control.SizeChanged -= OnControlSizeChanged;

        if (anyEnabled)
        {
            control.PropertyChanged += OnControlPropertyChanged;
            control.AttachedToVisualTree += OnControlAttached;
            control.DetachedFromVisualTree += OnControlDetached;
            control.EffectiveViewportChanged += OnControlEffectiveViewportChanged;
            control.SizeChanged += OnControlSizeChanged;
            SyncEffectiveVisibility(control);
        }
        else
        {
            LastEffectiveVisible.Remove(control);
            StopLoop(control);
        }
    }

    private static void OnControlAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control)
            SyncEffectiveVisibility(control);
    }

    private static void OnControlDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (sender is Control control)
        {
            StopLoop(control);
            LastEffectiveVisible.Remove(control);
            control.Opacity = 1.0;
            control.RenderTransform = null;
        }
    }

    private static void OnControlPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == Visual.IsVisibleProperty && sender is Control control)
            SyncEffectiveVisibility(control);
    }

    private static void OnControlEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        if (sender is Control control)
            SyncEffectiveVisibility(control);
    }

    private static void OnControlSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is Control control)
            SyncEffectiveVisibility(control);
    }

    private static void SyncEffectiveVisibility(Control control)
    {
        bool nowVisible = control.IsEffectivelyVisible && TopLevel.GetTopLevel(control) is not null;
        bool wasVisible = LastEffectiveVisible.TryGetValue(control, out bool prev) && prev;
        LastEffectiveVisible[control] = nowVisible;

        if (nowVisible && !wasVisible)
        {
            TriggerAnimation(control);
        }
        else if (!nowVisible)
        {
            StopLoop(control);
            control.Opacity = 1.0;
            control.RenderTransform = null;
        }
    }

    private static void TriggerAnimation(Control control)
    {
        StopLoop(control);

        if (GetAnimateDropdown(control))
        {
            ActiveLoops[control] = M3SpringEasing.AnimateDropdown(control);
            return;
        }

        var spring = GetUseFastSpring(control)
            ? M3SpringEasing.CurrentFastSpatial
            : M3SpringEasing.CurrentDefaultSpatial;

        ActiveLoops[control] = M3SpringEasing.AnimateEntrance(
            control,
            fromTranslateY: GetFromTranslateY(control),
            fromScale: GetFromScale(control),
            fromOpacity: 0,
            spatialSpring: spring);
    }

    private static void StopLoop(Visual visual)
    {
        if (ActiveLoops.Remove(visual, out var loop))
            loop.Stop();
    }
}
