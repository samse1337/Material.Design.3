using System;
using Avalonia.Media;

namespace MaterialDesign3.Theming;

public enum M3ContrastLevel
{
    Standard,
    Medium,
    High
}

public enum M3SchemeVariant
{
    TonalSpot,
    Expressive,
    Vibrant,
    Neutral,
    Monochrome
}

/// <summary>
/// Google Material 3 Color Roles with exact official Google / Pixel schemes,
/// Fixed accent roles, state layer opacities, and OKLCH perceptual generator
/// supporting ContrastLevel (Standard/Medium/High) and SchemeVariant.
/// </summary>
public sealed class M3ColorPalette
{
    public required Color Seed { get; init; }
    public required bool IsDark { get; init; }
    public M3ContrastLevel ContrastLevel { get; init; } = M3ContrastLevel.Standard;
    public M3SchemeVariant SchemeVariant { get; init; } = M3SchemeVariant.TonalSpot;

    public required Color Primary { get; init; }
    public required Color OnPrimary { get; init; }
    public required Color PrimaryContainer { get; init; }
    public required Color OnPrimaryContainer { get; init; }

    public required Color Secondary { get; init; }
    public required Color OnSecondary { get; init; }
    public required Color SecondaryContainer { get; init; }
    public required Color OnSecondaryContainer { get; init; }

    public required Color Tertiary { get; init; }
    public required Color OnTertiary { get; init; }
    public required Color TertiaryContainer { get; init; }
    public required Color OnTertiaryContainer { get; init; }

    public required Color Error { get; init; }
    public required Color OnError { get; init; }
    public required Color ErrorContainer { get; init; }
    public required Color OnErrorContainer { get; init; }

    // Official M3 Fixed accent roles (constant across Light/Dark themes)
    public required Color PrimaryFixed { get; init; }
    public required Color PrimaryFixedDim { get; init; }
    public required Color OnPrimaryFixed { get; init; }
    public required Color OnPrimaryFixedVariant { get; init; }

    public required Color SecondaryFixed { get; init; }
    public required Color SecondaryFixedDim { get; init; }
    public required Color OnSecondaryFixed { get; init; }
    public required Color OnSecondaryFixedVariant { get; init; }

    public required Color TertiaryFixed { get; init; }
    public required Color TertiaryFixedDim { get; init; }
    public required Color OnTertiaryFixed { get; init; }
    public required Color OnTertiaryFixedVariant { get; init; }

    public required Color Surface { get; init; }
    public required Color OnSurface { get; init; }
    public required Color SurfaceVariant { get; init; }
    public required Color OnSurfaceVariant { get; init; }
    public required Color SurfaceDim { get; init; }
    public required Color SurfaceBright { get; init; }

    public required Color SurfaceContainerLowest { get; init; }
    public required Color SurfaceContainerLow { get; init; }
    public required Color SurfaceContainer { get; init; }
    public required Color SurfaceContainerHigh { get; init; }
    public required Color SurfaceContainerHighest { get; init; }

    public required Color Outline { get; init; }
    public required Color OutlineVariant { get; init; }

    public required Color InverseSurface { get; init; }
    public required Color InverseOnSurface { get; init; }
    public required Color InversePrimary { get; init; }
    public required Color Scrim { get; init; }
    public required Color Shadow { get; init; }

    public required Color StateHover { get; init; }
    public required Color StateFocus { get; init; }
    public required Color StatePressed { get; init; }
    public required Color StateDragged { get; init; }

    private static Color C(string hex) => Color.Parse(hex);

    public static M3ColorPalette FromOfficialScheme(
        string schemeId,
        bool isDark,
        M3ContrastLevel contrast = M3ContrastLevel.Standard,
        M3SchemeVariant variant = M3SchemeVariant.TonalSpot)
    {
        if (contrast != M3ContrastLevel.Standard || variant != M3SchemeVariant.TonalSpot)
        {
            var basePreset = FromOfficialScheme(schemeId, isDark, M3ContrastLevel.Standard, M3SchemeVariant.TonalSpot);
            return FromSeed(basePreset.Seed, isDark, contrast, variant);
        }

        return (schemeId, isDark) switch
        {
            ("google-blue", true) => Build(
                seed: "#0B57D0", isDark: true,
                primary: "#A8C7FA", onPrimary: "#062E6F", primaryContainer: "#0842A0", onPrimaryContainer: "#D3E3FD",
                secondary: "#C2E7FF", onSecondary: "#003355", secondaryContainer: "#004A77", onSecondaryContainer: "#C2E7FF",
                tertiary: "#6DD58C", onTertiary: "#0A3818", tertiaryContainer: "#0F5223", onTertiaryContainer: "#C4EED0",
                error: "#F2B8B5", onError: "#601410", errorContainer: "#8C1D18", onErrorContainer: "#F9DEDC",
                surface: "#131314", onSurface: "#E3E3E3", surfaceVariant: "#444746", onSurfaceVariant: "#C4C7C5",
                surfaceDim: "#0E0E0F", surfaceBright: "#37393B",
                lowest: "#0E0E0F", low: "#1B1C1E", container: "#1E1F20", high: "#282A2C", highest: "#333537",
                outline: "#8E918F", outlineVariant: "#444746",
                invSurface: "#E3E3E3", invOnSurface: "#303030", invPrimary: "#0B57D0"),

            ("google-blue", false) => Build(
                seed: "#0B57D0", isDark: false,
                primary: "#0B57D0", onPrimary: "#FFFFFF", primaryContainer: "#D3E3FD", onPrimaryContainer: "#041E49",
                secondary: "#00639B", onSecondary: "#FFFFFF", secondaryContainer: "#C2E7FF", onSecondaryContainer: "#001D35",
                tertiary: "#146C2E", onTertiary: "#FFFFFF", tertiaryContainer: "#C4EED0", onTertiaryContainer: "#072711",
                error: "#B3261E", onError: "#FFFFFF", errorContainer: "#F9DEDC", onErrorContainer: "#410E0B",
                surface: "#F8FAFD", onSurface: "#1F1F1F", surfaceVariant: "#E1E3E1", onSurfaceVariant: "#444746",
                surfaceDim: "#D3D8E0", surfaceBright: "#FFFFFF",
                lowest: "#FFFFFF", low: "#F0F4F9", container: "#E9EEF6", high: "#E1E7F0", highest: "#D7E0EC",
                outline: "#747775", outlineVariant: "#C4C7C5",
                invSurface: "#303030", invOnSurface: "#F2F2F2", invPrimary: "#A8C7FA"),

            ("m3-baseline", true) => Build(
                seed: "#6750A4", isDark: true,
                primary: "#D0BCFF", onPrimary: "#381E72", primaryContainer: "#4F378B", onPrimaryContainer: "#EADDFF",
                secondary: "#CCC2DC", onSecondary: "#332D41", secondaryContainer: "#4A4458", onSecondaryContainer: "#E8DEF8",
                tertiary: "#EFB8C8", onTertiary: "#492532", tertiaryContainer: "#633B48", onTertiaryContainer: "#FFD8E4",
                error: "#F2B8B5", onError: "#601410", errorContainer: "#8C1D18", onErrorContainer: "#F9DEDC",
                surface: "#141218", onSurface: "#E6E0E9", surfaceVariant: "#49454F", onSurfaceVariant: "#CAC4D0",
                surfaceDim: "#141218", surfaceBright: "#3B383E",
                lowest: "#0F0D13", low: "#1D1B20", container: "#211F26", high: "#2B2930", highest: "#36343B",
                outline: "#938F99", outlineVariant: "#49454F",
                invSurface: "#E6E0E9", invOnSurface: "#322F35", invPrimary: "#6750A4"),

            ("m3-baseline", false) => Build(
                seed: "#6750A4", isDark: false,
                primary: "#6750A4", onPrimary: "#FFFFFF", primaryContainer: "#EADDFF", onPrimaryContainer: "#21005D",
                secondary: "#625B71", onSecondary: "#FFFFFF", secondaryContainer: "#E8DEF8", onSecondaryContainer: "#1D192B",
                tertiary: "#7D5260", onTertiary: "#FFFFFF", tertiaryContainer: "#FFD8E4", onTertiaryContainer: "#31111D",
                error: "#B3261E", onError: "#FFFFFF", errorContainer: "#F9DEDC", onErrorContainer: "#410E0B",
                surface: "#FEF7FF", onSurface: "#1D1B20", surfaceVariant: "#E7E0EC", onSurfaceVariant: "#49454F",
                surfaceDim: "#DED8E1", surfaceBright: "#FEF7FF",
                lowest: "#FFFFFF", low: "#F7F2FA", container: "#F3EDF7", high: "#ECE6F0", highest: "#E6E0E9",
                outline: "#79747E", outlineVariant: "#CAC4D0",
                invSurface: "#322F35", invOnSurface: "#F5EFF7", invPrimary: "#D0BCFF"),

            ("pixel-sage", true) => Build(
                seed: "#386A20", isDark: true,
                primary: "#B1D18A", onPrimary: "#1F3701", primaryContainer: "#354E16", onPrimaryContainer: "#CDEDA3",
                secondary: "#BFCBAD", onSecondary: "#2A331E", secondaryContainer: "#404A33", onSecondaryContainer: "#DCE7C8",
                tertiary: "#A0CFD0", onTertiary: "#003738", tertiaryContainer: "#1F4E4F", onTertiaryContainer: "#BCEBEC",
                error: "#FFB4AB", onError: "#690005", errorContainer: "#93000A", onErrorContainer: "#FFDAD6",
                surface: "#11140E", onSurface: "#E2E3D8", surfaceVariant: "#44483D", onSurfaceVariant: "#C5C8BA",
                surfaceDim: "#11140E", surfaceBright: "#373A33",
                lowest: "#0C0F0A", low: "#191D16", container: "#1E211A", high: "#282B24", highest: "#33362E",
                outline: "#8F9285", outlineVariant: "#44483D",
                invSurface: "#E2E3D8", invOnSurface: "#2E312A", invPrimary: "#4C662B"),

            ("pixel-sage", false) => Build(
                seed: "#386A20", isDark: false,
                primary: "#4C662B", onPrimary: "#FFFFFF", primaryContainer: "#CDEDA3", onPrimaryContainer: "#102000",
                secondary: "#586249", onSecondary: "#FFFFFF", secondaryContainer: "#DCE7C8", onSecondaryContainer: "#151E0B",
                tertiary: "#386666", onTertiary: "#FFFFFF", tertiaryContainer: "#BCEBEC", onTertiaryContainer: "#002020",
                error: "#BA1A1A", onError: "#FFFFFF", errorContainer: "#FFDAD6", onErrorContainer: "#410002",
                surface: "#F9FAEF", onSurface: "#1A1C16", surfaceVariant: "#E1E4D5", onSurfaceVariant: "#44483D",
                surfaceDim: "#DADBD0", surfaceBright: "#F9FAEF",
                lowest: "#FFFFFF", low: "#F3F4E9", container: "#EEEFE3", high: "#E8E9DE", highest: "#E2E3D8",
                outline: "#75796C", outlineVariant: "#C5C8BA",
                invSurface: "#2F312A", invOnSurface: "#F1F2E6", invPrimary: "#B1D18A"),

            ("pixel-rose", true) => Build(
                seed: "#984061", isDark: true,
                primary: "#FFB1C8", onPrimary: "#5E1133", primaryContainer: "#7B2949", onPrimaryContainer: "#FFD9E2",
                secondary: "#E3BDC6", onSecondary: "#422931", secondaryContainer: "#5B3F47", onSecondaryContainer: "#FED9E2",
                tertiary: "#EFBD94", onTertiary: "#48290B", tertiaryContainer: "#613F20", onTertiaryContainer: "#FFDCC2",
                error: "#FFB4AB", onError: "#690005", errorContainer: "#93000A", onErrorContainer: "#FFDAD6",
                surface: "#171214", onSurface: "#EBE0E1", surfaceVariant: "#514347", onSurfaceVariant: "#D5C2C6",
                surfaceDim: "#171214", surfaceBright: "#3E3739",
                lowest: "#120D0F", low: "#201A1C", container: "#241E20", high: "#2F282A", highest: "#3A3235",
                outline: "#9E8C90", outlineVariant: "#514347",
                invSurface: "#EBE0E1", invOnSurface: "#352F31", invPrimary: "#984061"),

            ("pixel-rose", false) => Build(
                seed: "#984061", isDark: false,
                primary: "#984061", onPrimary: "#FFFFFF", primaryContainer: "#FFD9E2", onPrimaryContainer: "#3E001D",
                secondary: "#74565F", onSecondary: "#FFFFFF", secondaryContainer: "#FED9E2", onSecondaryContainer: "#2B151C",
                tertiary: "#7C5635", onTertiary: "#FFFFFF", tertiaryContainer: "#FFDCC2", onTertiaryContainer: "#2E1500",
                error: "#BA1A1A", onError: "#FFFFFF", errorContainer: "#FFDAD6", onErrorContainer: "#410002",
                surface: "#FFF8F8", onSurface: "#201A1C", surfaceVariant: "#F2DDE1", onSurfaceVariant: "#514347",
                surfaceDim: "#E3D7D9", surfaceBright: "#FFF8F8",
                lowest: "#FFFFFF", low: "#FDF1F3", container: "#F7EBED", high: "#F1E5E7", highest: "#EBE0E1",
                outline: "#837377", outlineVariant: "#D5C2C6",
                invSurface: "#352F31", invOnSurface: "#FAEEF0", invPrimary: "#FFB1C8"),

            ("pixel-sand", true) => Build(
                seed: "#7D5700", isDark: true,
                primary: "#F2BF48", onPrimary: "#422C00", primaryContainer: "#5E4100", onPrimaryContainer: "#FFDEA0",
                secondary: "#DAC4A0", onSecondary: "#3C2F16", secondaryContainer: "#54452A", onSecondaryContainer: "#F7DFBB",
                tertiary: "#AACF9F", onTertiary: "#173714", tertiaryContainer: "#2D4E28", onTertiaryContainer: "#C6ECB9",
                error: "#FFB4AB", onError: "#690005", errorContainer: "#93000A", onErrorContainer: "#FFDAD6",
                surface: "#16130E", onSurface: "#EAE1D9", surfaceVariant: "#4E4639", onSurfaceVariant: "#D1C5B4",
                surfaceDim: "#16130E", surfaceBright: "#3D3831",
                lowest: "#110E09", low: "#1F1B15", container: "#231F19", high: "#2E2922", highest: "#39342D",
                outline: "#9A8F80", outlineVariant: "#4E4639",
                invSurface: "#EAE1D9", invOnSurface: "#34302A", invPrimary: "#7D5700"),

            ("pixel-sand", false) => Build(
                seed: "#7D5700", isDark: false,
                primary: "#7D5700", onPrimary: "#FFFFFF", primaryContainer: "#FFDEA0", onPrimaryContainer: "#271900",
                secondary: "#6D5C3F", onSecondary: "#FFFFFF", secondaryContainer: "#F7DFBB", onSecondaryContainer: "#251A04",
                tertiary: "#45663E", onTertiary: "#FFFFFF", tertiaryContainer: "#C6ECB9", onTertiaryContainer: "#022103",
                error: "#BA1A1A", onError: "#FFFFFF", errorContainer: "#FFDAD6", onErrorContainer: "#410002",
                surface: "#FFF8F2", onSurface: "#1F1B15", surfaceVariant: "#EEE1CF", onSurfaceVariant: "#4E4639",
                surfaceDim: "#E1D8CE", surfaceBright: "#FFF8F2",
                lowest: "#FFFFFF", low: "#FCF2E8", container: "#F6ECE2", high: "#F0E6DC", highest: "#EAE1D9",
                outline: "#807667", outlineVariant: "#D1C5B4",
                invSurface: "#34302A", invOnSurface: "#F9EFE6", invPrimary: "#F2BF48"),

            ("pixel-lagoon", true) => Build(
                seed: "#006874", isDark: true,
                primary: "#82D3E0", onPrimary: "#00363D", primaryContainer: "#004F58", onPrimaryContainer: "#9EEFFD",
                secondary: "#B1CBD0", onSecondary: "#1C3438", secondaryContainer: "#334B4F", onSecondaryContainer: "#CDE7EC",
                tertiary: "#B8C7EA", onTertiary: "#22304D", tertiaryContainer: "#384664", onTertiaryContainer: "#D8E2FF",
                error: "#FFB4AB", onError: "#690005", errorContainer: "#93000A", onErrorContainer: "#FFDAD6",
                surface: "#0E1415", onSurface: "#DEE3E5", surfaceVariant: "#3F484A", onSurfaceVariant: "#BFC8CA",
                surfaceDim: "#0E1415", surfaceBright: "#343A3B",
                lowest: "#090F10", low: "#171D1E", container: "#1B2122", high: "#252B2C", highest: "#303637",
                outline: "#899294", outlineVariant: "#3F484A",
                invSurface: "#DEE3E5", invOnSurface: "#2B3133", invPrimary: "#006874"),

            ("pixel-lagoon", false) => Build(
                seed: "#006874", isDark: false,
                primary: "#006874", onPrimary: "#FFFFFF", primaryContainer: "#9EEFFD", onPrimaryContainer: "#001F24",
                secondary: "#4A6267", onSecondary: "#FFFFFF", secondaryContainer: "#CDE7EC", onSecondaryContainer: "#051F23",
                tertiary: "#505E7D", onTertiary: "#FFFFFF", tertiaryContainer: "#D8E2FF", onTertiaryContainer: "#0B1B36",
                error: "#BA1A1A", onError: "#FFFFFF", errorContainer: "#FFDAD6", onErrorContainer: "#410002",
                surface: "#F5FAFB", onSurface: "#171D1E", surfaceVariant: "#DBE4E6", onSurfaceVariant: "#3F484A",
                surfaceDim: "#D6DBDC", surfaceBright: "#F5FAFB",
                lowest: "#FFFFFF", low: "#EFF5F6", container: "#E9EFF0", high: "#E3E9EA", highest: "#DEE3E5",
                outline: "#6F797A", outlineVariant: "#BFC8CA",
                invSurface: "#2B3133", invOnSurface: "#ECF2F3", invPrimary: "#82D3E0"),

            ("pixel-sakura", _) => FromSeed(C("#D81B60"), isDark, contrast, variant),
            ("pixel-amber", _) => FromSeed(C("#C25700"), isDark, contrast, variant),
            ("pixel-emerald", _) => FromSeed(C("#006E4B"), isDark, contrast, variant),
            ("pixel-indigo", _) => FromSeed(C("#3B5BA9"), isDark, contrast, variant),
            ("pixel-mint", _) => FromSeed(C("#006B5E"), isDark, contrast, variant),
            ("pixel-slate", _) => FromSeed(C("#4A6278"), isDark, contrast, variant),

            _ => FromSeed(C("#0B57D0"), isDark, contrast, variant)
        };
    }

    private static M3ColorPalette Build(
        string seed, bool isDark,
        string primary, string onPrimary, string primaryContainer, string onPrimaryContainer,
        string secondary, string onSecondary, string secondaryContainer, string onSecondaryContainer,
        string tertiary, string onTertiary, string tertiaryContainer, string onTertiaryContainer,
        string error, string onError, string errorContainer, string onErrorContainer,
        string surface, string onSurface, string surfaceVariant, string onSurfaceVariant,
        string surfaceDim, string surfaceBright,
        string lowest, string low, string container, string high, string highest,
        string outline, string outlineVariant,
        string invSurface, string invOnSurface, string invPrimary)
    {
        var p = C(primary);
        var pCont = C(primaryContainer);
        var s = C(secondary);
        var sCont = C(secondaryContainer);
        var t = C(tertiary);
        var tCont = C(tertiaryContainer);

        return new M3ColorPalette
        {
            Seed = C(seed),
            IsDark = isDark,
            Primary = p,
            OnPrimary = C(onPrimary),
            PrimaryContainer = pCont,
            OnPrimaryContainer = C(onPrimaryContainer),
            Secondary = s,
            OnSecondary = C(onSecondary),
            SecondaryContainer = sCont,
            OnSecondaryContainer = C(onSecondaryContainer),
            Tertiary = t,
            OnTertiary = C(onTertiary),
            TertiaryContainer = tCont,
            OnTertiaryContainer = C(onTertiaryContainer),
            Error = C(error),
            OnError = C(onError),
            ErrorContainer = C(errorContainer),
            OnErrorContainer = C(onErrorContainer),
            PrimaryFixed = isDark ? C(onPrimaryContainer) : pCont,
            PrimaryFixedDim = isDark ? p : C(invPrimary),
            OnPrimaryFixed = isDark ? C(onPrimary) : C(onPrimaryContainer),
            OnPrimaryFixedVariant = isDark ? pCont : p,
            SecondaryFixed = isDark ? C(onSecondaryContainer) : sCont,
            SecondaryFixedDim = s,
            OnSecondaryFixed = isDark ? C(onSecondary) : C(onSecondaryContainer),
            OnSecondaryFixedVariant = isDark ? sCont : s,
            TertiaryFixed = isDark ? C(onTertiaryContainer) : tCont,
            TertiaryFixedDim = t,
            OnTertiaryFixed = isDark ? C(onTertiary) : C(onTertiaryContainer),
            OnTertiaryFixedVariant = isDark ? tCont : t,
            Surface = C(surface),
            OnSurface = C(onSurface),
            SurfaceVariant = C(surfaceVariant),
            OnSurfaceVariant = C(onSurfaceVariant),
            SurfaceDim = C(surfaceDim),
            SurfaceBright = C(surfaceBright),
            SurfaceContainerLowest = C(lowest),
            SurfaceContainerLow = C(low),
            SurfaceContainer = C(container),
            SurfaceContainerHigh = C(high),
            SurfaceContainerHighest = C(highest),
            Outline = C(outline),
            OutlineVariant = C(outlineVariant),
            InverseSurface = C(invSurface),
            InverseOnSurface = C(invOnSurface),
            InversePrimary = C(invPrimary),
            Scrim = isDark ? Color.FromArgb(148, 0, 0, 0) : Color.FromArgb(115, 0, 0, 0),
            Shadow = Color.FromArgb(90, 0, 0, 0),
            StateHover = isDark ? Color.FromArgb(20, 255, 255, 255) : Color.FromArgb(20, 0, 0, 0),
            StateFocus = isDark ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(26, 0, 0, 0),
            StatePressed = isDark ? Color.FromArgb(31, 255, 255, 255) : Color.FromArgb(31, 0, 0, 0),
            StateDragged = isDark ? Color.FromArgb(41, 255, 255, 255) : Color.FromArgb(41, 0, 0, 0),
        };
    }

    public static M3ColorPalette FromSeed(
        Color seed,
        bool isDark,
        M3ContrastLevel contrast = M3ContrastLevel.Standard,
        M3SchemeVariant variant = M3SchemeVariant.TonalSpot)
    {
        RgbToOklch(seed, out _, out double seedC, out double seedH);
        double baseC = Math.Clamp(seedC < 0.04 ? 0.14 : seedC, 0.10, 0.21);

        double primaryC = variant switch
        {
            M3SchemeVariant.Vibrant => Math.Clamp(baseC * 1.25, 0.14, 0.25),
            M3SchemeVariant.Expressive => Math.Clamp(baseC * 1.12, 0.12, 0.23),
            M3SchemeVariant.Neutral => Math.Clamp(baseC * 0.35, 0.03, 0.07),
            M3SchemeVariant.Monochrome => 0.0,
            _ => baseC
        };

        double secondaryH = variant switch
        {
            M3SchemeVariant.Expressive => WrapDeg(seedH + 120.0),
            M3SchemeVariant.Vibrant => WrapDeg(seedH + 28.0),
            _ => WrapDeg(seedH + 10.0)
        };

        double secondaryC = variant switch
        {
            M3SchemeVariant.Monochrome => 0.0,
            M3SchemeVariant.Neutral => Math.Clamp(baseC * 0.22, 0.015, 0.04),
            M3SchemeVariant.Expressive => Math.Clamp(primaryC * 0.56, 0.055, 0.12),
            _ => Math.Clamp(primaryC * 0.36, 0.035, 0.075)
        };

        double tertiaryH = variant switch
        {
            M3SchemeVariant.Expressive => WrapDeg(seedH + 220.0),
            M3SchemeVariant.Vibrant => WrapDeg(seedH + 90.0),
            _ => WrapDeg(seedH + 60.0)
        };

        double tertiaryC = variant switch
        {
            M3SchemeVariant.Monochrome => 0.0,
            M3SchemeVariant.Neutral => Math.Clamp(baseC * 0.28, 0.02, 0.05),
            _ => Math.Clamp(primaryC * 0.62, 0.06, 0.14)
        };

        double neutralC = variant switch
        {
            M3SchemeVariant.Monochrome => 0.0,
            M3SchemeVariant.Expressive => Math.Clamp(primaryC * 0.052, 0.004, 0.010),
            _ => Math.Clamp(primaryC * 0.032, 0.002, 0.005)
        };
        double neutralVariantC = variant == M3SchemeVariant.Monochrome
            ? 0.0
            : Math.Clamp(primaryC * 0.075, 0.006, 0.014);

        const double errH = 26.0;
        const double errC = 0.19;

        double contrastShift = contrast switch
        {
            M3ContrastLevel.Medium => 0.055,
            M3ContrastLevel.High => 0.11,
            _ => 0.0
        };

        Color primaryFixed = OklchToRgb(0.90, primaryC * 0.58, seedH);
        Color primaryFixedDim = OklchToRgb(0.80, primaryC * 0.84, seedH);
        Color onPrimaryFixed = OklchToRgb(0.20, primaryC * 0.78, seedH);
        Color onPrimaryFixedVar = OklchToRgb(0.36, primaryC * 0.82, seedH);

        Color secondaryFixed = OklchToRgb(0.90, secondaryC * 0.85, secondaryH);
        Color secondaryFixedDim = OklchToRgb(0.81, secondaryC, secondaryH);
        Color onSecondaryFixed = OklchToRgb(0.21, secondaryC, secondaryH);
        Color onSecondaryFixedVar = OklchToRgb(0.36, secondaryC * 1.05, secondaryH);

        Color tertiaryFixed = OklchToRgb(0.90, tertiaryC * 0.62, tertiaryH);
        Color tertiaryFixedDim = OklchToRgb(0.81, tertiaryC * 0.86, tertiaryH);
        Color onTertiaryFixed = OklchToRgb(0.20, tertiaryC * 0.80, tertiaryH);
        Color onTertiaryFixedVar = OklchToRgb(0.35, tertiaryC * 0.86, tertiaryH);

        if (isDark)
        {
            return new M3ColorPalette
            {
                Seed = seed,
                IsDark = true,
                ContrastLevel = contrast,
                SchemeVariant = variant,
                Primary = OklchToRgb(Math.Min(0.94, 0.81 + contrastShift), primaryC * 0.84, seedH),
                OnPrimary = OklchToRgb(Math.Max(0.10, 0.25 - contrastShift * 1.1), primaryC * 0.72, seedH),
                PrimaryContainer = OklchToRgb(0.36 + contrastShift * 0.5, primaryC * 0.82, seedH),
                OnPrimaryContainer = OklchToRgb(Math.Min(0.98, 0.92 + contrastShift * 0.5), primaryC * 0.52, seedH),
                Secondary = OklchToRgb(Math.Min(0.94, 0.82 + contrastShift), secondaryC, secondaryH),
                OnSecondary = OklchToRgb(Math.Max(0.10, 0.26 - contrastShift), secondaryC, secondaryH),
                SecondaryContainer = OklchToRgb(0.34 + contrastShift * 0.4, secondaryC * 1.10, secondaryH),
                OnSecondaryContainer = OklchToRgb(Math.Min(0.98, 0.91 + contrastShift * 0.5), secondaryC * 0.80, secondaryH),
                Tertiary = OklchToRgb(Math.Min(0.95, 0.83 + contrastShift), tertiaryC * 0.86, tertiaryH),
                OnTertiary = OklchToRgb(Math.Max(0.10, 0.25 - contrastShift), tertiaryC * 0.72, tertiaryH),
                TertiaryContainer = OklchToRgb(0.35 + contrastShift * 0.4, tertiaryC * 0.86, tertiaryH),
                OnTertiaryContainer = OklchToRgb(Math.Min(0.98, 0.93 + contrastShift * 0.4), tertiaryC * 0.54, tertiaryH),
                Error = OklchToRgb(Math.Min(0.92, 0.80 + contrastShift * 0.8), errC * 0.75, errH),
                OnError = OklchToRgb(Math.Max(0.10, 0.24 - contrastShift), errC * 0.70, errH),
                ErrorContainer = OklchToRgb(0.34, errC * 0.85, errH),
                OnErrorContainer = OklchToRgb(0.93, errC * 0.45, errH),
                PrimaryFixed = primaryFixed,
                PrimaryFixedDim = primaryFixedDim,
                OnPrimaryFixed = onPrimaryFixed,
                OnPrimaryFixedVariant = onPrimaryFixedVar,
                SecondaryFixed = secondaryFixed,
                SecondaryFixedDim = secondaryFixedDim,
                OnSecondaryFixed = onSecondaryFixed,
                OnSecondaryFixedVariant = onSecondaryFixedVar,
                TertiaryFixed = tertiaryFixed,
                TertiaryFixedDim = tertiaryFixedDim,
                OnTertiaryFixed = onTertiaryFixed,
                OnTertiaryFixedVariant = onTertiaryFixedVar,
                Surface = OklchToRgb(Math.Max(0.12, 0.200 - contrastShift * 0.35), neutralC, seedH),
                OnSurface = OklchToRgb(Math.Min(0.99, 0.930 + contrastShift * 0.5), neutralC * 0.5, seedH),
                SurfaceVariant = OklchToRgb(0.340, neutralVariantC, seedH),
                OnSurfaceVariant = OklchToRgb(Math.Min(0.94, 0.785 + contrastShift * 0.9), neutralVariantC, seedH),
                SurfaceDim = OklchToRgb(0.175, neutralC, seedH),
                SurfaceBright = OklchToRgb(0.350, neutralC, seedH),
                SurfaceContainerLowest = OklchToRgb(0.165, neutralC, seedH),
                SurfaceContainerLow = OklchToRgb(0.228, neutralC, seedH),
                SurfaceContainer = OklchToRgb(0.260, neutralC * 1.1, seedH),
                SurfaceContainerHigh = OklchToRgb(0.302, neutralC * 1.15, seedH),
                SurfaceContainerHighest = OklchToRgb(0.344, neutralC * 1.2, seedH),
                Outline = OklchToRgb(Math.Min(0.84, 0.62 + contrastShift * 1.2), neutralVariantC, seedH),
                OutlineVariant = OklchToRgb(Math.Min(0.65, 0.395 + contrastShift), neutralVariantC, seedH),
                InverseSurface = OklchToRgb(0.91, neutralC * 0.6, seedH),
                InverseOnSurface = OklchToRgb(0.24, neutralC, seedH),
                InversePrimary = OklchToRgb(0.49, primaryC, seedH),
                Scrim = Color.FromArgb(148, 0, 0, 0),
                Shadow = Color.FromArgb(110, 0, 0, 0),
                StateHover = Color.FromArgb(20, 255, 255, 255),
                StateFocus = Color.FromArgb(26, 255, 255, 255),
                StatePressed = Color.FromArgb(31, 255, 255, 255),
                StateDragged = Color.FromArgb(41, 255, 255, 255),
            };
        }

        return new M3ColorPalette
        {
            Seed = seed,
            IsDark = false,
            ContrastLevel = contrast,
            SchemeVariant = variant,
            Primary = OklchToRgb(Math.Max(0.26, 0.48 - contrastShift * 1.2), primaryC, seedH),
            OnPrimary = Colors.White,
            PrimaryContainer = OklchToRgb(0.90 - contrastShift * 0.3, primaryC * 0.58, seedH),
            OnPrimaryContainer = OklchToRgb(Math.Max(0.12, 0.22 - contrastShift * 0.8), primaryC * 0.78, seedH),
            Secondary = OklchToRgb(Math.Max(0.27, 0.49 - contrastShift * 1.1), secondaryC, secondaryH),
            OnSecondary = Colors.White,
            SecondaryContainer = OklchToRgb(0.90 - contrastShift * 0.25, secondaryC * 0.85, secondaryH),
            OnSecondaryContainer = OklchToRgb(Math.Max(0.12, 0.23 - contrastShift * 0.8), secondaryC, secondaryH),
            Tertiary = OklchToRgb(Math.Max(0.27, 0.49 - contrastShift * 1.1), tertiaryC * 0.92, tertiaryH),
            OnTertiary = Colors.White,
            TertiaryContainer = OklchToRgb(0.90 - contrastShift * 0.25, tertiaryC * 0.62, tertiaryH),
            OnTertiaryContainer = OklchToRgb(Math.Max(0.12, 0.22 - contrastShift * 0.8), tertiaryC * 0.80, tertiaryH),
            Error = OklchToRgb(Math.Max(0.32, 0.51 - contrastShift), errC, errH),
            OnError = Colors.White,
            ErrorContainer = OklchToRgb(0.91, errC * 0.45, errH),
            OnErrorContainer = OklchToRgb(0.24, errC * 0.78, errH),
            PrimaryFixed = primaryFixed,
            PrimaryFixedDim = primaryFixedDim,
            OnPrimaryFixed = onPrimaryFixed,
            OnPrimaryFixedVariant = onPrimaryFixedVar,
            SecondaryFixed = secondaryFixed,
            SecondaryFixedDim = secondaryFixedDim,
            OnSecondaryFixed = onSecondaryFixed,
            OnSecondaryFixedVariant = onSecondaryFixedVar,
            TertiaryFixed = tertiaryFixed,
            TertiaryFixedDim = tertiaryFixedDim,
            OnTertiaryFixed = onTertiaryFixed,
            OnTertiaryFixedVariant = onTertiaryFixedVar,
            Surface = OklchToRgb(Math.Min(0.995, 0.985 + contrastShift * 0.08), neutralC * 0.5, seedH),
            OnSurface = OklchToRgb(Math.Max(0.08, 0.20 - contrastShift * 0.9), neutralC, seedH),
            SurfaceVariant = OklchToRgb(0.91, neutralVariantC, seedH),
            OnSurfaceVariant = OklchToRgb(Math.Max(0.22, 0.40 - contrastShift * 1.1), neutralVariantC, seedH),
            SurfaceDim = OklchToRgb(0.89, neutralC, seedH),
            SurfaceBright = Colors.White,
            SurfaceContainerLowest = Colors.White,
            SurfaceContainerLow = OklchToRgb(0.968, neutralC * 0.8, seedH),
            SurfaceContainer = OklchToRgb(0.948, neutralC * 0.95, seedH),
            SurfaceContainerHigh = OklchToRgb(0.926, neutralC * 1.05, seedH),
            SurfaceContainerHighest = OklchToRgb(0.902, neutralC * 1.15, seedH),
            Outline = OklchToRgb(Math.Max(0.32, 0.56 - contrastShift * 1.3), neutralVariantC, seedH),
            OutlineVariant = OklchToRgb(Math.Max(0.55, 0.82 - contrastShift * 1.2), neutralVariantC, seedH),
            InverseSurface = OklchToRgb(0.27, neutralC, seedH),
            InverseOnSurface = OklchToRgb(0.95, neutralC, seedH),
            InversePrimary = OklchToRgb(0.80, primaryC * 0.86, seedH),
            Scrim = Color.FromArgb(115, 0, 0, 0),
            Shadow = Color.FromArgb(65, 0, 0, 0),
            StateHover = Color.FromArgb(20, 0, 0, 0),
            StateFocus = Color.FromArgb(26, 0, 0, 0),
            StatePressed = Color.FromArgb(31, 0, 0, 0),
            StateDragged = Color.FromArgb(41, 0, 0, 0),
        };
    }

    public static double RelativeLuminance(Color c)
    {
        double r = SrgbToLinear(c.R / 255.0);
        double g = SrgbToLinear(c.G / 255.0);
        double b = SrgbToLinear(c.B / 255.0);
        return 0.2126 * r + 0.7152 * g + 0.0722 * b;
    }

    public static double ContrastRatio(Color a, Color b)
    {
        double l1 = RelativeLuminance(a);
        double l2 = RelativeLuminance(b);
        double light = Math.Max(l1, l2);
        double dark = Math.Min(l1, l2);
        return (light + 0.05) / (dark + 0.05);
    }

    private static double WrapDeg(double h)
    {
        double r = h % 360.0;
        return r < 0 ? r + 360.0 : r;
    }

    private static double SrgbToLinear(double v) =>
        v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);

    private static double LinearToSrgb(double v)
    {
        v = Math.Clamp(v, 0.0, 1.0);
        return v <= 0.0031308 ? 12.92 * v : 1.055 * Math.Pow(v, 1.0 / 2.4) - 0.055;
    }

    private static void RgbToOklch(Color color, out double l, out double c, out double hDeg)
    {
        double r = SrgbToLinear(color.R / 255.0);
        double g = SrgbToLinear(color.G / 255.0);
        double b = SrgbToLinear(color.B / 255.0);

        double l_ = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        double m_ = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        double s_ = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);

        l = 0.2104542553 * l_ + 0.7936177850 * m_ - 0.0040720468 * s_;
        double a = 1.9779984951 * l_ - 2.4285922050 * m_ + 0.4505937099 * s_;
        double bOk = 0.0259040371 * l_ + 0.7827717662 * m_ - 0.8086757660 * s_;

        c = Math.Sqrt(a * a + bOk * bOk);
        hDeg = WrapDeg(Math.Atan2(bOk, a) * (180.0 / Math.PI));
    }

    private static Color OklchToRgb(double l, double c, double hDeg)
    {
        double hRad = hDeg * (Math.PI / 180.0);
        double a = c * Math.Cos(hRad);
        double bOk = c * Math.Sin(hRad);

        double l_ = l + 0.3963377774 * a + 0.2158037573 * bOk;
        double m_ = l - 0.1055613458 * a - 0.0638541728 * bOk;
        double s_ = l - 0.0894841775 * a - 1.2914855480 * bOk;

        double l3 = l_ * l_ * l_;
        double m3 = m_ * m_ * m_;
        double s3 = s_ * s_ * s_;

        double rLin = +4.0767416621 * l3 - 3.3077115913 * m3 + 0.2309699292 * s3;
        double gLin = -1.2684380046 * l3 + 2.6097574011 * m3 - 0.3413193965 * s3;
        double bLin = -0.0041960863 * l3 - 0.7034186147 * m3 + 1.7076147010 * s3;

        byte r = (byte)Math.Round(LinearToSrgb(rLin) * 255.0);
        byte g = (byte)Math.Round(LinearToSrgb(gLin) * 255.0);
        byte b = (byte)Math.Round(LinearToSrgb(bLin) * 255.0);
        return Color.FromRgb(r, g, b);
    }
}
