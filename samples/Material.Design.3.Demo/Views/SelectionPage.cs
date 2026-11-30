using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class SelectionPage : UserControl
{
    public SelectionPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Selection",
            "Tri-state Checkboxes, Assist/Filter/Input/Suggestion Chips, Radio Buttons, Expressive Sliders & RangeSlider, Switches, Menus, Interactive Calendar Date Picker, and Radial Clock Time Picker.");

        // 1. Checkboxes, Radio Buttons & Switches
        var parentCheck = new M3Checkbox { Label = "Select All Features", IsThreeState = true, IsChecked = null };
        var child1 = new M3Checkbox { Label = "Spring Physics Motion", IsChecked = true, Margin = new Thickness(20, 0, 0, 0) };
        var child2 = new M3Checkbox { Label = "Dynamic OKLCH Colors", IsChecked = false, Margin = new Thickness(20, 0, 0, 0) };
        var errCheck = new M3Checkbox { Label = "Error state checkbox", IsError = true, IsChecked = true };

        bool syncing = false;
        void SyncParent()
        {
            if (syncing) return;
            syncing = true;
            parentCheck.IsChecked = (child1.IsChecked == true && child2.IsChecked == true)
                ? true
                : (child1.IsChecked == false && child2.IsChecked == false ? false : null);
            syncing = false;
        }
        parentCheck.CheckedChanged += (_, val) =>
        {
            if (syncing || val is null) return;
            syncing = true;
            child1.IsChecked = val;
            child2.IsChecked = val;
            syncing = false;
        };
        child1.CheckedChanged += (_, _) => SyncParent();
        child2.CheckedChanged += (_, _) => SyncParent();

        var radios = new StackPanel
        {
            Spacing = 2,
            Children =
            {
                new M3RadioButton { GroupName = "sel_grp", Label = "High Refresh Rate (120Hz+)", IsChecked = true },
                new M3RadioButton { GroupName = "sel_grp", Label = "Balanced (60Hz)" },
                new M3RadioButton { GroupName = "sel_grp", Label = "Error Radio Example", IsError = true }
            }
        };

        var switches = new StackPanel
        {
            Spacing = 10,
            Children =
            {
                new M3Switch { IsChecked = true, ShowIcons = true, Label = "Switch with M3 icons" },
                new M3Switch { IsChecked = false, ShowIcons = false, Label = "Plain Expressive Switch" },
                new M3Switch { IsChecked = true, IsEnabled = false, Label = "Disabled Checked Switch" }
            }
        };

        stack.Children.Add(DemoHelpers.SectionCard("Checkboxes, Radio Buttons & Switches", "Tri-state parent/child linkage, spring radio dots, and morphing switch thumbs.",
            new WrapPanel
            {
                Children =
                {
                    new StackPanel { Spacing = 2, Margin = new Thickness(0, 0, 32, 12), Children = { parentCheck, child1, child2, errCheck } },
                    new StackPanel { Margin = new Thickness(0, 0, 32, 12), Children = { radios } },
                    switches
                }
            }));

        // 2. Chips & Menu
        var chipsWrap = new WrapPanel();
        var assist = new M3Chip { Variant = M3ChipVariant.Assist, Text = "Add to Calendar", LeadingIcon = M3IconKind.Calendar, IsElevated = true, Margin = new Thickness(0, 0, 8, 8) };
        assist.Click += (_, _) => DemoShellServices.ShowToast("Assist chip triggered");
        chipsWrap.Children.Add(assist);
        chipsWrap.Children.Add(new M3Chip { Variant = M3ChipVariant.Filter, Text = "Expressive", IsSelected = true, Margin = new Thickness(0, 0, 8, 8) });
        chipsWrap.Children.Add(new M3Chip { Variant = M3ChipVariant.Filter, Text = "Desktop Ready", IsSelected = false, Margin = new Thickness(0, 0, 8, 8) });

        var inputChip = new M3Chip { Variant = M3ChipVariant.Input, Text = "Samse1337", AvatarText = "S", ShowCloseButton = true, Margin = new Thickness(0, 0, 8, 8) };
        inputChip.CloseClicked += (_, _) => inputChip.IsVisible = false;
        chipsWrap.Children.Add(inputChip);
        chipsWrap.Children.Add(new M3Chip { Variant = M3ChipVariant.Suggestion, Text = "Try Motion Lab", LeadingIcon = M3IconKind.Sparkle, Margin = new Thickness(0, 0, 8, 8) });

        var menuBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.Small, Text = "Open M3 MenuFlyout", IconKind = M3IconKind.MoreVert };
        var menuFlyout = M3Menu.CreateFlyout([
            new M3MenuItemSpec("Undo", M3IconKind.Undo, "Ctrl+Z", () => DemoShellServices.ShowToast("Undo")),
            new M3MenuItemSpec("Copy", M3IconKind.Copy, "Ctrl+C", () => DemoShellServices.ShowToast("Copied")),
            new M3MenuItemSpec("Export As...", M3IconKind.Upload, null, null, PrecededBySeparator: true, Children:
            [
                new M3MenuItemSpec("AXAML Resource", M3IconKind.TextFields, null, () => DemoShellServices.ShowToast("Exported AXAML")),
                new M3MenuItemSpec("JSON Tokens", M3IconKind.Layers, null, () => DemoShellServices.ShowToast("Exported JSON"))
            ]),
            new M3MenuItemSpec("Delete", M3IconKind.Delete, "Del", () => DemoShellServices.ShowToast("Deleted"), PrecededBySeparator: true)
        ]);
        menuBtn.Click += (_, _) => menuFlyout.ShowAt(menuBtn);

        stack.Children.Add(DemoHelpers.SectionCard("Chips & Menus", "Assist, Filter, Input (closable), Suggestion chips + M3 MenuFlyout with icons, shortcuts & nested submenu.",
            new StackPanel { Spacing = 12, Children = { chipsWrap, menuBtn } }));

        // 3. Sliders
        var continuousSlider = new M3Slider { Minimum = 0, Maximum = 100, Value = 65 };
        var discreteSlider = new M3Slider { Minimum = 0, Maximum = 100, Value = 40, StepFrequency = 20 };
        var centeredSlider = new M3Slider { Minimum = -50, Maximum = 50, Value = 18, IsCentered = true };
        var rangeSlider = new M3RangeSlider { Minimum = 0, Maximum = 100, RangeStart = 20, RangeEnd = 78 };

        stack.Children.Add(DemoHelpers.SectionCard("Expressive Sliders & Range Slider", "Drag any handle to pop the floating InverseSurface pill value bubble and thin the handle.",
            new StackPanel
            {
                Spacing = 8,
                MaxWidth = 560,
                Children =
                {
                    DemoHelpers.Caption("Continuous Slider"), continuousSlider,
                    DemoHelpers.Caption("Discrete Slider (Step = 20)"), discreteSlider,
                    DemoHelpers.Caption("Centered Anchor Slider (-50 .. +50)"), centeredSlider,
                    DemoHelpers.Caption("Dual-Thumb Range Slider"), rangeSlider
                }
            }));

        // 4. Date & Time Pickers
        var datePicker = new M3DatePicker();
        var rangeModeSwitch = new M3Switch { Label = "Date Range Selection Mode" };
        rangeModeSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                datePicker.IsRangeMode = rangeModeSwitch.IsChecked;
        };

        var timePicker = new M3TimePicker();
        var is24Switch = new M3Switch { Label = "24-Hour Clock Dial" };
        is24Switch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                timePicker.Is24Hour = is24Switch.IsChecked;
        };

        stack.Children.Add(DemoHelpers.SectionCard("Date Picker & Interactive Radial Time Picker", "Click dates/years or drag the clock dial hand directly.",
            new WrapPanel
            {
                Children =
                {
                    new StackPanel { Spacing = 10, Margin = new Thickness(0, 0, 24, 12), Children = { rangeModeSwitch, datePicker } },
                    new StackPanel { Spacing = 10, Margin = new Thickness(0, 0, 0, 12), Children = { is24Switch, timePicker } }
                }
            }));

        Content = stack;
    }
}
