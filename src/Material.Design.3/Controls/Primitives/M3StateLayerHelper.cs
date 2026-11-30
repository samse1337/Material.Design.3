using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;

namespace MaterialDesign3.Controls;

/// <summary>
/// Shared helper for Material Design 3 pointer state layers (0.08 hover / 0.12 pressed opacity
/// with consistent 120ms opacity transition).
/// </summary>
internal static class M3StateLayerHelper
{
    public const double HoverOpacity = 0.08;
    public const double PressedOpacity = 0.12;

    public static Border Create(CornerRadius cornerRadius = default, double transitionMs = 120.0) => new()
    {
        CornerRadius = cornerRadius,
        Opacity = 0.0,
        IsHitTestVisible = false,
        Transitions =
        [
            new DoubleTransition
            {
                Property = Border.OpacityProperty,
                Duration = TimeSpan.FromMilliseconds(transitionMs)
            }
        ]
    };

    public static double GetOpacity(bool isEnabled, bool isPressed, bool isHovered) =>
        !isEnabled ? 0.0 : isPressed ? PressedOpacity : isHovered ? HoverOpacity : 0.0;
}
