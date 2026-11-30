using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Controls;
using MaterialDesign3.Demo.Views;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Demo;

public partial class MainWindow : Window
{
    private readonly List<Func<Control>> _pageFactories;
    private readonly Control?[] _cachedPages;
    private readonly string[] _sectionTitles =
    [
        "Theme & Foundations",
        "Actions",
        "Communication & Progress",
        "Containment & Overlays",
        "Navigation",
        "Selection & Pickers",
        "Text Inputs & Search",
        "Motion Physics & Shapes Lab",
        "Desktop & Extended"
    ];

    private int _currentIndex = -1;

    public MainWindow()
    {
        InitializeComponent();

        _pageFactories =
        [
            () => new OverviewPage(),
            () => new ActionsPage(),
            () => new CommunicationPage(),
            () => new ContainmentPage(),
            () => new Views.NavigationPage(),
            () => new SelectionPage(),
            () => new InputsPage(),
            () => new MotionLabPage(),
            () => new ExtendedPage()
        ];
        _cachedPages = new Control?[_pageFactories.Count];

        DemoShellServices.SnackbarHost = PART_SnackbarHost;
        DemoShellServices.DialogHost = PART_DialogHost;
        DemoShellServices.BottomSheet = PART_BottomSheet;
        DemoShellServices.SideSheet = PART_SideSheet;
        DemoShellServices.FabMenu = PART_FabMenu;
        DemoShellServices.NavigateToSection = SelectSection;

        PART_NavRail.ItemsSource =
        [
            new M3NavigationItem("Foundations", M3IconKind.Palette, shortLabel: "Theme"),
            new M3NavigationItem("Actions", M3IconKind.Bolt, shortLabel: "Actions"),
            new M3NavigationItem("Communication", M3IconKind.Notifications, badgeCount: 3, shortLabel: "Comms"),
            new M3NavigationItem("Containment", M3IconKind.Widgets, shortLabel: "Contain"),
            new M3NavigationItem("Navigation", M3IconKind.Navigation, shortLabel: "Nav"),
            new M3NavigationItem("Selection", M3IconKind.Sliders, shortLabel: "Select"),
            new M3NavigationItem("Inputs & Search", M3IconKind.TextFields, shortLabel: "Inputs"),
            new M3NavigationItem("Motion Lab", M3IconKind.Animation, shortLabel: "Motion"),
            new M3NavigationItem("Desktop & Extra", M3IconKind.Layers, badgeCount: 7, shortLabel: "Extra")
        ];

        PART_NavRail.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3NavigationRail.SelectedIndexProperty)
                SelectSection(PART_NavRail.SelectedIndex);
        };

        PART_NavRail.FabClick += (_, _) =>
        {
            var presets = M3ThemeManager.Presets;
            int idx = 0;
            for (int i = 0; i < presets.Count; i++)
            {
                if (presets[i].Id == M3ThemeManager.Instance.ActivePresetId)
                {
                    idx = (i + 1) % presets.Count;
                    break;
                }
            }
            var next = presets[idx];
            M3ThemeManager.Instance.SetPreset(next);
            DemoShellServices.ShowToast($"Theme: {next.Name} ({next.Hex})");
        };

        PART_TopBar.NavigationIcon = null;
        PART_TopBar.ActionsContent = BuildTopBarActions();

        PART_PageScroll.ScrollChanged += (_, _) =>
        {
            PART_TopBar.IsScrolled = PART_PageScroll.Offset.Y > 8;
        };

        PART_FabMenu.Items =
        [
            new M3FabMenuItem("Motion Lab", M3IconKind.Animation, OnClick: () => SelectSection(7)),
            new M3FabMenuItem("Open Bottom Sheet", M3IconKind.ArrowUp, OnClick: () =>
                DemoShellServices.OpenBottomSheet("Quick Actions Sheet", new TextBlock
                {
                    Text = "Triggered directly from M3FabMenu!",
                    Classes = { "m3-body-m" }
                })),
            new M3FabMenuItem("Toggle Light / Dark", M3IconKind.DarkMode, OnClick: () => M3ThemeManager.Instance.ToggleDarkLight()),
            new M3FabMenuItem("Show Snackbar", M3IconKind.Sparkle, OnClick: () => DemoShellServices.ShowToast("Hello from Material 3 Expressive!"))
        ];

        var darkToggleBtn = new M3IconButton
        {
            Variant = M3IconButtonVariant.Tonal,
            IconKind = M3IconKind.DarkMode
        };
        ToolTip.SetTip(darkToggleBtn, "Toggle Dark / Light Theme");
        darkToggleBtn.Click += (_, _) => M3ThemeManager.Instance.ToggleDarkLight();
        PART_NavRail.FooterContent = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Children = { darkToggleBtn }
        };

        SelectSection(0);
    }

    private Control BuildTopBarActions()
    {
        var darkLightBtn = new M3Button
        {
            Variant = M3ButtonVariant.Tonal,
            Size = M3ButtonSize.ExtraSmall,
            IconKind = M3IconKind.LightMode,
            Text = "Light / Dark"
        };
        darkLightBtn.Click += (_, _) => M3ThemeManager.Instance.ToggleDarkLight();

        var schemeBtn = new M3Button
        {
            Variant = M3ButtonVariant.Outlined,
            Size = M3ButtonSize.ExtraSmall,
            IconKind = M3IconKind.Sparkle,
            Text = "Expressive"
        };
        schemeBtn.Click += (_, _) =>
        {
            var next = M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive
                ? M3MotionScheme.Standard
                : M3MotionScheme.Expressive;
            M3ThemeManager.Instance.SetMotionScheme(next);
            schemeBtn.Text = next.ToString();
            DemoShellServices.ShowToast($"Motion Scheme: {next}");
        };

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0),
            Children = { schemeBtn, darkLightBtn }
        };
    }

    public void SelectSection(int index)
    {
        if (index < 0 || index >= _pageFactories.Count || index == _currentIndex)
            return;

        PART_PageTransition.IsForward = index > _currentIndex;
        _currentIndex = index;
        if (PART_NavRail.SelectedIndex != index)
            PART_NavRail.SelectedIndex = index;

        PART_TopBar.Title = _sectionTitles[index];
        _cachedPages[index] ??= _pageFactories[index]();
        PART_PageTransition.Content = _cachedPages[index];
        PART_PageScroll.Offset = new Vector(0, 0);
    }
}
