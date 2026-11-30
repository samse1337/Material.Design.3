using System;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Styling;

namespace MaterialDesign3.Theming;

/// <summary>
/// Drop-in Avalonia Styles bundle that installs all Material Design 3 tokens, icons,
/// control styles, and initializes <see cref="M3ThemeManager"/>.
/// </summary>
public class MaterialTheme : Styles
{
    private Color _seedColor = Color.Parse("#6750A4");
    private M3ThemeMode _themeMode = M3ThemeMode.Dark;
    private M3MotionScheme _motionScheme = M3MotionScheme.Expressive;
    private M3ContrastLevel _contrastLevel = M3ContrastLevel.Standard;
    private M3SchemeVariant _schemeVariant = M3SchemeVariant.TonalSpot;
    private string? _presetId;

    public Color SeedColor
    {
        get => _seedColor;
        set
        {
            _seedColor = value;
            _presetId = null;
            M3ThemeManager.Instance.SetCustomSeed($"#{value.R:X2}{value.G:X2}{value.B:X2}");
        }
    }

    public string? PresetId
    {
        get => _presetId;
        set
        {
            _presetId = value;
            if (!string.IsNullOrWhiteSpace(value))
                M3ThemeManager.Instance.ApplyPreset(value, _themeMode);
        }
    }

    public M3ThemeMode ThemeMode
    {
        get => _themeMode;
        set
        {
            _themeMode = value;
            M3ThemeManager.Instance.SetThemeMode(value);
        }
    }

    public M3MotionScheme MotionScheme
    {
        get => _motionScheme;
        set
        {
            _motionScheme = value;
            M3ThemeManager.Instance.SetMotionScheme(value);
        }
    }

    public M3ContrastLevel ContrastLevel
    {
        get => _contrastLevel;
        set
        {
            _contrastLevel = value;
            M3ThemeManager.Instance.SetContrastLevel(value);
        }
    }

    public M3SchemeVariant SchemeVariant
    {
        get => _schemeVariant;
        set
        {
            _schemeVariant = value;
            M3ThemeManager.Instance.SetSchemeVariant(value);
        }
    }

    public MaterialTheme()
    {
        var baseUri = new Uri("avares://Material.Design.3/Styles/");
        Add(new StyleInclude(baseUri) { Source = new Uri("avares://Material.Design.3/Styles/M3Tokens.axaml") });
        Add(new StyleInclude(baseUri) { Source = new Uri("avares://Material.Design.3/Styles/M3Icons.axaml") });
        Add(new StyleInclude(baseUri) { Source = new Uri("avares://Material.Design.3/Styles/M3Controls.axaml") });

        M3ThemeManager.Instance.SetMotionScheme(_motionScheme);
        if (!string.IsNullOrWhiteSpace(_presetId))
            M3ThemeManager.Instance.ApplyPreset(_presetId, _themeMode);
        else
            M3ThemeManager.Instance.Apply();
    }
}
