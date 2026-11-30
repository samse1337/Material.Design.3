using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using MaterialDesign3.Controls;
using MaterialDesign3.Shapes;
using Xunit;

namespace MaterialDesign3.Tests;

public sealed class ControlsTests
{
    [Fact]
    public void Badge_FormatsCountsAndClampsAtMaxCount()
    {
        Assert.Equal(string.Empty, M3Badge.FormatCount(null, 999));
        Assert.Equal("0", M3Badge.FormatCount(0, 999));
        Assert.Equal("42", M3Badge.FormatCount(42, 999));
        Assert.Equal("999+", M3Badge.FormatCount(1420, 999));
        Assert.Equal("99+", M3Badge.FormatCount(150, 99));
    }

    [Fact]
    public void Icons_AllKindsHaveValidRawSvgPaths()
    {
        foreach (var kind in Enum.GetValues<M3IconKind>())
        {
            Assert.True(M3Icon.TryGetRawPath(kind, filled: false, out string outlined));
            Assert.StartsWith("M", outlined);
            Assert.True(M3Icon.TryGetRawPath(kind, filled: true, out string filled));
            Assert.StartsWith("M", filled);
        }
    }

    [Fact]
    public void ButtonGroup_SingleAndMultipleSelection_WorkProperly()
    {
        var group = new M3ButtonGroup
        {
            SelectionMode = M3SelectionMode.Multiple,
            ItemsSource =
            [
                new M3ButtonGroupItem("A"),
                new M3ButtonGroupItem("B"),
                new M3ButtonGroupItem("C")
            ]
        };

        group.SetSelectedIndices([0, 2]);
        Assert.Contains(0, group.SelectedIndices);
        Assert.DoesNotContain(1, group.SelectedIndices);
        Assert.Contains(2, group.SelectedIndices);

        group.SelectionMode = M3SelectionMode.Single;
        group.SelectedIndex = 1;
        Assert.Single(group.SelectedIndices);
        Assert.Contains(1, group.SelectedIndices);
    }

    [Fact]
    public void DatePicker_RangeSelection_AutoOrdersStartAndEnd()
    {
        var picker = new M3DatePicker { IsRangeMode = true, SelectedDate = null };
        var d1 = new DateTime(2026, 5, 20);
        var d2 = new DateTime(2026, 5, 10);

        picker.SelectSingleOrRange(d1);
        Assert.Equal(d1, picker.SelectedDate);
        Assert.Null(picker.RangeEndDate);

        picker.SelectSingleOrRange(d2);
        Assert.Equal(d2, picker.SelectedDate);
        Assert.Equal(d1, picker.RangeEndDate);
    }

    [Fact]
    public void TimePicker_Formats12hAnd24hProperly()
    {
        var tp = new M3TimePicker { Hour = 15, Minute = 5, Is24Hour = false };
        Assert.Equal("03:05 PM", tp.FormattedTime);

        tp.Is24Hour = true;
        Assert.Equal("15:05", tp.FormattedTime);
    }

    [Fact]
    public void Carousel_ClampsOutOfRangeIndex()
    {
        var carousel = new M3ExpressiveCarousel
        {
            ItemsSource =
            [
                new M3CarouselItem { Title = "One" },
                new M3CarouselItem { Title = "Two" }
            ]
        };
        Assert.Equal(0, carousel.ClampIndex(-5));
        Assert.Equal(1, carousel.ClampIndex(99));
    }

    [Fact]
    public void SnackbarHost_QueuesMultipleRequests()
    {
        var host = new M3SnackbarHost();
        host.Show("First");
        host.Show("Second");
        host.Show("Third");
        Assert.True(host.IsShowing);
        Assert.Equal(2, host.QueuedCount);

        host.DismissCurrent();
        Assert.Equal(1, host.QueuedCount);
        host.ClearQueue();
        Assert.False(host.IsShowing);
        Assert.Equal(0, host.QueuedCount);
    }

    [Fact]
    public void Button_SwitchingFromFilledToOutlined_ClearsFilledBackground()
    {
        var btn = new M3Button { Text = "Backward", Variant = M3ButtonVariant.Filled };
        btn.Variant = M3ButtonVariant.Outlined;

        var host = new Border();
        host.Resources["M3Primary"] = Brushes.Purple;
        host.Resources["M3Outline"] = Brushes.Gray;
        host.Resources["M3OutlineVariant"] = Brushes.Gray;
        host.Resources["M3OnSurface"] = Brushes.Black;
        host.Child = btn;

        var rootBorder = Assert.IsType<Border>(btn.Content);
        Assert.Equal(Brushes.Transparent, rootBorder.Background);

        btn.Variant = M3ButtonVariant.Text;
        Assert.Equal(Brushes.Transparent, rootBorder.Background);
    }

    [Fact]
    public void NavigationRail_DestinationRows_AreHitTestable()
    {
        var rail = new M3NavigationRail
        {
            ItemsSource =
            [
                new M3NavigationItem("Home", M3IconKind.Home, tag: "Home"),
                new M3NavigationItem("Actions", M3IconKind.Bolt, tag: "Actions")
            ]
        };

        var rowBorders = rail.GetLogicalDescendants()
            .OfType<StackPanel>()
            .SelectMany(p => p.Children.OfType<Border>())
            .Where(b => b.Height == 54.0)
            .ToList();

        Assert.Equal(2, rowBorders.Count);
        Assert.All(rowBorders, b => Assert.NotNull(b.Background));
    }

    [Fact]
    public void Badge_WithHostAndOverflowCount_ReservesNonClippingOverhang()
    {
        var badge = new M3Badge
        {
            Count = 1200,
            Content = new Border { Width = 24, Height = 24 }
        };

        Assert.Equal("999+", badge.DisplayText);
        var panel = Assert.IsType<Panel>(badge.Content);
        var childHost = Assert.IsType<Border>(panel.Children[0]);
        var badgePill = Assert.IsType<Border>(panel.Children[1]);

        Assert.Equal(new Thickness(0), badgePill.Margin);
        Assert.True(childHost.Margin.Top > 0);
        Assert.True(childHost.Margin.Right > 0);
    }

    [Fact]
    public void ButtonAndFab_StateLayer_FillFullContainerWithoutOuterPadding()
    {
        var btn = new M3Button
        {
            Text = "Danger",
            Variant = M3ButtonVariant.Danger,
            Size = M3ButtonSize.Medium
        };
        var rootBorder = Assert.IsType<Border>(btn.Content);
        Assert.Equal(new Thickness(0), rootBorder.Padding);

        var panel = rootBorder.GetLogicalDescendants().OfType<Panel>().First();
        var contentRow = Assert.IsType<StackPanel>(panel.Children[2]);
        Assert.True(contentRow.Margin.Left > 0);
        Assert.True(contentRow.Margin.Right > 0);

        var fab = new M3Fab { Text = "Create", IsExtended = true };
        var fabRoot = fab.GetLogicalDescendants().OfType<Border>().First();
        Assert.Equal(new Thickness(0), fabRoot.Padding);
    }

    [Fact]
    public void DatePicker_RangeHeader_UsesCleanEnDashWithoutMojibake()
    {
        var picker = new M3DatePicker
        {
            IsRangeMode = true,
            SelectedDate = new DateTime(2026, 12, 9),
            RangeEndDate = null
        };

        var header = picker.GetLogicalDescendants()
            .OfType<TextBlock>()
            .First(tb => Math.Abs(tb.FontSize - 24.0) < 0.01);

        Assert.Equal("Dec 9 \u2013 End", header.Text);
    }

    [Fact]
    public void SegmentedButton_RendersOuterOutlineAboveSegments()
    {
        var seg = new M3SegmentedButton
        {
            ItemsSource =
            [
                new M3ButtonGroupItem("Songs"),
                new M3ButtonGroupItem("Albums"),
                new M3ButtonGroupItem("Podcasts")
            ]
        };

        var frame = seg.GetLogicalDescendants().OfType<Border>().First();
        var panel = Assert.IsType<Panel>(frame.Child);
        Assert.Equal(2, panel.Children.Count);
        Assert.IsType<StackPanel>(panel.Children[0]);

        var outerOutline = Assert.IsType<Border>(panel.Children[1]);
        Assert.Equal(new Thickness(1), outerOutline.BorderThickness);
        Assert.False(outerOutline.IsHitTestVisible);
    }

    [Fact]
    public void Banner_ShowDismissAndToneSwitching_UpdateStateCleanly()
    {
        var banner = new M3Banner
        {
            Title = "Update",
            Message = "Ready",
            Tone = M3BannerTone.Info,
            IsDismissible = true
        };
        bool dismissedFired = false;
        banner.Dismissed += (_, _) => dismissedFired = true;

        Assert.True(banner.IsOpen);
        banner.Dismiss();
        Assert.False(banner.IsOpen);
        Assert.True(dismissedFired);

        banner.Tone = M3BannerTone.Error;
        banner.Show();
        Assert.True(banner.IsOpen);
        Assert.Equal(M3BannerTone.Error, banner.Tone);
    }

    [Fact]
    public void DataTable_SortingAndSelection_WorkWithNumericAndTextColumns()
    {
        var table = new M3DataTable
        {
            Columns =
            [
                new M3DataColumn("name", "Name", isNumeric: false),
                new M3DataColumn("score", "Score", isNumeric: true)
            ],
            Rows =
            [
                new M3DataRow(("name", "Beta"), ("score", "20")),
                new M3DataRow(("name", "Alpha"), ("score", "100")),
                new M3DataRow(("name", "Gamma"), ("score", "5"))
            ]
        };

        table.SortBy("score");
        Assert.Equal(M3SortDirection.Ascending, table.SortDirection);
        Assert.Equal("5", table.DisplayedRows[0].Cells["score"]);
        Assert.Equal("100", table.DisplayedRows[2].Cells["score"]);

        table.SortBy("score");
        Assert.Equal(M3SortDirection.Descending, table.SortDirection);
        Assert.Equal("100", table.DisplayedRows[0].Cells["score"]);

        table.SelectAll();
        Assert.Equal(3, table.SelectedRows.Count);
        table.ToggleRowSelection(table.DisplayedRows[0]);
        Assert.Equal(2, table.SelectedRows.Count);
        table.ClearSelection();
        Assert.Empty(table.SelectedRows);
    }

    [Fact]
    public void Accordion_SingleExpandMode_CollapsesSiblingExpanders()
    {
        var first = new M3Expander { Header = "One", IsExpanded = true };
        var second = new M3Expander { Header = "Two", IsExpanded = false };
        var third = new M3Expander { Header = "Three", IsExpanded = false };

        var accordion = new M3Accordion
        {
            AllowMultipleExpanded = false,
            UseSegmentedCorners = true,
            Items = [first, second, third]
        };

        Assert.True(first.IsExpanded);
        second.IsExpanded = true;
        Assert.False(first.IsExpanded);
        Assert.True(second.IsExpanded);
        Assert.False(third.IsExpanded);
        Assert.Equal(new CornerRadius(16, 16, 4, 4), first.CardCornerRadius);
        Assert.Equal(new CornerRadius(4, 4, 16, 16), third.CardCornerRadius);
    }

    [Fact]
    public void Stepper_NavigationAndClamp_UpdateActiveStepIndex()
    {
        var stepper = new M3Stepper
        {
            Orientation = Orientation.Horizontal,
            Steps =
            [
                new M3StepItem("First"),
                new M3StepItem("Second"),
                new M3StepItem("Third")
            ]
        };

        Assert.Equal(0, stepper.ActiveStepIndex);
        Assert.Equal(M3StepState.Active, stepper.GetEffectiveState(0));
        Assert.Equal(M3StepState.Pending, stepper.GetEffectiveState(1));

        stepper.NextStep();
        Assert.Equal(1, stepper.ActiveStepIndex);
        Assert.Equal(M3StepState.Completed, stepper.GetEffectiveState(0));
        Assert.Equal(M3StepState.Active, stepper.GetEffectiveState(1));

        stepper.GoToStep(99);
        Assert.Equal(2, stepper.ActiveStepIndex);
        stepper.PreviousStep();
        Assert.Equal(1, stepper.ActiveStepIndex);
    }

    [Fact]
    public void Avatar_ExtractsInitialsAndAvatarGroupLimitsVisibleCount()
    {
        Assert.Equal("AL", M3Avatar.ExtractInitials("Ada Lovelace"));
        Assert.Equal("MA", M3Avatar.ExtractInitials("Material"));
        Assert.Equal(string.Empty, M3Avatar.ExtractInitials("   "));

        var group = new M3AvatarGroup
        {
            MaxVisible = 3,
            Avatars =
            [
                new M3Avatar { DisplayName = "Ada Lovelace", Shape = M3ShapeKind.Circle },
                new M3Avatar { DisplayName = "Alan Turing", Shape = M3ShapeKind.Cookie8 },
                new M3Avatar { DisplayName = "Grace Hopper" },
                new M3Avatar { DisplayName = "Donald Knuth" },
                new M3Avatar { DisplayName = "Barbara Liskov" }
            ]
        };

        Assert.Equal(2, group.OverflowCount);
        var row = group.GetLogicalDescendants().OfType<StackPanel>().First();
        Assert.Equal(4, row.Children.Count); // 3 visible + 1 overflow badge
    }

    [Fact]
    public void Skeleton_ConfiguresVariantAndLineCount()
    {
        var skeleton = new M3Skeleton
        {
            Variant = M3SkeletonVariant.Text,
            LineCount = 3,
            IsAnimating = false
        };

        Assert.Equal(M3SkeletonVariant.Text, skeleton.Variant);
        Assert.Equal(3, skeleton.LineCount);
        Assert.False(skeleton.IsAnimating);
    }

    [Fact]
    public void PullToRefresh_ThresholdAndRefreshLifecycle_TransitionStates()
    {
        var ptr = new M3PullToRefreshIndicator { Threshold = 72.0 };
        bool refreshFired = false;
        ptr.RefreshRequested += (_, _) => refreshFired = true;

        Assert.Equal(M3PullToRefreshState.Idle, ptr.RefreshState);

        ptr.SetPullDistance(36.0);
        Assert.Equal(M3PullToRefreshState.Pulling, ptr.RefreshState);
        Assert.Equal(0.5, ptr.PullProgress, 3);

        ptr.SetPullDistance(80.0);
        Assert.Equal(M3PullToRefreshState.Ready, ptr.RefreshState);

        ptr.TriggerRefresh();
        Assert.True(refreshFired);
        Assert.True(ptr.IsRefreshing);
        Assert.Equal(M3PullToRefreshState.Refreshing, ptr.RefreshState);

        ptr.CompleteRefresh();
        Assert.False(ptr.IsRefreshing);
        Assert.Equal(M3PullToRefreshState.Idle, ptr.RefreshState);
    }

    [Fact]
    public void BottomSheet_CloseButtonClick_ClosesSheet()
    {
        var sheet = new M3BottomSheet { Header = "Share Component", IsOpen = true };
        Assert.True(sheet.IsOpen);

        var closeBtn = sheet.GetLogicalDescendants()
            .OfType<M3IconButton>()
            .First(b => b.IconKind == M3IconKind.Close);

        closeBtn.InvokeClick();
        Assert.False(sheet.IsOpen);
    }

    [Fact]
    public void ScrollGuard_DisablesScrollChainingOnNestedScrollControls()
    {
        var rail = new M3NavigationRail();
        var railScroll = Assert.Single(rail.GetLogicalDescendants().OfType<ScrollViewer>());
        Assert.False(railScroll.IsScrollChainingEnabled);

        var drawer = new M3NavigationDrawer();
        var drawerScroll = Assert.Single(drawer.GetLogicalDescendants().OfType<ScrollViewer>());
        Assert.False(drawerScroll.IsScrollChainingEnabled);

        var table = new M3DataTable();
        var tableScroll = Assert.Single(table.GetLogicalDescendants().OfType<ScrollViewer>());
        Assert.False(tableScroll.IsScrollChainingEnabled);

        var standalone = new ScrollViewer();
        Assert.True(standalone.IsScrollChainingEnabled);
        M3ScrollGuard.SetIsolateWheel(standalone, true);
        Assert.False(standalone.IsScrollChainingEnabled);
    }

    [Fact]
    public void FloatingToolbarAndShadowedControls_DoNotClipOwnBoxShadows()
    {
        var toolbar = new M3Toolbar { Variant = M3ToolbarVariant.Floating };
        Assert.False(toolbar.ClipToBounds);
        var outerStack = Assert.IsType<StackPanel>(toolbar.Content);
        Assert.True(outerStack.Margin.Left > 0);
        Assert.True(outerStack.Margin.Bottom > 0);

        var fab = new M3Fab();
        var fabRoot = fab.GetLogicalDescendants().OfType<Border>().First();
        Assert.False(fabRoot.ClipToBounds);

        var btn = new M3Button { Variant = M3ButtonVariant.Elevated };
        var btnRoot = Assert.IsType<Border>(btn.Content);
        Assert.False(btnRoot.ClipToBounds);

        var card = new M3Card { Variant = M3CardVariant.Elevated };
        var cardRoot = Assert.IsType<Border>(card.Content);
        Assert.False(cardRoot.ClipToBounds);

        var chip = new M3Chip { Variant = M3ChipVariant.Assist };
        var chipRoot = chip.GetLogicalDescendants().OfType<Border>().First();
        Assert.False(chipRoot.ClipToBounds);
    }

    [Fact]
    public void TextInputs_UseChromelessInnerTextBoxClass()
    {
        var field = new M3TextField { Label = "Release Notes", AcceptsReturn = true };
        var fieldTb = Assert.Single(field.GetLogicalDescendants().OfType<TextBox>());
        Assert.Contains("m3-bare", fieldTb.Classes);

        var searchBar = new M3SearchBar();
        var barTb = Assert.Single(searchBar.GetLogicalDescendants().OfType<TextBox>());
        Assert.Contains("m3-bare", barTb.Classes);

        var searchView = new M3SearchView();
        var viewTb = Assert.Single(searchView.GetLogicalDescendants().OfType<TextBox>());
        Assert.Contains("m3-bare", viewTb.Classes);
    }

    [Fact]
    public void ObservableCollection_LiveMutations_UpdateCollectionControls()
    {
        var rows = new ObservableCollection<M3DataRow>
        {
            new(("name", "One"), ("val", "1"))
        };
        var table = new M3DataTable
        {
            Columns = [new M3DataColumn("name", "Name"), new M3DataColumn("val", "Val", isNumeric: true)],
            Rows = rows
        };
        Assert.Single(table.DisplayedRows);
        rows.Add(new M3DataRow(("name", "Two"), ("val", "2")));
        Assert.Equal(2, table.DisplayedRows.Count);
        rows.RemoveAt(0);
        Assert.Single(table.DisplayedRows);

        var avatars = new ObservableCollection<M3Avatar>
        {
            new() { DisplayName = "Ada Lovelace" },
            new() { DisplayName = "Alan Turing" }
        };
        var group = new M3AvatarGroup { MaxVisible = 2, Avatars = avatars };
        Assert.Equal(0, group.OverflowCount);
        avatars.Add(new M3Avatar { DisplayName = "Grace Hopper" });
        Assert.Equal(1, group.OverflowCount);
        var groupRow = group.GetLogicalDescendants().OfType<StackPanel>().First();
        Assert.Equal(3, groupRow.Children.Count); // 2 visible + "+1"

        var navItems = new ObservableCollection<M3NavigationItem>
        {
            new("Home", M3IconKind.Home)
        };
        var rail = new M3NavigationRail { ItemsSource = navItems };
        navItems.Add(new M3NavigationItem("Settings", M3IconKind.Settings));
        var rowCount = rail.GetLogicalDescendants()
            .OfType<StackPanel>()
            .SelectMany(p => p.Children.OfType<Border>())
            .Count(b => b.Height == 54.0);
        Assert.Equal(2, rowCount);
    }

    [Fact]
    public void Stepper_MutatingStepItemState_RefreshesWithoutReassigningSteps()
    {
        var steps = new ObservableCollection<M3StepItem>
        {
            new("Step 1"),
            new("Step 2"),
            new("Step 3")
        };
        var stepper = new M3Stepper { Steps = steps, ActiveStepIndex = 0 };
        Assert.Equal(M3StepState.Pending, stepper.GetEffectiveState(1));

        steps[1].State = M3StepState.Error;
        Assert.Equal(M3StepState.Error, stepper.GetEffectiveState(1));

        steps[1].State = null;
        Assert.Equal(M3StepState.Pending, stepper.GetEffectiveState(1));

        steps.Add(new M3StepItem("Step 4"));
        stepper.GoToStep(3);
        Assert.Equal(3, stepper.ActiveStepIndex);
    }

    [Fact]
    public void RichTooltip_PopupDisablesLightDismissAndReservesShadowPadding()
    {
        var tip = new M3Tooltip
        {
            Title = "Material 3 Rich Tooltip",
            SupportingText = "Details"
        };

        var popup = Assert.Single(tip.GetLogicalDescendants().OfType<Popup>());
        Assert.False(popup.IsLightDismissEnabled);

        var popupSurface = Assert.IsType<Border>(popup.Child);
        Assert.Equal(Brushes.Transparent, popupSurface.Background);
        Assert.True(popupSurface.Padding.Left > 0);
        Assert.True(popupSurface.Padding.Bottom > 0);
    }
}
