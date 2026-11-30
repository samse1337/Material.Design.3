using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo.Views;

public sealed class ContainmentPage : UserControl
{
    public ContainmentPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Containment",
            "Elevated, Filled, Outlined, Tonal, Hero & Interactive Cards, Multi-Browse Expressive Carousel, Alert/Confirmation/Full-Screen Dialogs, Dividers, 1–3 Line Lists, and Modal Bottom/Side Sheets.");

        // 1. Cards
        int cardClicks = 0;
        var clickCountLbl = new TextBlock { Text = "Clicks: 0", Classes = { "m3-body-s" } };
        var cardsWrap = new WrapPanel();
        foreach (var v in new[] { M3CardVariant.Elevated, M3CardVariant.Filled, M3CardVariant.Outlined, M3CardVariant.Tonal, M3CardVariant.Hero })
        {
            var inner = new StackPanel
            {
                Spacing = 6,
                Children =
                {
                    new TextBlock { Text = $"{v} Card", Classes = { "m3-title-m" } },
                    new TextBlock { Text = "Interactive M3 surface with ripple.", Classes = { "m3-body-s" }, TextWrapping = TextWrapping.Wrap }
                }
            };
            if (v == M3CardVariant.Elevated) inner.Children.Add(clickCountLbl);

            var card = new M3Card
            {
                Variant = v,
                IsClickable = true,
                Width = 200,
                Margin = new Thickness(0, 0, 12, 12),
                Content = inner
            };
            var capturedV = v;
            card.Click += (_, _) =>
            {
                cardClicks++;
                clickCountLbl.Text = $"Clicks: {cardClicks}";
                DemoShellServices.ShowToast($"Clicked {capturedV} Card");
            };
            cardsWrap.Children.Add(card);
        }

        // Expressive Segmented Setting Cards
        var segCards = new StackPanel
        {
            Spacing = 2,
            Children =
            {
                new Border
                {
                    Classes = { "m3-seg-top" },
                    Child = new Grid
                    {
                        ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
                        Children =
                        {
                            new TextBlock { Text = "Segmented Card — Top (12dp/4dp)", VerticalAlignment = VerticalAlignment.Center },
                            new M3Switch { IsChecked = true, [Grid.ColumnProperty] = 1 }
                        }
                    }
                },
                new Border
                {
                    Classes = { "m3-seg-mid" },
                    Child = new Grid
                    {
                        ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
                        Children =
                        {
                            new TextBlock { Text = "Segmented Card — Middle (4dp/4dp)", VerticalAlignment = VerticalAlignment.Center },
                            new M3Checkbox { IsChecked = true, [Grid.ColumnProperty] = 1 }
                        }
                    }
                },
                new Border
                {
                    Classes = { "m3-seg-bottom" },
                    Child = new Grid
                    {
                        ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
                        Children =
                        {
                            new TextBlock { Text = "Segmented Card — Bottom (4dp/12dp)", VerticalAlignment = VerticalAlignment.Center },
                            new M3Icon { Kind = M3IconKind.ChevronRight, Size = 18, [Grid.ColumnProperty] = 1 }
                        }
                    }
                }
            }
        };

        stack.Children.Add(DemoHelpers.SectionCard("Cards & Expressive Segmented Cards", "All 5 Material 3 card variants plus Android-16 style segmented setting card stack.",
            new StackPanel { Spacing = 14, Children = { cardsWrap, segCards } }));

        // 2. Expressive Carousel
        var items = new List<M3CarouselItem>
        {
            new() { Title = "Material You", Subtitle = "Perceptual OKLCH color extraction", AccentColor = Color.Parse("#6750A4"), Image = DemoHelpers.CreateAbstractArt(Color.Parse("#4F378B"), Color.Parse("#9A82DB"), Color.Parse("#EFB8C8"), 1) },
            new() { Title = "Spring Physics", Subtitle = "Velocity-preserving retargeting", AccentColor = Color.Parse("#0B57D0"), Image = DemoHelpers.CreateAbstractArt(Color.Parse("#0842A0"), Color.Parse("#4285F4"), Color.Parse("#6DD58C"), 2) },
            new() { Title = "36 Expressive Shapes", Subtitle = "96-point closed contour morphs", AccentColor = Color.Parse("#006874"), Image = DemoHelpers.CreateAbstractArt(Color.Parse("#004F58"), Color.Parse("#4FD8EB"), Color.Parse("#B8C7EA"), 3) },
            new() { Title = "Wavy Progress", Subtitle = "Sinusoidal track & amplitude envelope", AccentColor = Color.Parse("#984061"), Image = DemoHelpers.CreateAbstractArt(Color.Parse("#7B2949"), Color.Parse("#FFB1C8"), Color.Parse("#EFBD94"), 4) },
            new() { Title = "Adaptive Rails", Subtitle = "Collapsed 84dp ↔ Expanded 256dp", AccentColor = Color.Parse("#386A20"), Image = DemoHelpers.CreateAbstractArt(Color.Parse("#354E16"), Color.Parse("#B1D18A"), Color.Parse("#A0CFD0"), 5) }
        };

        var carousel = new M3ExpressiveCarousel { ItemsSource = items, Height = 220 };
        var layoutGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("MultiBrowse"),
                new M3ButtonGroupItem("Hero"),
                new M3ButtonGroupItem("CenterAligned"),
                new M3ButtonGroupItem("Uncontained")
            ]
        };
        layoutGroup.SelectionChanged += (_, _) => carousel.CarouselLayout = (M3CarouselLayout)layoutGroup.SelectedIndex;

        stack.Children.Add(DemoHelpers.SectionCard("M3 Expressive Carousel", "Click any preview card or scroll the mouse wheel to animate 120Hz spring width reallocation & parallax.",
            new StackPanel { Spacing = 12, Children = { layoutGroup, carousel } }));

        // 3. Dialogs & Sheets Triggers
        var alertBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.Small, Text = "Basic Alert Dialog" };
        alertBtn.Click += async (_, _) =>
        {
            bool ok = await DemoShellServices.ShowDialogAsync(new M3DialogRequest
            {
                Title = "Discard draft?",
                Message = "Your unsaved Material 3 theme adjustments will be discarded.",
                ConfirmText = "Discard",
                CancelText = "Keep editing"
            });
            DemoShellServices.ShowToast($"Dialog result: {(ok ? "Confirmed" : "Cancelled")}");
        };

        var iconDialogBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.Small, Text = "Hero Icon Dialog", IconKind = M3IconKind.Shield };
        iconDialogBtn.Click += async (_, _) =>
        {
            await DemoShellServices.ShowDialogAsync(new M3DialogRequest
            {
                IconKind = M3IconKind.Shield,
                Title = "Security Verified",
                Message = "Centered hero icon dialog matching the Material Design 3 dialog specification.",
                ConfirmText = "Got it",
                CancelText = null
            });
        };

        var fullDialogBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.Small, Text = "Full-Screen Dialog", IconKind = M3IconKind.Maximize };
        fullDialogBtn.Click += async (_, _) =>
        {
            bool saved = await DemoShellServices.ShowDialogAsync(new M3DialogRequest
            {
                IsFullScreen = true,
                Title = "Create Material 3 Event",
                ConfirmText = "Save",
                Body = new StackPanel
                {
                    Spacing = 14,
                    MaxWidth = 520,
                    Children =
                    {
                        new M3TextField { Label = "Event Title", PlaceholderText = "Design System Review", LeadingIcon = M3IconKind.Edit },
                        new M3TextField { Label = "Location", PlaceholderText = "Room 402 / Remote", LeadingIcon = M3IconKind.Location },
                        new M3Switch { IsChecked = true, Label = "Enable spring entrance animation" }
                    }
                }
            });
            DemoShellServices.ShowToast(saved ? "Full-screen dialog saved!" : "Full-screen dialog closed");
        };

        var bottomSheetBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.Small, Text = "Modal Bottom Sheet", IconKind = M3IconKind.ArrowUp };
        bottomSheetBtn.Click += (_, _) =>
        {
            DemoShellServices.OpenBottomSheet("Share Component", new StackPanel
            {
                Spacing = 8,
                Children =
                {
                    new TextBlock { Text = "Drag the top handle downward to interactively dismiss with spring snap-back.", Classes = { "m3-body-s" } },
                    new M3ListItem { LeadingIcon = M3IconKind.Copy, Headline = "Copy XAML Snippet", SupportingText = "<m3:M3Button Variant=\"Filled\" />" },
                    new M3ListItem { LeadingIcon = M3IconKind.Share, Headline = "Export Color Tokens", SupportingText = "JSON & AXAML resource dictionary" },
                    new M3ListItem { LeadingIcon = M3IconKind.Download, Headline = "Pack NuGet (.nupkg)", SupportingText = "Material.Design.3.1.0.0.nupkg" }
                }
            });
        };

        var sideSheetBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.Small, Text = "Modal Side Sheet", IconKind = M3IconKind.ChevronLeft };
        sideSheetBtn.Click += (_, _) =>
        {
            DemoShellServices.OpenSideSheet("Inspector Panel", new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    new M3TextField { Label = "Component Name", Text = "M3Button" },
                    new M3Slider { Minimum = 0, Maximum = 32, Value = 20 },
                    new M3Switch { IsChecked = true, Label = "Enable State Layer" },
                    new M3Switch { IsChecked = true, Label = "Enable Radial Ripple" }
                }
            }, M3SideSheetPlacement.Right, isModal: true, footer: new M3Button { Variant = M3ButtonVariant.Filled, Text = "Apply Changes" });
        };

        stack.Children.Add(DemoHelpers.SectionCard("Dialogs, Bottom Sheet & Side Sheet", "Modal overlays with backdrop scrim fade, spring scale/slide physics, and interactive drag-to-dismiss.",
            new WrapPanel
            {
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 14, 10), Children = { alertBtn, iconDialogBtn, fullDialogBtn } },
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 0, 10), Children = { bottomSheetBtn, sideSheetBtn } }
                }
            }));

        // 4. Lists & Dividers
        var listCard = new M3Card
        {
            Variant = M3CardVariant.Outlined,
            CardPadding = new Thickness(8),
            Content = new StackPanel
            {
                Children =
                {
                    new M3ListItem { LeadingIcon = M3IconKind.Inbox, Headline = "1-Line List Item", TrailingText = "24" },
                    new M3Divider { InsetStart = 52 },
                    new M3ListItem { LeadingIcon = M3IconKind.Palette, Headline = "2-Line Material Theme Item", SupportingText = "Uses OKLCH perceptual color space", TrailingContent = new M3Switch { IsChecked = true } },
                    new M3Divider { InsetStart = 52 },
                    new M3ListItem { Overline = "THREE-LINE OVERLINE", LeadingIcon = M3IconKind.Sparkle, Headline = "3-Line Expressive List Row", SupportingText = "Supports overline, headline, supporting copy, and interactive trailing controls.", TrailingContent = new M3Checkbox { IsChecked = true } }
                }
            }
        };
        stack.Children.Add(DemoHelpers.SectionCard("Lists & Dividers", "1-, 2-, and 3-line M3 List Items separated by inset 1dp dividers.", listCard));

        Content = stack;
    }
}
