using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Controls;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Demo.Views;

public sealed class OverviewPage : UserControl
{
    private readonly WrapPanel _paletteGrid;
    private readonly List<(string Name, Border Swatch, TextBlock HexLabel, Func<M3ColorPalette, Color> Selector)> _swatchEntries = [];
    private readonly M3TextField _customHexField;
    private readonly M3ButtonGroup _themeModeGroup;
    private readonly M3ButtonGroup _motionGroup;
    private readonly M3ButtonGroup _contrastGroup;
    private readonly M3ButtonGroup _variantGroup;

    public OverviewPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Material Design 3 & Expressive Studio",
            "Live dynamic OKLCH color theming, 12 curated Pixel & Google seed schemes, contrast & scheme variants, 15-step typography scale, and elevation surfaces.");

        _customHexField = new M3TextField
        {
            Label = "Custom Seed Hex",
            PlaceholderText = "#6750A4",
            Text = M3ThemeManager.Instance.CustomSeedHex,
            LeadingIcon = M3IconKind.Palette,
            Width = 210
        };

        // 1. Live Theme Studio
        var presetsWrap = new WrapPanel { Margin = new Thickness(0, 4) };
        foreach (var preset in M3ThemeManager.Presets)
        {
            var p = preset;
            var dot = new Border
            {
                Width = 18,
                Height = 18,
                CornerRadius = new CornerRadius(9),
                Background = new SolidColorBrush(p.SeedColor),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(90, 255, 255, 255))
            };
            var lbl = new TextBlock { Text = p.Name, FontSize = 12.5, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center };
            lbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

            var chip = new Border
            {
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(10, 6),
                Margin = new Thickness(0, 0, 8, 8),
                BorderThickness = new Thickness(1),
                Cursor = new Cursor(StandardCursorType.Hand),
                Child = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { dot, lbl } }
            };
            chip.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
            chip.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
            chip.PointerPressed += (_, _) =>
            {
                M3ThemeManager.Instance.SetPreset(p);
                _customHexField.Text = p.Hex;
                DemoShellServices.ShowToast($"Theme switched to {p.Name} ({p.Hex})");
            };
            presetsWrap.Children.Add(chip);
        }
        var applyHexBtn = new M3Button
        {
            Variant = M3ButtonVariant.Filled,
            Size = M3ButtonSize.Small,
            IconKind = M3IconKind.Check,
            Text = "Apply Seed"
        };
        applyHexBtn.Click += (_, _) =>
        {
            string normalized = M3ThemeManager.NormalizeHex(_customHexField.Text);
            _customHexField.Text = normalized;
            M3ThemeManager.Instance.SetCustomSeed(normalized);
            DemoShellServices.ShowToast($"Generated OKLCH palette from {normalized}");
        };

        var customRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _customHexField, applyHexBtn }
        };

        _themeModeGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            ItemsSource =
            [
                new M3ButtonGroupItem("Dark", M3IconKind.DarkMode),
                new M3ButtonGroupItem("Light", M3IconKind.LightMode)
            ],
            SelectedIndex = M3ThemeManager.Instance.IsCurrentlyDark ? 0 : 1
        };
        _themeModeGroup.SelectionChanged += (_, _) =>
            M3ThemeManager.Instance.SetThemeMode(_themeModeGroup.SelectedIndex == 0 ? M3ThemeMode.Dark : M3ThemeMode.Light);

        _motionGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            ItemsSource =
            [
                new M3ButtonGroupItem("Expressive Springs", M3IconKind.Sparkle),
                new M3ButtonGroupItem("Standard Motion", M3IconKind.Animation)
            ],
            SelectedIndex = M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive ? 0 : 1
        };
        _motionGroup.SelectionChanged += (_, _) =>
            M3ThemeManager.Instance.SetMotionScheme(_motionGroup.SelectedIndex == 0 ? M3MotionScheme.Expressive : M3MotionScheme.Standard);

        _contrastGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("Standard"),
                new M3ButtonGroupItem("Medium"),
                new M3ButtonGroupItem("High")
            ],
            SelectedIndex = (int)M3ThemeManager.Instance.ContrastLevel
        };
        _contrastGroup.SelectionChanged += (_, _) =>
            M3ThemeManager.Instance.SetContrastLevel((M3ContrastLevel)_contrastGroup.SelectedIndex);

        _variantGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("TonalSpot"),
                new M3ButtonGroupItem("Expressive"),
                new M3ButtonGroupItem("Vibrant"),
                new M3ButtonGroupItem("Neutral"),
                new M3ButtonGroupItem("Monochrome")
            ],
            SelectedIndex = (int)M3ThemeManager.Instance.SchemeVariant
        };
        _variantGroup.SelectionChanged += (_, _) =>
            M3ThemeManager.Instance.SetSchemeVariant((M3SchemeVariant)_variantGroup.SelectedIndex);

        var studioBody = new StackPanel
        {
            Spacing = 14,
            Children =
            {
                DemoHelpers.Caption("Curated Google & Pixel Seed Presets"),
                presetsWrap,
                customRow,
                new M3Divider { Margin = new Thickness(0, 4) },
                new WrapPanel
                {
                    Children =
                    {
                        new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 20, 10), Children = { DemoHelpers.Caption("Theme Mode"), _themeModeGroup } },
                        new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 20, 10), Children = { DemoHelpers.Caption("Motion Physics Scheme"), _motionGroup } },
                        new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 20, 10), Children = { DemoHelpers.Caption("Contrast Level"), _contrastGroup } },
                        new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 0, 10), Children = { DemoHelpers.Caption("Scheme Variant"), _variantGroup } }
                    }
                }
            }
        };
        stack.Children.Add(DemoHelpers.SectionCard("Live Theme Studio", "Every control in the library updates instantaneously via M3ThemeManager.", studioBody, M3CardVariant.Elevated));

        // 2. Color Roles Board
        _paletteGrid = new WrapPanel();
        BuildColorSwatches();
        stack.Children.Add(DemoHelpers.SectionCard("Material 3 Color Roles & Tokens", "Full tonal hierarchy including Accent, Fixed, Container Surfaces, and Inverse roles.", _paletteGrid));

        // 3. 15-Step Typography Scale
        var typeStack = new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock { Text = "Display Large — 57sp", Classes = { "m3-display-l" } },
                new TextBlock { Text = "Display Medium — 45sp", Classes = { "m3-display-m" } },
                new TextBlock { Text = "Display Small — 36sp", Classes = { "m3-display-s" } },
                new M3Divider(),
                new TextBlock { Text = "Headline Large — 32sp", Classes = { "m3-headline-l" } },
                new TextBlock { Text = "Headline Medium — 28sp", Classes = { "m3-headline-m" } },
                new TextBlock { Text = "Headline Small — 24sp", Classes = { "m3-headline-s" } },
                new M3Divider(),
                new TextBlock { Text = "Title Large — 22sp", Classes = { "m3-title-l" } },
                new TextBlock { Text = "Title Medium — 16sp", Classes = { "m3-title-m" } },
                new TextBlock { Text = "Title Small — 14sp", Classes = { "m3-title-s" } },
                new M3Divider(),
                new TextBlock { Text = "Body Large — 16sp Roboto supporting clear readability across desktop densities.", Classes = { "m3-body-l" }, TextWrapping = TextWrapping.Wrap },
                new TextBlock { Text = "Body Medium — 14sp standard UI copy and descriptions.", Classes = { "m3-body-m" } },
                new TextBlock { Text = "Body Small — 12sp secondary captions and helper notes.", Classes = { "m3-body-s" } },
                new TextBlock { Text = "Label Large (14sp) · Label Medium (12sp) · Label Small (11sp)", Classes = { "m3-label-l" } }
            }
        };
        stack.Children.Add(DemoHelpers.SectionCard("Typography Scale (15 Steps)", "Bundled Roboto typeface tokens from Display Large to Label Small.", typeStack, M3CardVariant.Outlined));

        // 4. Elevation & Surface Tones
        var elevWrap = new WrapPanel();
        (string Title, string Key, string Shadow)[] levels =
        [
            ("Level 0\nSurface", "M3Surface", "0 0 0 0 #00000000"),
            ("Level 1\nContainerLow", "M3SurfaceContainerLow", "0 1 3 0 #28000000"),
            ("Level 2\nContainer", "M3SurfaceContainer", "0 3 8 0 #30000000"),
            ("Level 3\nContainerHigh", "M3SurfaceContainerHigh", "0 6 14 0 #38000000"),
            ("Level 4\nContainerHighest", "M3SurfaceContainerHighest", "0 8 20 0 #42000000"),
            ("Level 5\nInverseSurface", "M3InverseSurface", "0 12 28 0 #4C000000")
        ];
        foreach (var lvl in levels)
        {
            string fgKey = lvl.Key == "M3InverseSurface" ? "M3InverseOnSurface" : "M3OnSurface";
            var txt = new TextBlock
            {
                Text = lvl.Title,
                FontSize = 12.5,
                FontWeight = FontWeight.Medium,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            txt.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable(fgKey));

            var box = new Border
            {
                Width = 136,
                Height = 86,
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(0, 0, 12, 12),
                BorderThickness = new Thickness(1),
                BoxShadow = BoxShadows.Parse(lvl.Shadow),
                Child = txt
            };
            box.Bind(Border.BackgroundProperty, this.GetResourceObservable(lvl.Key));
            box.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
            elevWrap.Children.Add(box);
        }
        stack.Children.Add(DemoHelpers.SectionCard("Surface Containers & Elevation", "Material 3 uses tonal surface steps combined with ambient elevation shadows.", elevWrap));

        Content = stack;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        M3ThemeManager.Instance.ThemeChanged += RefreshSwatches;
        RefreshSwatches();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        M3ThemeManager.Instance.ThemeChanged -= RefreshSwatches;
        base.OnDetachedFromVisualTree(e);
    }

    private void BuildColorSwatches()
    {
        (string Name, Func<M3ColorPalette, Color> Sel)[] defs =
        [
            ("Primary", p => p.Primary),
            ("OnPrimary", p => p.OnPrimary),
            ("PrimaryContainer", p => p.PrimaryContainer),
            ("OnPrimaryContainer", p => p.OnPrimaryContainer),
            ("Secondary", p => p.Secondary),
            ("OnSecondary", p => p.OnSecondary),
            ("SecondaryContainer", p => p.SecondaryContainer),
            ("OnSecondaryContainer", p => p.OnSecondaryContainer),
            ("Tertiary", p => p.Tertiary),
            ("OnTertiary", p => p.OnTertiary),
            ("TertiaryContainer", p => p.TertiaryContainer),
            ("OnTertiaryContainer", p => p.OnTertiaryContainer),
            ("Error", p => p.Error),
            ("ErrorContainer", p => p.ErrorContainer),
            ("PrimaryFixed", p => p.PrimaryFixed),
            ("SecondaryFixed", p => p.SecondaryFixed),
            ("TertiaryFixed", p => p.TertiaryFixed),
            ("Surface", p => p.Surface),
            ("SurfaceContainerLow", p => p.SurfaceContainerLow),
            ("SurfaceContainer", p => p.SurfaceContainer),
            ("SurfaceContainerHigh", p => p.SurfaceContainerHigh),
            ("SurfaceContainerHighest", p => p.SurfaceContainerHighest),
            ("Outline", p => p.Outline),
            ("InverseSurface", p => p.InverseSurface),
        ];

        foreach (var (name, sel) in defs)
        {
            var swatch = new Border
            {
                Height = 42,
                CornerRadius = new CornerRadius(10, 10, 0, 0)
            };
            var nameLbl = new TextBlock { Text = name, FontSize = 11.5, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            nameLbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));
            var hexLbl = new TextBlock { FontSize = 10.5, Opacity = 0.78 };
            hexLbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

            var card = new Border
            {
                Width = 152,
                Margin = new Thickness(0, 0, 10, 10),
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Child = new StackPanel
                {
                    Children =
                    {
                        swatch,
                        new StackPanel { Margin = new Thickness(10, 6), Spacing = 2, Children = { nameLbl, hexLbl } }
                    }
                }
            };
            card.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));
            card.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
            _swatchEntries.Add((name, swatch, hexLbl, sel));
            _paletteGrid.Children.Add(card);
        }
    }

    private void RefreshSwatches()
    {
        var pal = M3ThemeManager.Instance.CurrentPalette;
        foreach (var (_, swatch, hex, sel) in _swatchEntries)
        {
            var c = sel(pal);
            swatch.Background = new SolidColorBrush(c);
            hex.Text = $"#{c.R:X2}{c.G:X2}{c.B:X2}";
        }
        _themeModeGroup.SelectedIndex = M3ThemeManager.Instance.IsCurrentlyDark ? 0 : 1;
        _motionGroup.SelectedIndex = M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive ? 0 : 1;
    }
}
