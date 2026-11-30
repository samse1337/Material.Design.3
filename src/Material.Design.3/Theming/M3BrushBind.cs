using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;

namespace MaterialDesign3.Theming;

/// <summary>
/// Manages dynamic resource subscriptions on child visuals so switching between a dynamic M3 brush
/// and a direct fallback value (e.g. Brushes.Transparent) cleanly disposes prior subscriptions.
/// </summary>
internal static class M3BrushBind
{
    private static readonly ConditionalWeakTable<AvaloniaObject, Dictionary<AvaloniaProperty, IDisposable>> Active = new();

    public static void SetResource(
        AvaloniaObject target,
        AvaloniaProperty property,
        Control host,
        string? resourceKey,
        object? fallbackValue = null)
    {
        var map = Active.GetOrCreateValue(target);
        if (map.Remove(property, out var prev))
            prev.Dispose();

        if (string.IsNullOrEmpty(resourceKey))
        {
            target.SetValue(property, fallbackValue);
            return;
        }

        map[property] = target.Bind(property, host.GetResourceObservable(resourceKey));
    }

    public static void SetObservable(
        AvaloniaObject target,
        AvaloniaProperty property,
        IObservable<object?> observable)
    {
        var map = Active.GetOrCreateValue(target);
        if (map.Remove(property, out var prev))
            prev.Dispose();

        map[property] = target.Bind(property, observable);
    }

    public static void Clear(AvaloniaObject target)
    {
        if (!Active.TryGetValue(target, out var map))
            return;

        foreach (var sub in map.Values)
            sub.Dispose();
        map.Clear();
    }
}
