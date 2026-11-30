using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class ActionsPage : UserControl
{
    public ActionsPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Actions",
            "All Material 3 & Expressive action triggers: 6 Button variants across XS–XL sizes, Button Groups, Toggleable Icon Buttons, Extended FABs, Split Buttons, Segmented Controls, and FAB Menu.");

        // 1. Common Buttons (6 variants + disabled)
        var variantsRow = new WrapPanel();
        (M3ButtonVariant Var, string Label, M3IconKind? Icon)[] btnDefs =
        [
            (M3ButtonVariant.Filled, "Filled", M3IconKind.Add),
            (M3ButtonVariant.Tonal, "Tonal", M3IconKind.Star),
            (M3ButtonVariant.Elevated, "Elevated", M3IconKind.Upload),
            (M3ButtonVariant.Outlined, "Outlined", M3IconKind.Edit),
            (M3ButtonVariant.Text, "Text Action", null),
            (M3ButtonVariant.Danger, "Danger", M3IconKind.Delete)
        ];
        foreach (var (v, lbl, icon) in btnDefs)
        {
            var b = new M3Button { Variant = v, Text = lbl, IconKind = icon, Margin = new Thickness(0, 0, 10, 10) };
            b.Click += (_, _) => DemoShellServices.ShowToast($"Clicked {lbl} button");
            variantsRow.Children.Add(b);
        }
        variantsRow.Children.Add(new M3Button { Variant = M3ButtonVariant.Filled, Text = "Disabled", IsEnabled = false, Margin = new Thickness(0, 0, 10, 10) });

        var sizesRow = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
        foreach (M3ButtonSize sz in new[] { M3ButtonSize.ExtraSmall, M3ButtonSize.Small, M3ButtonSize.Medium, M3ButtonSize.Large, M3ButtonSize.ExtraLarge })
        {
            var b = new M3Button { Variant = M3ButtonVariant.Tonal, Size = sz, Text = sz.ToString(), IconKind = M3IconKind.Sparkle, Margin = new Thickness(0, 0, 10, 10) };
            b.Click += (_, _) => DemoShellServices.ShowToast($"Size: {sz} (expressive spring corner morph)");
            sizesRow.Children.Add(b);
        }

        stack.Children.Add(DemoHelpers.SectionCard("Common Buttons (6 Variants & XS–XL Sizes)", "Press any button to feel the Expressive spring corner-radius morph and radial ripple.",
            new StackPanel { Spacing = 10, Children = { variantsRow, DemoHelpers.Caption("Expressive Size Scale (XS → XL)"), sizesRow } }));

        // 2. Expressive Button Groups
        var connectedSingle = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            ItemsSource =
            [
                new M3ButtonGroupItem("Day", M3IconKind.Calendar),
                new M3ButtonGroupItem("Week", M3IconKind.Clock),
                new M3ButtonGroupItem("Month", M3IconKind.Layers)
            ]
        };
        var standardMulti = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Standard,
            SelectionMode = M3SelectionMode.Multiple,
            Size = M3ButtonSize.Medium,
            ItemsSource =
            [
                new M3ButtonGroupItem("Bold", M3IconKind.FormatBold),
                new M3ButtonGroupItem("Italic", M3IconKind.FormatItalic),
                new M3ButtonGroupItem("Underline", M3IconKind.FormatUnderlined)
            ]
        };
        stack.Children.Add(DemoHelpers.SectionCard("Expressive Button Groups", "Connected (single-select) and Standard (multi-select) layouts with spring pill morphing.",
            new StackPanel { Spacing = 12, Children = { connectedSingle, standardMulti } }));

        // 3. Icon Buttons (4 variants + toggleable)
        var iconRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
        foreach (var v in new[] { M3IconButtonVariant.Standard, M3IconButtonVariant.Filled, M3IconButtonVariant.Tonal, M3IconButtonVariant.Outlined })
        {
            var staticBtn = new M3IconButton { Variant = v, IconKind = M3IconKind.Settings };
            staticBtn.Click += (_, _) => DemoShellServices.ShowToast($"{v} Icon Button");
            var toggleBtn = new M3IconButton { Variant = v, IconKind = M3IconKind.Favorite, IsToggleable = true, IsSelected = v == M3IconButtonVariant.Filled };
            iconRow.Children.Add(new StackPanel
            {
                Spacing = 6,
                HorizontalAlignment = HorizontalAlignment.Center,
                Children = { staticBtn, toggleBtn, DemoHelpers.Caption(v.ToString()) }
            });
        }
        stack.Children.Add(DemoHelpers.SectionCard("Icon Buttons (Static & Toggleable)", "Top row: standard triggers. Bottom row: toggleable Outlined ↔ Filled icons with corner morph.", iconRow));

        // 4. FABs & Extended FAB toggle
        var extFab = new M3Fab { FabSize = M3FabSize.Medium, ColorRole = M3FabColorRole.Tertiary, IconKind = M3IconKind.Navigation, Text = "Navigate", IsExtended = true };
        var extSwitch = new M3Switch { IsChecked = true, Label = "Extended FAB" };
        extSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                extFab.IsExtended = extSwitch.IsChecked;
        };
        var fabMenuToggle = new M3Button { Variant = M3ButtonVariant.Tonal, IconKind = M3IconKind.Widgets, Text = "Toggle Bottom-Right FAB Menu" };
        fabMenuToggle.Click += (_, _) =>
        {
            if (DemoShellServices.FabMenu is not null)
                DemoShellServices.FabMenu.IsOpen = !DemoShellServices.FabMenu.IsOpen;
        };

        var fabRow = new WrapPanel();
        fabRow.Children.Add(new M3Fab { FabSize = M3FabSize.Small, ColorRole = M3FabColorRole.Surface, IconKind = M3IconKind.Add, Margin = new Thickness(0, 0, 14, 10) });
        fabRow.Children.Add(new M3Fab { FabSize = M3FabSize.Medium, ColorRole = M3FabColorRole.Primary, IconKind = M3IconKind.Edit, Margin = new Thickness(0, 0, 14, 10) });
        fabRow.Children.Add(new M3Fab { FabSize = M3FabSize.Large, ColorRole = M3FabColorRole.Secondary, IconKind = M3IconKind.Sparkle, Margin = new Thickness(0, 0, 14, 10) });
        fabRow.Children.Add(new StackPanel { Spacing = 10, VerticalAlignment = VerticalAlignment.Center, Children = { extFab, extSwitch, fabMenuToggle } });

        stack.Children.Add(DemoHelpers.SectionCard("Floating Action Buttons & FAB Menu", "Small (40dp), Medium (56dp), Large (96dp), spring Extended FAB, plus M3 Expressive FAB Menu.", fabRow));

        // 5. Split Buttons & Segmented Controls
        var flyout = M3Menu.CreateFlyout([
            new M3MenuItemSpec("Launch Windowed", M3IconKind.Maximize, "Ctrl+W", () => DemoShellServices.ShowToast("Selected Windowed mode")),
            new M3MenuItemSpec("Launch Safe Mode", M3IconKind.Shield, "Ctrl+S", () => DemoShellServices.ShowToast("Selected Safe Mode")),
            new M3MenuItemSpec("Open Folder", M3IconKind.Folder, null, () => DemoShellServices.ShowToast("Opened Folder"), PrecededBySeparator: true)
        ]);

        var splitRow = new WrapPanel();
        foreach (var v in new[] { M3SplitButtonVariant.Filled, M3SplitButtonVariant.Tonal, M3SplitButtonVariant.Elevated, M3SplitButtonVariant.Outlined })
        {
            var sb = new M3SplitButton { Variant = v, Text = v.ToString(), IconKind = M3IconKind.Play, SecondaryFlyout = flyout, Margin = new Thickness(0, 0, 12, 10) };
            sb.PrimaryClick += (_, _) => DemoShellServices.ShowToast($"Split primary action ({v})");
            splitRow.Children.Add(sb);
        }

        var segOutlined = new M3SegmentedButton
        {
            SelectionMode = M3SelectionMode.Single,
            ItemsSource =
            [
                new M3ButtonGroupItem("Songs", M3IconKind.VolumeUp),
                new M3ButtonGroupItem("Albums", M3IconKind.Image),
                new M3ButtonGroupItem("Podcasts", M3IconKind.Mic)
            ]
        };
        var capsuleSegTabs = new M3SegmentedTabs { Labels = "Day, Week, Month, Year" };

        stack.Children.Add(DemoHelpers.SectionCard("Split Buttons & Segmented Controls", "M3 Split Buttons with 120Hz chevron rotation + M3 Outlined Segmented & Capsule SegmentedTabs.",
            new StackPanel { Spacing = 14, Children = { splitRow, segOutlined, DemoHelpers.Caption("Capsule SegmentedTabs (120Hz Spring Sliding Pill)"), capsuleSegTabs } }));

        Content = stack;
    }
}
