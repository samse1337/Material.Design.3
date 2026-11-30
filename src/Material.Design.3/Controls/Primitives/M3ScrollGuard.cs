using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace MaterialDesign3.Controls;

/// <summary>
/// Prevents mouse-wheel events inside nested <see cref="ScrollViewer"/> containers and modal overlays
/// from leaking out and scrolling ancestor page ScrollViewers when reaching scroll boundaries or headers.
/// </summary>
public static class M3ScrollGuard
{
    public static readonly AttachedProperty<bool> IsolateWheelProperty =
        AvaloniaProperty.RegisterAttached<ScrollViewer, bool>("IsolateWheel", typeof(M3ScrollGuard), false);

    static M3ScrollGuard()
    {
        IsolateWheelProperty.Changed.AddClassHandler<ScrollViewer>((sv, e) =>
        {
            if (e.NewValue is true)
                IsolateWheel(sv);
        });
    }

    public static bool GetIsolateWheel(ScrollViewer scrollViewer) =>
        scrollViewer.GetValue(IsolateWheelProperty);

    public static void SetIsolateWheel(ScrollViewer scrollViewer, bool value) =>
        scrollViewer.SetValue(IsolateWheelProperty, value);

    public static bool CanScroll(ScrollViewer scrollViewer) =>
        scrollViewer.Extent.Height > scrollViewer.Viewport.Height + 0.5 ||
        scrollViewer.Extent.Width > scrollViewer.Viewport.Width + 0.5;

    public static void IsolateWheel(ScrollViewer scrollViewer, Control? outerContainer = null, bool alwaysContain = false)
    {
        scrollViewer.IsScrollChainingEnabled = false;
        scrollViewer.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
        {
            if (alwaysContain || CanScroll(scrollViewer))
                e.Handled = true;
        }, RoutingStrategies.Bubble);

        if (outerContainer is not null && !ReferenceEquals(outerContainer, scrollViewer))
        {
            outerContainer.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
            {
                if (alwaysContain || CanScroll(scrollViewer))
                    e.Handled = true;
            }, RoutingStrategies.Bubble);
        }
    }

    public static void BlockWheelPropagation(Control overlay, Func<bool>? shouldBlock = null)
    {
        overlay.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
        {
            if (shouldBlock is null || shouldBlock())
                e.Handled = true;
        }, RoutingStrategies.Bubble);
    }
}
