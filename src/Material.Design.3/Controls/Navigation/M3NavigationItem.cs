using System;
using System.Windows.Input;

namespace MaterialDesign3.Controls;

public sealed class M3NavigationItem
{
    public string Label { get; init; } = string.Empty;
    public string? ShortLabel { get; init; }
    public M3IconKind IconKind { get; init; } = M3IconKind.Home;
    public int? BadgeCount { get; init; }
    public bool ShowBadgeDot { get; init; }
    public string? SectionHeader { get; init; }
    public bool PrecededByDivider { get; init; }
    public object? Tag { get; init; }
    public ICommand? Command { get; init; }

    public M3NavigationItem() { }

    public M3NavigationItem(string label, M3IconKind iconKind, int? badgeCount = null, object? tag = null, string? shortLabel = null)
    {
        Label = label;
        IconKind = iconKind;
        BadgeCount = badgeCount;
        Tag = tag;
        ShortLabel = shortLabel;
    }
}
