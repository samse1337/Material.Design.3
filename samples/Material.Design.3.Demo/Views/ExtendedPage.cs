using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using MaterialDesign3.Controls;
using MaterialDesign3.Shapes;

namespace MaterialDesign3.Demo.Views;

public sealed class ExtendedPage : UserControl
{
    public ExtendedPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Desktop & Extended Controls",
            "In-page tonal Banners, sortable/selectable Data Tables, Spring Expanders & Accordions, Steppers, Shape-clipped Avatars & Avatar Groups, Shimmer Skeletons, and Pull-to-Refresh.");

        // 1. M3Banner
        var banner = new M3Banner
        {
            Title = "System update ready",
            Message = "Material Design 3 motion tokens and Expressive shape presets are synchronized across all components.",
            Tone = M3BannerTone.Info,
            PrimaryActionText = "Install now",
            SecondaryActionText = "Details",
            IsDismissible = true
        };
        banner.PrimaryActionClicked += (_, _) => DemoShellServices.ShowToast("Banner primary action clicked!");
        banner.SecondaryActionClicked += (_, _) => DemoShellServices.ShowToast("Viewing release notes...");
        banner.Dismissed += (_, _) => DemoShellServices.ShowToast("Banner dismissed");

        var toneGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            SelectedIndex = 1,
            ItemsSource =
            [
                new M3ButtonGroupItem("Neutral"),
                new M3ButtonGroupItem("Info"),
                new M3ButtonGroupItem("Warning"),
                new M3ButtonGroupItem("Error"),
                new M3ButtonGroupItem("Success")
            ]
        };
        toneGroup.SelectionChanged += (_, _) =>
        {
            banner.Tone = (M3BannerTone)Math.Clamp(toneGroup.SelectedIndex, 0, 4);
            banner.Title = banner.Tone switch
            {
                M3BannerTone.Warning => "Low disk cache space",
                M3BannerTone.Error => "Synchronization failed",
                M3BannerTone.Success => "Package verified",
                M3BannerTone.Neutral => "Workspace status",
                _ => "System update ready"
            };
        };

        var reopenBannerBtn = new M3Button
        {
            Variant = M3ButtonVariant.Tonal,
            Size = M3ButtonSize.ExtraSmall,
            Text = "Reopen Banner",
            IconKind = M3IconKind.Refresh
        };
        reopenBannerBtn.Click += (_, _) => banner.Show();

        stack.Children.Add(DemoHelpers.SectionCard("M3Banner (In-Page Tonal Banner)", "Persistent tonal notifications with smooth spring reveal/collapse and primary/secondary actions.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new WrapPanel
                    {
                        Children =
                        {
                            new Border { Margin = new Thickness(0, 0, 12, 8), Child = toneGroup },
                            new Border { Margin = new Thickness(0, 0, 0, 8), Child = reopenBannerBtn }
                        }
                    },
                    banner
                }
            }));

        // 2. M3DataTable
        var tableStatus = DemoHelpers.Caption("Selected rows: 0 | Click headers to sort, rows to select.");
        var table = new M3DataTable
        {
            Columns =
            [
                new M3DataColumn("name", "Component", null, isNumeric: false),
                new M3DataColumn("category", "Category", 140, isNumeric: false),
                new M3DataColumn("fps", "Target Hz", 100, isNumeric: true),
                new M3DataColumn("latency", "Frame (ms)", 105, isNumeric: true),
                new M3DataColumn("status", "Stability", 110, isNumeric: false)
            ],
            Rows =
            [
                new M3DataRow(("name", "M3ExpressiveCarousel"), ("category", "Containment"), ("fps", "120"), ("latency", "2.1"), ("status", "Stable")),
                new M3DataRow(("name", "M3TimePicker"), ("category", "Selection"), ("fps", "120"), ("latency", "1.8"), ("status", "Stable")),
                new M3DataRow(("name", "M3WavyProgressBar"), ("category", "Communication"), ("fps", "144"), ("latency", "1.4"), ("status", "Expressive")),
                new M3DataRow(("name", "M3MorphShape"), ("category", "Motion Lab"), ("fps", "120"), ("latency", "2.4"), ("status", "Expressive")),
                new M3DataRow(("name", "M3DataTable"), ("category", "Desktop"), ("fps", "60"), ("latency", "0.9"), ("status", "Ready"))
            ]
        };
        table.SelectionChanged += (_, _) => tableStatus.Text = $"Selected rows: {table.SelectedRows.Count} / {table.DisplayedRows.Count}";
        table.SortChanged += (_, _) => tableStatus.Text = $"Sorted by: {table.SortColumnKey ?? "Default"} ({table.SortDirection})";

        var denseSwitch = new M3Switch { IsChecked = false, Label = "Dense Row Height" };
        denseSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                table.IsDense = denseSwitch.IsChecked;
        };
        var selectAllBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.ExtraSmall, Text = "Select All" };
        selectAllBtn.Click += (_, _) => table.SelectAll();
        var clearSelBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.ExtraSmall, Text = "Clear" };
        clearSelBtn.Click += (_, _) => table.ClearSelection();

        stack.Children.Add(DemoHelpers.SectionCard("M3DataTable (Desktop Sortable & Selectable Table)", "Click column headers to cycle None \u2192 Ascending \u2192 Descending sort with tri-state row selection.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new WrapPanel
                    {
                        Children =
                        {
                            new Border { Margin = new Thickness(0, 0, 12, 8), Child = selectAllBtn },
                            new Border { Margin = new Thickness(0, 0, 16, 8), Child = clearSelBtn },
                            new Border { Margin = new Thickness(0, 0, 0, 8), Child = denseSwitch }
                        }
                    },
                    table,
                    tableStatus
                }
            }));

        // 3. M3Expander & M3Accordion
        var accordion = new M3Accordion
        {
            UseSegmentedCorners = true,
            AllowMultipleExpanded = false,
            Items =
            [
                new M3Expander
                {
                    Header = "Spring Motion Tokens",
                    Subtitle = "Expressive vs Standard physics",
                    LeadingIcon = M3IconKind.Animation,
                    IsExpanded = true,
                    Content = new TextBlock
                    {
                        Text = "All spring animations share velocity across mid-flight interrupts and adapt dynamically to Display vsync (60Hz / 120Hz / 144Hz).",
                        TextWrapping = TextWrapping.Wrap,
                        Classes = { "m3-body-m" }
                    }
                },
                new M3Expander
                {
                    Header = "OKLCH Color Extraction",
                    Subtitle = "Light, Dark, and High-Contrast palettes",
                    LeadingIcon = M3IconKind.Palette,
                    Content = new TextBlock
                    {
                        Text = "Every tonal surface (Lowest through Highest) is computed perceptually from a single seed color to preserve AA/AAA contrast.",
                        TextWrapping = TextWrapping.Wrap,
                        Classes = { "m3-body-m" }
                    }
                },
                new M3Expander
                {
                    Header = "Segmented Corner Geometry",
                    Subtitle = "Android 16 grouped container cadence",
                    LeadingIcon = M3IconKind.Layers,
                    Content = new TextBlock
                    {
                        Text = "Accordion cards automatically style outer ends at 16dp and shared inner edges at 4dp when Segmented Corners is active.",
                        TextWrapping = TextWrapping.Wrap,
                        Classes = { "m3-body-m" }
                    }
                }
            ]
        };

        var multiSwitch = new M3Switch { IsChecked = false, Label = "Allow Multiple Open" };
        multiSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                accordion.AllowMultipleExpanded = multiSwitch.IsChecked;
        };
        var segSwitch = new M3Switch { IsChecked = true, Label = "Segmented Corners" };
        segSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                accordion.UseSegmentedCorners = segSwitch.IsChecked;
        };

        stack.Children.Add(DemoHelpers.SectionCard("M3Expander & M3Accordion", "Spring chevron rotation + clipped height/opacity reveal with single or multi-expand coordination.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 18, Children = { multiSwitch, segSwitch } },
                    accordion
                }
            }));

        // 4. M3Stepper
        var stepItems = new List<M3StepItem>
        {
            new("Account", "Verify profile", M3IconKind.Person),
            new("Tokens", "Configure theme"),
            new("Review", "Double check", isOptional: true),
            new("Publish", "Deploy build", M3IconKind.InboxCheck)
        };
        var stepper = new M3Stepper
        {
            ActiveStepIndex = 1,
            Steps = stepItems
        };

        var prevStepBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.ExtraSmall, Text = "Back" };
        prevStepBtn.Click += (_, _) => stepper.PreviousStep();
        var nextStepBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Continue" };
        nextStepBtn.Click += (_, _) => stepper.NextStep();
        var verticalSwitch = new M3Switch { IsChecked = false, Label = "Vertical Layout" };
        verticalSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                stepper.Orientation = verticalSwitch.IsChecked ? Orientation.Vertical : Orientation.Horizontal;
        };
        var errStepSwitch = new M3Switch { IsChecked = false, Label = "Simulate Step 2 Error" };
        errStepSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
                stepItems[1].State = errStepSwitch.IsChecked == true ? M3StepState.Error : null;
        };

        stack.Children.Add(DemoHelpers.SectionCard("M3Stepper (Multi-Step Wizard)", "Horizontal & Vertical workflows with Pending/Active/Completed/Error badges and spring connector progress.",
            new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    stepper,
                    new WrapPanel
                    {
                        Children =
                        {
                            new Border { Margin = new Thickness(0, 0, 10, 8), Child = prevStepBtn },
                            new Border { Margin = new Thickness(0, 0, 18, 8), Child = nextStepBtn },
                            new Border { Margin = new Thickness(0, 0, 18, 8), Child = verticalSwitch },
                            new Border { Margin = new Thickness(0, 0, 0, 8), Child = errStepSwitch }
                        }
                    }
                }
            }));

        // 5. M3Avatar & M3AvatarGroup
        var shapeAvatars = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 14,
            Children =
            {
                new M3Avatar { DisplayName = "Ada Lovelace", AvatarSize = 48, Shape = M3ShapeKind.Circle, ActiveShape = M3ShapeKind.Cookie8, ShowStatusDot = true },
                new M3Avatar { DisplayName = "Alan Turing", AvatarSize = 48, Shape = M3ShapeKind.Clover4, ActiveShape = M3ShapeKind.SoftBurst, ContainerBrush = new SolidColorBrush(Color.Parse("#0B57D0")), ForegroundBrush = Brushes.White },
                new M3Avatar { IconKind = M3IconKind.Sparkle, AvatarSize = 48, Shape = M3ShapeKind.Gem, ActiveShape = M3ShapeKind.Flower, ContainerBrush = new SolidColorBrush(Color.Parse("#006874")), ForegroundBrush = Brushes.White },
                new M3Avatar { DisplayName = "Grace Hopper", AvatarSize = 48, Shape = M3ShapeKind.Heart, ActiveShape = M3ShapeKind.Sunny, ContainerBrush = new SolidColorBrush(Color.Parse("#984061")), ForegroundBrush = Brushes.White, ShowStatusDot = true, StatusColor = Color.FromRgb(245, 158, 11) }
            }
        };

        var teamAvatars = new List<M3Avatar>
        {
            new() { DisplayName = "Ada Lovelace", ContainerBrush = new SolidColorBrush(Color.Parse("#6750A4")), ForegroundBrush = Brushes.White },
            new() { DisplayName = "Alan Turing", ContainerBrush = new SolidColorBrush(Color.Parse("#0B57D0")), ForegroundBrush = Brushes.White },
            new() { DisplayName = "Grace Hopper", ContainerBrush = new SolidColorBrush(Color.Parse("#006874")), ForegroundBrush = Brushes.White },
            new() { DisplayName = "Donald Knuth", ContainerBrush = new SolidColorBrush(Color.Parse("#386A20")), ForegroundBrush = Brushes.White },
            new() { DisplayName = "Barbara Liskov", ContainerBrush = new SolidColorBrush(Color.Parse("#984061")), ForegroundBrush = Brushes.White },
            new() { DisplayName = "Leslie Lamport" },
            new() { DisplayName = "Margaret Hamilton" }
        };
        var avatarGroup = new M3AvatarGroup { Avatars = teamAvatars, MaxVisible = 4, AvatarSize = 42, Overlap = 12 };
        var maxVisSlider = new M3Slider { Minimum = 2, Maximum = 7, Value = 4, StepFrequency = 1, Width = 180 };
        maxVisSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Slider.ValueProperty)
                avatarGroup.MaxVisible = (int)Math.Round(maxVisSlider.Value);
        };

        stack.Children.Add(DemoHelpers.SectionCard("M3Avatar & M3AvatarGroup", "Hover any shape avatar to morph between 36 Expressive contours, or adjust MaxVisible on the stacked group.",
            new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    DemoHelpers.Caption("Shape-Clipped Expressive Avatars (Hover to Morph + Live Status Dots)"),
                    shapeAvatars,
                    new M3Divider(),
                    DemoHelpers.Caption("Stacked M3AvatarGroup with Automatic Ring Cutouts & +N Overflow Pill"),
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20, Children = { avatarGroup, maxVisSlider } }
                }
            }));

        // 6. M3Skeleton
        var skelCircle = new M3Skeleton { Variant = M3SkeletonVariant.Circle, Width = 48, Height = 48 };
        var skelTitle = new M3Skeleton { Variant = M3SkeletonVariant.Text, LineCount = 2, LineHeight = 14, LineSpacing = 8 };
        var skelBanner = new M3Skeleton { Variant = M3SkeletonVariant.Rounded, CornerRadius = 14, Height = 72 };
        var skelPillA = new M3Skeleton { Variant = M3SkeletonVariant.Pill, Width = 96, Height = 32 };
        var skelPillB = new M3Skeleton { Variant = M3SkeletonVariant.Pill, Width = 80, Height = 32 };

        var skelAnimSwitch = new M3Switch { IsChecked = true, Label = "Animate Shimmer" };
        skelAnimSwitch.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty)
            {
                bool on = skelAnimSwitch.IsChecked;
                skelCircle.IsAnimating = on;
                skelTitle.IsAnimating = on;
                skelBanner.IsAnimating = on;
                skelPillA.IsAnimating = on;
                skelPillB.IsAnimating = on;
            }
        };

        var skelPreviewCard = new M3Card
        {
            Variant = M3CardVariant.Outlined,
            CardPadding = new Thickness(16),
            Content = new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    new Grid
                    {
                        ColumnDefinitions = ColumnDefinitions.Parse("Auto,*"),
                        ColumnSpacing = 14,
                        Children =
                        {
                            skelCircle,
                            new Border { [Grid.ColumnProperty] = 1, VerticalAlignment = VerticalAlignment.Center, Child = skelTitle }
                        }
                    },
                    skelBanner,
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Children = { skelPillA, skelPillB } }
                }
            }
        };

        stack.Children.Add(DemoHelpers.SectionCard("M3Skeleton (Shimmer Placeholder Loader)", "Diagonal 1.4s light sweep across Circle, multi-line Text, Rounded card, and Pill shapes.",
            new StackPanel { Spacing = 12, Children = { skelAnimSwitch, skelPreviewCard } }));

        // 7. M3PullToRefreshIndicator
        int refreshCount = 0;
        var ptrFeedStatus = DemoHelpers.Caption("Drag downward inside the card below or press Simulate Refresh.");
        var ptrFeedItem = new M3ListItem
        {
            LeadingIcon = M3IconKind.Inbox,
            Headline = "Activity Feed (0 refreshes)",
            SupportingText = "Press and drag down inside this box past 72dp to trigger an animated M3 refresh cycle."
        };
        var ptrHost = new M3PullToRefreshIndicator
        {
            Height = 160,
            Content = new Border
            {
                CornerRadius = new CornerRadius(14),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(40, 128, 128, 128)),
                Padding = new Thickness(12, 40, 12, 12),
                Child = ptrFeedItem
            }
        };

        void RunRefreshTimer()
        {
            refreshCount++;
            ptrFeedStatus.Text = $"Refreshing feed (#{refreshCount})...";
            DispatcherTimer.RunOnce(() =>
            {
                ptrHost.CompleteRefresh();
                ptrFeedItem.Headline = $"Activity Feed ({refreshCount} refreshes)";
                ptrFeedStatus.Text = $"Last refreshed at {DateTime.Now:HH:mm:ss}";
            }, TimeSpan.FromMilliseconds(1400));
        }

        ptrHost.RefreshRequested += (_, _) => RunRefreshTimer();

        var pullSlider = new M3Slider { Minimum = 0, Maximum = 1.2, Value = 0, Width = 200 };
        pullSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Slider.ValueProperty && !ptrHost.IsRefreshing)
                ptrHost.PullProgress = pullSlider.Value;
        };
        var triggerPtrBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Simulate Refresh", IconKind = M3IconKind.Refresh };
        triggerPtrBtn.Click += (_, _) => ptrHost.TriggerRefresh();

        stack.Children.Add(DemoHelpers.SectionCard("M3PullToRefreshIndicator", "Interactive drag-to-pull threshold arc with directional arrow that transitions smoothly into a 120Hz spinner puck.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new WrapPanel
                    {
                        Children =
                        {
                            new Border { Margin = new Thickness(0, 0, 14, 8), Child = triggerPtrBtn },
                            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 0, 8), Children = { DemoHelpers.Caption("Scrub Pull:"), pullSlider } }
                        }
                    },
                    ptrHost,
                    ptrFeedStatus
                }
            }));

        Content = stack;
    }
}
