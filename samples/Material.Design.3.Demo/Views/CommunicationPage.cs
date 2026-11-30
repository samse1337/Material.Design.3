using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class CommunicationPage : UserControl
{
    public CommunicationPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Communication & Progress",
            "Live Badges with 999+ clamp, Flat & Expressive Wavy Linear/Circular Progress indicators, 7-Shape Loading Indicator, Snackbar queue, and Plain/Rich Tooltips.");

        // 1. Badges
        int countVal = 8;
        var countBadge = new M3Badge
        {
            Count = countVal,
            Content = new M3IconButton { Variant = M3IconButtonVariant.Tonal, IconKind = M3IconKind.Mail }
        };
        var dotBadge = new M3Badge
        {
            IsDot = true,
            Content = new M3IconButton { Variant = M3IconButtonVariant.Standard, IconKind = M3IconKind.Notifications }
        };
        var largeBadge = new M3Badge
        {
            Count = 1420,
            Content = new M3IconButton { Variant = M3IconButtonVariant.Outlined, IconKind = M3IconKind.Inbox }
        };

        var incBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.ExtraSmall, Text = "+1", IconKind = M3IconKind.Add };
        incBtn.Click += (_, _) => countBadge.Count = ++countVal;
        var decBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.ExtraSmall, Text = "Reset" };
        decBtn.Click += (_, _) => { countVal = 0; countBadge.Count = 0; };
        var overflowBtn = new M3Button { Variant = M3ButtonVariant.Text, Size = M3ButtonSize.ExtraSmall, Text = "Set 1200" };
        overflowBtn.Click += (_, _) => { countVal = 1200; countBadge.Count = 1200; };

        stack.Children.Add(DemoHelpers.SectionCard("Badges", "Small 6dp dot badges and numeric pill badges (auto-clamped to 999+ with spring pop animation).",
            new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 20,
                Children = { dotBadge, countBadge, largeBadge, incBtn, decBtn, overflowBtn }
            }));

        // 2. Progress Indicators (Linear + Wavy + Circular + Shape Morphing)
        var progressSlider = new M3Slider { Minimum = 0, Maximum = 100, Value = 62, Width = 280 };
        var runningSwitch = new M3Switch { IsChecked = true, Label = "Animate Wave & Loops" };

        var flatDet = new M3LinearProgressBar { IsIndeterminate = false, Value = 62, Height = 6 };
        var wavyDet = new M3LinearProgressBar { IsIndeterminate = false, IsWavy = true, IsRunning = true, Value = 62, Height = 14 };
        var standaloneWavy = new M3WavyProgressBar { Value = 62, IsRunning = true, Height = 16 };
        var flatIndet = new M3LinearProgressBar { IsIndeterminate = true, IsRunning = true, Height = 6 };
        var wavyIndet = new M3LinearProgressBar { IsIndeterminate = true, IsWavy = true, IsRunning = true, Height = 14 };

        var circDet = new M3CircularProgressIndicator { IsIndeterminate = false, Value = 62, Width = 48, Height = 48 };
        var circWavyDet = new M3LoadingIndicator { IsIndeterminate = false, IsWavy = true, IsActive = true, Value = 62, Width = 52, Height = 52 };
        var circIndet = new M3LoadingIndicator { IsIndeterminate = true, IsActive = true, Width = 48, Height = 48 };
        var circWavyIndet = new M3LoadingIndicator { IsIndeterminate = true, IsWavy = true, IsActive = true, Width = 52, Height = 52 };

        var shapeUncontained = new M3ShapeLoadingIndicator { IsContained = false, IsActive = true, Width = 52, Height = 52 };
        var shapeContained = new M3ShapeLoadingIndicator { IsContained = true, IsActive = true, Width = 56, Height = 56 };

        progressSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Slider.ValueProperty)
            {
                flatDet.Value = progressSlider.Value;
                wavyDet.Value = progressSlider.Value;
                standaloneWavy.Value = progressSlider.Value;
                circDet.Value = progressSlider.Value;
                circWavyDet.Value = progressSlider.Value;
            }
        };
        runningSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
            {
                bool on = runningSwitch.IsChecked;
                wavyDet.IsRunning = on;
                standaloneWavy.IsRunning = on;
                flatIndet.IsRunning = on;
                wavyIndet.IsRunning = on;
                circWavyDet.IsActive = on;
                circIndet.IsActive = on;
                circWavyIndet.IsActive = on;
                shapeUncontained.IsActive = on;
                shapeContained.IsActive = on;
            }
        };

        var progressBody = new StackPanel
        {
            Spacing = 12,
            Children =
            {
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Children = { progressSlider, runningSwitch } },
                DemoHelpers.Caption("Linear Determinate (Flat & Wavy + 4dp stop dot)"),
                flatDet,
                wavyDet,
                standaloneWavy,
                DemoHelpers.Caption("Linear Indeterminate (1800ms two-segment keyframes)"),
                flatIndet,
                wavyIndet,
                DemoHelpers.Caption("Circular & Expressive 7-Shape Loading Indicators"),
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 22,
                    Children = { circDet, circWavyDet, circIndet, circWavyIndet, shapeUncontained, shapeContained }
                }
            }
        };
        stack.Children.Add(DemoHelpers.SectionCard("Progress & Expressive Loading Indicators", "Every progress indicator suspends its VsyncLoop immediately when paused or hidden.", progressBody));

        // 3. Snackbars & Tooltips
        var simpleSnack = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.Small, Text = "Simple Snackbar" };
        simpleSnack.Click += (_, _) => DemoShellServices.ShowToast("Settings saved to local profile.");

        var actionSnack = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.Small, Text = "With Undo Action", IconKind = M3IconKind.Undo };
        actionSnack.Click += (_, _) => DemoShellServices.ShowToast("Archived 3 items", "Undo", () => DemoShellServices.ShowToast("Restore complete!"), showClose: true);

        var queueSnack = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.Small, Text = "Queue 2 Snackbars" };
        queueSnack.Click += (_, _) =>
        {
            DemoShellServices.ShowToast("First notification in queue", showClose: true);
            DemoShellServices.ShowToast("Second notification displayed sequentially", "Dismiss");
        };

        var plainTooltipBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.Small, Text = "Hover for Plain Tooltip" };
        ToolTip.SetTip(plainTooltipBtn, "Plain Material 3 InverseSurface Tooltip");

        var richTooltip = new M3Tooltip
        {
            Title = "Material 3 Rich Tooltip",
            SupportingText = "Rich tooltips provide extended context, formatting notes, and optional action triggers.",
            ActionText = "Learn more",
            Content = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.Small, Text = "Hover for Rich Tooltip", IconKind = M3IconKind.Info }
        };
        richTooltip.ActionClicked += (_, _) => DemoShellServices.ShowToast("Rich Tooltip action clicked!");

        stack.Children.Add(DemoHelpers.SectionCard("Snackbars & Tooltips", "Queue-managed InverseSurface Snackbars + Plain & Rich Tooltips.",
            new WrapPanel
            {
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 16, 10), Children = { simpleSnack, actionSnack, queueSnack } },
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 0, 10), Children = { plainTooltipBtn, richTooltip } }
                }
            }));

        Content = stack;
    }
}
