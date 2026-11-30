using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace MaterialDesign3.Controls;

public sealed record M3MenuItemSpec(
    string Label,
    M3IconKind? IconKind = null,
    string? Shortcut = null,
    Action? OnClick = null,
    bool IsEnabled = true,
    bool PrecededBySeparator = false,
    IReadOnlyList<M3MenuItemSpec>? Children = null);

/// <summary>
/// Helper factory to construct Material Design 3 styled <see cref="MenuFlyout"/> instances
/// with optional leading <see cref="M3Icon"/>, trailing keyboard shortcut hints, separators, and nested submenus.
/// </summary>
public static class M3Menu
{
    public static MenuFlyout CreateFlyout(IEnumerable<M3MenuItemSpec> items, PlacementMode placement = PlacementMode.BottomEdgeAlignedLeft)
    {
        var flyout = new MenuFlyout { Placement = placement };
        PopulateItems(flyout.Items, items);
        return flyout;
    }

    private static void PopulateItems(ItemCollection target, IEnumerable<M3MenuItemSpec> specs)
    {
        foreach (var spec in specs)
        {
            if (spec.PrecededBySeparator)
                target.Add(new Separator());

            var row = new Grid
            {
                ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
                MinWidth = 176
            };

            if (spec.IconKind.HasValue)
            {
                var icon = new M3Icon
                {
                    Kind = spec.IconKind.Value,
                    Size = 18,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 12, 0)
                };
                row.Children.Add(icon);
            }

            var label = new TextBlock
            {
                Text = spec.Label,
                FontSize = 13.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(label, 1);
            row.Children.Add(label);

            if (!string.IsNullOrWhiteSpace(spec.Shortcut))
            {
                var shortcut = new TextBlock
                {
                    Text = spec.Shortcut,
                    FontSize = 12,
                    Opacity = 0.65,
                    Margin = new Thickness(18, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(shortcut, 2);
                row.Children.Add(shortcut);
            }

            var mi = new MenuItem
            {
                Header = row,
                IsEnabled = spec.IsEnabled
            };

            if (spec.OnClick is not null)
                mi.Click += (_, _) => spec.OnClick();

            if (spec.Children is { Count: > 0 })
                PopulateItems(mi.Items, spec.Children);

            target.Add(mi);
        }
    }
}
