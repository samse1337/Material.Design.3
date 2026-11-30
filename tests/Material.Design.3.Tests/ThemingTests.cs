using System;
using Avalonia.Media;
using MaterialDesign3.Theming;
using Xunit;

namespace MaterialDesign3.Tests;

public sealed class ThemingTests
{
    [Fact]
    public void AllPresets_ProduceValidPalettes_WithWcagReadableContrast()
    {
        foreach (var preset in M3ThemeManager.Presets)
        {
            foreach (bool isDark in new[] { false, true })
            {
                var p = M3ColorPalette.FromOfficialScheme(preset.Id, isDark);
                Assert.Equal(isDark, p.IsDark);
                Assert.True(M3ColorPalette.ContrastRatio(p.Primary, p.OnPrimary) >= 4.5,
                    $"Low Primary contrast for {preset.Id} dark={isDark}");
                Assert.True(M3ColorPalette.ContrastRatio(p.Surface, p.OnSurface) >= 7.0,
                    $"Low Surface contrast for {preset.Id} dark={isDark}");
                Assert.NotEqual(default, p.PrimaryFixed);
                Assert.NotEqual(default, p.SecondaryFixed);
                Assert.NotEqual(default, p.TertiaryFixed);
            }
        }
    }

    [Theory]
    [InlineData(M3SchemeVariant.TonalSpot)]
    [InlineData(M3SchemeVariant.Expressive)]
    [InlineData(M3SchemeVariant.Vibrant)]
    [InlineData(M3SchemeVariant.Neutral)]
    [InlineData(M3SchemeVariant.Monochrome)]
    public void FromSeed_AllVariantsAndContrastLevels_GenerateValidRoles(M3SchemeVariant variant)
    {
        var seed = Color.Parse("#1A73E8");
        foreach (var contrast in Enum.GetValues<M3ContrastLevel>())
        {
            foreach (bool isDark in new[] { false, true })
            {
                var p = M3ColorPalette.FromSeed(seed, isDark, contrast, variant);
                Assert.Equal(contrast, p.ContrastLevel);
                Assert.Equal(variant, p.SchemeVariant);
                Assert.True(M3ColorPalette.ContrastRatio(p.Surface, p.OnSurface) >= 7.0);
                Assert.True(M3ColorPalette.ContrastRatio(p.Primary, p.OnPrimary) >= 4.5);
            }
        }
    }

    [Fact]
    public void ThemeManager_NormalizeHex_HandlesValidAndFallback()
    {
        Assert.Equal("#AABBCC", M3ThemeManager.NormalizeHex("aabbcc"));
        Assert.Equal("#112233", M3ThemeManager.NormalizeHex(" #112233 "));
        Assert.Equal("#6750A4", M3ThemeManager.NormalizeHex("invalid"));
    }
}
