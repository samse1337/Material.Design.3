using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace MaterialDesign3.Theming;

public enum M3ThemeMode
{
    Dark,
    Light,
    System
}

public enum M3MotionScheme
{
    Expressive,
    Standard
}

public sealed record M3SeedPreset(string Id, string Name, string Hex)
{
    public Color SeedColor => Color.Parse(Hex);
}

public sealed class M3ThemeManager
{
    public static M3ThemeManager Instance { get; } = new();

    public static IReadOnlyList<M3SeedPreset> Presets { get; } =
    [
        new("m3-baseline", "M3 Baseline", "#6750A4"),
        new("google-blue", "Google Blue", "#0B57D0"),
        new("pixel-sage", "Pixel Sage", "#386A20"),
        new("pixel-rose", "Pixel Rose", "#984061"),
        new("pixel-sand", "Pixel Sand", "#7D5700"),
        new("pixel-lagoon", "Pixel Lagoon", "#006874"),
        new("pixel-sakura", "Sakura", "#D81B60"),
        new("pixel-amber", "Amber", "#C25700"),
        new("pixel-emerald", "Emerald", "#006E4B"),
        new("pixel-indigo", "Indigo", "#3B5BA9"),
        new("pixel-mint", "Mint", "#006B5E"),
        new("pixel-slate", "Slate", "#4A6278"),
    ];

    public M3ThemeMode ThemeMode { get; private set; } = M3ThemeMode.Dark;
    public M3MotionScheme MotionScheme { get; private set; } = M3MotionScheme.Expressive;
    public M3ContrastLevel ContrastLevel { get; private set; } = M3ContrastLevel.Standard;
    public M3SchemeVariant SchemeVariant { get; private set; } = M3SchemeVariant.TonalSpot;
    public string ActivePresetId { get; private set; } = "m3-baseline";
    public string CustomSeedHex { get; private set; } = "#6750A4";
    public bool IsCustomSeed => string.Equals(ActivePresetId, "custom", StringComparison.OrdinalIgnoreCase);
    public Color SeedColor { get; private set; } = Color.Parse("#6750A4");
    public M3ColorPalette CurrentPalette { get; private set; } = M3ColorPalette.FromOfficialScheme("m3-baseline", true);

    public event Action? ThemeChanged;

    private M3ThemeManager()
    {
    }

    public void Initialize() => Apply();

    public void SetPreset(M3SeedPreset preset)
    {
        ActivePresetId = preset.Id;
        Apply();
    }

    public void SetCustomSeed(string hex)
    {
        CustomSeedHex = NormalizeHex(hex);
        ActivePresetId = "custom";
        Apply();
    }

    public void SetCustomSeedPreviewValue(string hex)
    {
        CustomSeedHex = NormalizeHex(hex);
    }

    public void SetThemeMode(M3ThemeMode mode)
    {
        ThemeMode = mode;
        Apply();
    }

    public void ToggleDarkLight()
    {
        bool currentlyDark = ResolveIsDark(ThemeMode);
        SetThemeMode(currentlyDark ? M3ThemeMode.Light : M3ThemeMode.Dark);
    }

    public void SetMotionScheme(M3MotionScheme scheme)
    {
        if (MotionScheme == scheme) return;
        MotionScheme = scheme;
        ThemeChanged?.Invoke();
    }

    public void SetContrastLevel(M3ContrastLevel level)
    {
        if (ContrastLevel == level) return;
        ContrastLevel = level;
        Apply();
    }

    public void SetSchemeVariant(M3SchemeVariant variant)
    {
        if (SchemeVariant == variant) return;
        SchemeVariant = variant;
        Apply();
    }

    public bool IsCurrentlyDark => ResolveIsDark(ThemeMode);

    public void ApplyPreset(string presetId, M3ThemeMode mode)
    {
        ActivePresetId = presetId;
        ThemeMode = mode;
        Apply();
    }

    public void Apply()
    {
        bool isDark = ResolveIsDark(ThemeMode);
        var palette = string.Equals(ActivePresetId, "custom", StringComparison.OrdinalIgnoreCase)
            ? M3ColorPalette.FromSeed(Color.Parse(NormalizeHex(CustomSeedHex)), isDark, ContrastLevel, SchemeVariant)
            : M3ColorPalette.FromOfficialScheme(ActivePresetId, isDark, ContrastLevel, SchemeVariant);

        SeedColor = palette.Seed;
        CurrentPalette = palette;

        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = ThemeMode switch
            {
                M3ThemeMode.Dark => ThemeVariant.Dark,
                M3ThemeMode.Light => ThemeVariant.Light,
                _ => ThemeVariant.Default
            };

            ApplyPaletteToResources(app.Resources, palette, isDark);
        }

        ThemeChanged?.Invoke();
    }

    public static void ApplyPaletteToResources(IResourceDictionary res, M3ColorPalette palette, bool isDark)
    {
        SetBrush(res, "M3Primary", palette.Primary);
        SetBrush(res, "M3OnPrimary", palette.OnPrimary);
        SetBrush(res, "M3PrimaryContainer", palette.PrimaryContainer);
        SetBrush(res, "M3OnPrimaryContainer", palette.OnPrimaryContainer);

        SetBrush(res, "M3Secondary", palette.Secondary);
        SetBrush(res, "M3OnSecondary", palette.OnSecondary);
        SetBrush(res, "M3SecondaryContainer", palette.SecondaryContainer);
        SetBrush(res, "M3OnSecondaryContainer", palette.OnSecondaryContainer);

        SetBrush(res, "M3Tertiary", palette.Tertiary);
        SetBrush(res, "M3OnTertiary", palette.OnTertiary);
        SetBrush(res, "M3TertiaryContainer", palette.TertiaryContainer);
        SetBrush(res, "M3OnTertiaryContainer", palette.OnTertiaryContainer);

        SetBrush(res, "M3Error", palette.Error);
        SetBrush(res, "M3OnError", palette.OnError);
        SetBrush(res, "M3ErrorContainer", palette.ErrorContainer);
        SetBrush(res, "M3OnErrorContainer", palette.OnErrorContainer);

        SetBrush(res, "M3PrimaryFixed", palette.PrimaryFixed);
        SetBrush(res, "M3PrimaryFixedDim", palette.PrimaryFixedDim);
        SetBrush(res, "M3OnPrimaryFixed", palette.OnPrimaryFixed);
        SetBrush(res, "M3OnPrimaryFixedVariant", palette.OnPrimaryFixedVariant);

        SetBrush(res, "M3SecondaryFixed", palette.SecondaryFixed);
        SetBrush(res, "M3SecondaryFixedDim", palette.SecondaryFixedDim);
        SetBrush(res, "M3OnSecondaryFixed", palette.OnSecondaryFixed);
        SetBrush(res, "M3OnSecondaryFixedVariant", palette.OnSecondaryFixedVariant);

        SetBrush(res, "M3TertiaryFixed", palette.TertiaryFixed);
        SetBrush(res, "M3TertiaryFixedDim", palette.TertiaryFixedDim);
        SetBrush(res, "M3OnTertiaryFixed", palette.OnTertiaryFixed);
        SetBrush(res, "M3OnTertiaryFixedVariant", palette.OnTertiaryFixedVariant);

        SetBrush(res, "M3Surface", palette.Surface);
        SetBrush(res, "M3OnSurface", palette.OnSurface);
        SetBrush(res, "M3SurfaceVariant", palette.SurfaceVariant);
        SetBrush(res, "M3OnSurfaceVariant", palette.OnSurfaceVariant);
        SetBrush(res, "M3SurfaceDim", palette.SurfaceDim);
        SetBrush(res, "M3SurfaceBright", palette.SurfaceBright);

        SetBrush(res, "M3SurfaceContainerLowest", palette.SurfaceContainerLowest);
        SetBrush(res, "M3SurfaceContainerLow", palette.SurfaceContainerLow);
        SetBrush(res, "M3SurfaceContainer", palette.SurfaceContainer);
        SetBrush(res, "M3SurfaceContainerHigh", palette.SurfaceContainerHigh);
        SetBrush(res, "M3SurfaceContainerHighest", palette.SurfaceContainerHighest);

        SetBrush(res, "M3Outline", palette.Outline);
        SetBrush(res, "M3OutlineVariant", palette.OutlineVariant);

        SetBrush(res, "M3InverseSurface", palette.InverseSurface);
        SetBrush(res, "M3InverseOnSurface", palette.InverseOnSurface);
        SetBrush(res, "M3InversePrimary", palette.InversePrimary);
        SetBrush(res, "M3Scrim", palette.Scrim);
        SetBrush(res, "M3Shadow", palette.Shadow);

        SetBrush(res, "M3StateHover", palette.StateHover);
        SetBrush(res, "M3StateFocus", palette.StateFocus);
        SetBrush(res, "M3StatePressed", palette.StatePressed);
        SetBrush(res, "M3StateDragged", palette.StateDragged);

        SetBrush(res, "M3AuthCardBackground", isDark ? palette.Surface : Colors.White);
        SetBrush(res, "M3SegmentTrack", isDark ? palette.SurfaceContainerLowest : palette.SurfaceContainerHigh);
        SetBrush(res, "M3SegmentPill", isDark ? palette.SecondaryContainer : Colors.White);
        SetBrush(res, "M3SegmentPillForeground", isDark ? palette.OnSecondaryContainer : palette.Primary);

        res["SystemAccentColor"] = palette.Primary;
        res["SystemAccentColorLight1"] = palette.PrimaryContainer;
        res["SystemAccentColorDark1"] = palette.Primary;
        SetBrush(res, "TextControlForeground", palette.OnSurface);
        SetBrush(res, "TextControlForegroundPointerOver", palette.OnSurface);
        SetBrush(res, "TextControlForegroundFocused", palette.OnSurface);
        SetBrush(res, "TextControlPlaceholderForeground", palette.OnSurfaceVariant);
        SetBrush(res, "TextControlSelectionHighlightColor", palette.PrimaryContainer);
    }

    public static string NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return "#6750A4";
        string trimmed = hex.Trim();
        if (!trimmed.StartsWith('#')) trimmed = "#" + trimmed;
        return Color.TryParse(trimmed, out var c)
            ? $"#{c.R:X2}{c.G:X2}{c.B:X2}"
            : "#6750A4";
    }

    private static bool ResolveIsDark(M3ThemeMode mode)
    {
        if (mode == M3ThemeMode.Dark) return true;
        if (mode == M3ThemeMode.Light) return false;
        return Application.Current?.ActualThemeVariant != ThemeVariant.Light;
    }

    private static void SetBrush(IResourceDictionary res, string key, Color color)
    {
        if (res.TryGetValue(key, out var existing) && existing is SolidColorBrush brush)
        {
            brush.Color = color;
            return;
        }
        res[key] = new SolidColorBrush(color);
    }
}
