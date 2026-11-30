using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class NavigationPage : UserControl
{
    public NavigationPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Navigation",
            "Top App Bar (Center/Small/Medium/Large), Bottom App Bar, Expressive Docked & Floating Toolbars, Navigation Bar, Expandable Navigation Rail, Navigation Drawer, and Spring Tabs.");

        // 1. Top App Bar
        var topAppBar = new M3TopAppBar
        {
            Title = "Material 3 Showcase",
            Subtitle = "Interactive Top App Bar",
            Variant = M3TopAppBarVariant.Small,
            ActionsContent = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                Children =
                {
                    new M3IconButton { IconKind = M3IconKind.Search },
                    new M3IconButton { IconKind = M3IconKind.Favorite, IsToggleable = true },
                    new M3IconButton { IconKind = M3IconKind.MoreVert }
                }
            }
        };
        topAppBar.NavigationClick += (_, _) => DemoShellServices.ShowToast("TopAppBar navigation icon clicked");

        var topVariantGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            SelectedIndex = 1,
            ItemsSource =
            [
                new M3ButtonGroupItem("Center"),
                new M3ButtonGroupItem("Small"),
                new M3ButtonGroupItem("Medium"),
                new M3ButtonGroupItem("Large")
            ]
        };
        topVariantGroup.SelectionChanged += (_, _) => topAppBar.Variant = (M3TopAppBarVariant)topVariantGroup.SelectedIndex;

        var scrollToggle = new M3Switch { Label = "Scrolled Surface Tone" };
        scrollToggle.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty) topAppBar.IsScrolled = scrollToggle.IsChecked;
        };

        stack.Children.Add(DemoHelpers.SectionCard("Top App Bar", "Switch between Center-Aligned, Small, Medium, and Large configurations.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Children = { topVariantGroup, scrollToggle } },
                    new Border { CornerRadius = new CornerRadius(12), ClipToBounds = true, BorderThickness = new Thickness(1), Child = topAppBar }
                }
            }));

        // 2. Bottom App Bar & Expressive Toolbars
        var bottomAppBar = new M3BottomAppBar
        {
            ActionsContent = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                Children =
                {
                    new M3IconButton { IconKind = M3IconKind.Check },
                    new M3IconButton { IconKind = M3IconKind.Edit },
                    new M3IconButton { IconKind = M3IconKind.Mic },
                    new M3IconButton { IconKind = M3IconKind.Image }
                }
            },
            FabContent = new M3Fab { FabSize = M3FabSize.Medium, IconKind = M3IconKind.Add }
        };

        var floatingToolbar = new M3Toolbar
        {
            Variant = M3ToolbarVariant.Floating,
            ColorStyle = M3ToolbarColorStyle.Standard,
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                Children =
                {
                    new M3IconButton { IconKind = M3IconKind.Undo },
                    new M3IconButton { IconKind = M3IconKind.Redo },
                    new M3IconButton { IconKind = M3IconKind.FormatBold, IsToggleable = true },
                    new M3IconButton { IconKind = M3IconKind.FormatItalic, IsToggleable = true },
                    new M3IconButton { IconKind = M3IconKind.AttachFile }
                }
            },
            FabContent = new M3Fab { FabSize = M3FabSize.Small, ColorRole = M3FabColorRole.Tertiary, IconKind = M3IconKind.Send }
        };

        var vibrantToolbar = new M3Toolbar
        {
            Variant = M3ToolbarVariant.Floating,
            ColorStyle = M3ToolbarColorStyle.Vibrant,
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 4,
                Children =
                {
                    new M3IconButton { IconKind = M3IconKind.SkipPrevious },
                    new M3IconButton { IconKind = M3IconKind.Play, Variant = M3IconButtonVariant.Filled, IsToggleable = true },
                    new M3IconButton { IconKind = M3IconKind.SkipNext },
                    new M3IconButton { IconKind = M3IconKind.VolumeUp }
                }
            }
        };

        stack.Children.Add(DemoHelpers.SectionCard("Bottom App Bar & Expressive Toolbars", "Bottom App Bar with docked FAB + M3 Expressive Floating Toolbars (Standard & Vibrant).",
            new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    new Border { CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = bottomAppBar },
                    new WrapPanel { Children = { floatingToolbar, new Border { Width = 16 }, vibrantToolbar } }
                }
            }));

        // 3. Navigation Bar & Tabs
        var navBar = new M3NavigationBar
        {
            ItemsSource =
            [
                new M3NavigationItem("Home", M3IconKind.Home),
                new M3NavigationItem("Explore", M3IconKind.Explore, badgeCount: 3),
                new M3NavigationItem("Saved", M3IconKind.Bookmark, badgeCount: null) { ShowBadgeDot = true },
                new M3NavigationItem("Profile", M3IconKind.Person)
            ]
        };
        var labelModeGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("Always"),
                new M3ButtonGroupItem("Only Selected"),
                new M3ButtonGroupItem("Never")
            ]
        };
        labelModeGroup.SelectionChanged += (_, _) => navBar.LabelBehavior = (M3NavigationLabelBehavior)labelModeGroup.SelectedIndex;

        var primaryTabs = new M3TabBar
        {
            Variant = M3TabVariant.Primary,
            ItemsSource =
            [
                new M3TabItem("Flights", M3IconKind.Globe, 2),
                new M3TabItem("Trips", M3IconKind.Explore),
                new M3TabItem("Saved", M3IconKind.Favorite)
            ]
        };
        var secondaryTabs = new M3TabBar
        {
            Variant = M3TabVariant.Secondary,
            ItemsSource =
            [
                new M3TabItem("Overview"),
                new M3TabItem("Specifications"),
                new M3TabItem("Reviews")
            ]
        };

        stack.Children.Add(DemoHelpers.SectionCard("Navigation Bar & Spring Tabs", "120Hz spring pill expansion on NavigationBar and sliding indicator bar on Primary/Secondary Tabs.",
            new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    labelModeGroup,
                    new Border { CornerRadius = new CornerRadius(14), ClipToBounds = true, Child = navBar },
                    primaryTabs,
                    secondaryTabs
                }
            }));

        // 4. Embedded Navigation Rail & Navigation Drawer
        var inlineRail = new M3NavigationRail
        {
            Height = 360,
            BrandTitle = "Inline Rail",
            BrandBadge = "M3",
            FabIcon = M3IconKind.Sparkle,
            FabText = "Action",
            ItemsSource =
            [
                new M3NavigationItem("Inbox", M3IconKind.Inbox, 12),
                new M3NavigationItem("Starred", M3IconKind.Star),
                new M3NavigationItem("Archive", M3IconKind.Archive),
                new M3NavigationItem("Settings", M3IconKind.Settings)
            ]
        };

        var inlineDrawer = new M3NavigationDrawer
        {
            Height = 360,
            Header = "Mail & Folders",
            ItemsSource =
            [
                new M3NavigationItem("Inbox", M3IconKind.Inbox, 24) { SectionHeader = "PRIMARY" },
                new M3NavigationItem("Sent", M3IconKind.Send),
                new M3NavigationItem("Archive", M3IconKind.Archive),
                new M3NavigationItem("Security", M3IconKind.Shield) { PrecededByDivider = true, SectionHeader = "SYSTEM" },
                new M3NavigationItem("Preferences", M3IconKind.Settings)
            ]
        };

        stack.Children.Add(DemoHelpers.SectionCard("Navigation Rail & Navigation Drawer", "Click the top menu toggle on the inline Rail to preview the 84dp ↔ 256dp spring expansion.",
            new WrapPanel
            {
                Children =
                {
                    new Border { CornerRadius = new CornerRadius(16), ClipToBounds = true, Margin = new Thickness(0, 0, 16, 12), Child = inlineRail },
                    new Border { CornerRadius = new CornerRadius(16), ClipToBounds = true, Margin = new Thickness(0, 0, 0, 12), Child = inlineDrawer }
                }
            }));

        Content = stack;
    }
}
