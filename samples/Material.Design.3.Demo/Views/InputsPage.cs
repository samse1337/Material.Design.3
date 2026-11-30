using Avalonia;
using Avalonia.Controls;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class InputsPage : UserControl
{
    public InputsPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Text Inputs & Search",
            "Filled & Outlined M3 TextFields with animated floating labels, prefix/suffix, character counters, validation errors, password reveal, plus SearchBar and expandable SearchView.");

        // 1. Outlined & Filled TextFields
        var outlinedBasic = new M3TextField
        {
            Variant = M3TextFieldVariant.Outlined,
            Label = "Project Name",
            PlaceholderText = "Material.Design.3",
            LeadingIcon = M3IconKind.Widgets,
            SupportingText = "Package identifier used for NuGet output"
        };

        var filledCurrency = new M3TextField
        {
            Variant = M3TextFieldVariant.Filled,
            Label = "Budget Allocation",
            PrefixText = "$",
            SuffixText = "USD",
            Text = "2400",
            MaxLength = 12,
            LeadingIcon = M3IconKind.Tune,
            SupportingText = "Includes character limit counter"
        };

        var passwordField = new M3TextField
        {
            Variant = M3TextFieldVariant.Outlined,
            Label = "API Secret Key",
            IsPassword = true,
            Text = "m3_expressive_secret",
            LeadingIcon = M3IconKind.Key,
            SupportingText = "Click trailing eye icon to reveal/mask"
        };

        var validatedField = new M3TextField
        {
            Variant = M3TextFieldVariant.Filled,
            Label = "Email Address",
            Text = "invalid-email",
            IsError = true,
            ErrorText = "Please enter a valid @domain.com email address",
            LeadingIcon = M3IconKind.Mail,
            TrailingIcon = M3IconKind.Error
        };
        var errSwitch = new M3Switch { IsChecked = true, Label = "Simulate Validation Error" };
        errSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                validatedField.IsError = errSwitch.IsChecked;
        };

        var multilineField = new M3TextField
        {
            Variant = M3TextFieldVariant.Outlined,
            Label = "Release Notes",
            PlaceholderText = "Write multi-line changelog details...",
            AcceptsReturn = true,
            MaxLength = 200
        };

        var nativeCombo = new ComboBox
        {
            Classes = { "m3-combo" },
            PlaceholderText = "Choose M3 ComboBox option",
            Width = 280,
            ItemsSource = new[] { "TonalSpot Scheme", "Expressive Springs", "Vibrant Accent", "Neutral Monochrome" },
            SelectedIndex = 0
        };

        var fieldsGrid = new StackPanel
        {
            Spacing = 14,
            MaxWidth = 640,
            Children =
            {
                outlinedBasic,
                filledCurrency,
                passwordField,
                validatedField,
                errSwitch,
                multilineField,
                DemoHelpers.Caption("M3 Styled ComboBox (120Hz Dropdown Animation)"),
                nativeCombo
            }
        };
        stack.Children.Add(DemoHelpers.SectionCard("Text Fields & Dropdown ComboBox", "Full M3 Filled and Outlined text field ergonomics with live counters and error feedback.", fieldsGrid));

        // 2. SearchBar & Expandable SearchView
        var searchBar = new M3SearchBar { PlaceholderText = "Press Enter to search..." };
        searchBar.Submitted += (_, q) => DemoShellServices.ShowToast($"Searched: \"{q}\"");

        var searchView = new M3SearchView
        {
            PlaceholderText = "Jump to any control or page (e.g., Carousel, Slider, Spring)...",
            Suggestions =
            [
                new M3SearchSuggestion("Theme Studio & Color Roles", "Overview — Page 1", M3IconKind.Palette, 0),
                new M3SearchSuggestion("Buttons, FAB Menu & SplitButton", "Actions — Page 2", M3IconKind.Bolt, 1),
                new M3SearchSuggestion("Wavy Progress & 7-Shape Loader", "Communication — Page 3", M3IconKind.Sparkle, 2),
                new M3SearchSuggestion("Expressive Carousel & Bottom Sheet", "Containment — Page 4", M3IconKind.Widgets, 3),
                new M3SearchSuggestion("Navigation Rail & Spring Tabs", "Navigation — Page 5", M3IconKind.Navigation, 4),
                new M3SearchSuggestion("Radial Clock TimePicker & DatePicker", "Selection — Page 6", M3IconKind.Clock, 5),
                new M3SearchSuggestion("36 Expressive Shapes & Motion Lab", "Motion Lab — Page 8", M3IconKind.Animation, 7),
                new M3SearchSuggestion("DataTable, Banner, Stepper & Extended", "Desktop & Extended — Page 9", M3IconKind.Layers, 8)
            ]
        };
        searchView.SuggestionSelected += (_, suggestion) =>
        {
            if (suggestion.Tag is int idx)
                DemoShellServices.NavigateToSection?.Invoke(idx);
            DemoShellServices.ShowToast($"Navigated to {suggestion.Title}");
        };

        stack.Children.Add(DemoHelpers.SectionCard("Search Bar & Expandable Search View", "Click the SearchView pill below to expand live filtering and navigate directly across gallery sections.",
            new StackPanel { Spacing = 14, MaxWidth = 640, Children = { searchBar, searchView } }));

        Content = stack;
    }
}
