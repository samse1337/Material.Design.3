using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Badge (6dp small dot or 16dp pill count badge with 999+ clamp)
/// with spring pop-in animation when count or visibility changes.
/// </summary>
public sealed class M3Badge : ContentControl
{
    public static readonly StyledProperty<int?> CountProperty =
        AvaloniaProperty.Register<M3Badge, int?>(nameof(Count));

    public static readonly StyledProperty<int> MaxCountProperty =
        AvaloniaProperty.Register<M3Badge, int>(nameof(MaxCount), 999);

    public static readonly StyledProperty<bool> IsDotProperty =
        AvaloniaProperty.Register<M3Badge, bool>(nameof(IsDot), false);

    public static readonly StyledProperty<bool> IsBadgeVisibleProperty =
        AvaloniaProperty.Register<M3Badge, bool>(nameof(IsBadgeVisible), true);

    public static readonly StyledProperty<IBrush?> BadgeBackgroundProperty =
        AvaloniaProperty.Register<M3Badge, IBrush?>(nameof(BadgeBackground));

    public static readonly StyledProperty<IBrush?> BadgeForegroundProperty =
        AvaloniaProperty.Register<M3Badge, IBrush?>(nameof(BadgeForeground));

    public int? Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public int MaxCount
    {
        get => GetValue(MaxCountProperty);
        set => SetValue(MaxCountProperty, value);
    }

    public bool IsDot
    {
        get => GetValue(IsDotProperty);
        set => SetValue(IsDotProperty, value);
    }

    public bool IsBadgeVisible
    {
        get => GetValue(IsBadgeVisibleProperty);
        set => SetValue(IsBadgeVisibleProperty, value);
    }

    public IBrush? BadgeBackground
    {
        get => GetValue(BadgeBackgroundProperty);
        set => SetValue(BadgeBackgroundProperty, value);
    }

    public IBrush? BadgeForeground
    {
        get => GetValue(BadgeForegroundProperty);
        set => SetValue(BadgeForegroundProperty, value);
    }

    public string DisplayText => FormatCount(Count, MaxCount);

    private readonly Border _badgePill;
    private readonly TextBlock _badgeText;
    private readonly Border _childHost;
    private readonly M3SpringSolver _scaleSolver = new(1.0, 0.54, 720);
    private readonly ScaleTransform _scaleTransform = new(1, 1);
    private readonly M3VsyncLoop _loop;

    public M3Badge()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _childHost = new Border();
        _badgeText = new TextBlock
        {
            FontSize = 10.5,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        _badgePill = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            IsHitTestVisible = false,
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = _scaleTransform,
            Child = _badgeText
        };
        M3BrushBind.SetResource(_badgePill, Border.BackgroundProperty, this, "M3Error");
        M3BrushBind.SetResource(_badgeText, TextBlock.ForegroundProperty, this, "M3OnError");

        base.Content = new Panel { Children = { _childHost, _badgePill } };
        _loop = new M3VsyncLoop(this, OnFrame);
        SyncBadgeVisual(pop: false);
    }

    public static string FormatCount(int? count, int maxCount)
    {
        if (!count.HasValue) return string.Empty;
        int val = Math.Max(0, count.Value);
        int cap = Math.Max(1, maxCount);
        return val > cap
            ? $"{cap.ToString(CultureInfo.InvariantCulture)}+"
            : val.ToString(CultureInfo.InvariantCulture);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && change.NewValue is not Panel)
        {
            var userContent = change.NewValue;
            base.Content = _childHost.Parent;
            _childHost.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
            SyncBadgeVisual(pop: false);
        }
        else if (change.Property == CountProperty || change.Property == MaxCountProperty || change.Property == IsDotProperty || change.Property == IsBadgeVisibleProperty)
        {
            SyncBadgeVisual(pop: TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible);
        }
        else if (change.Property == BadgeBackgroundProperty)
        {
            M3BrushBind.SetResource(_badgePill, Border.BackgroundProperty, this, BadgeBackground is null ? "M3Error" : null, BadgeBackground);
        }
        else if (change.Property == BadgeForegroundProperty)
        {
            M3BrushBind.SetResource(_badgeText, TextBlock.ForegroundProperty, this, BadgeForeground is null ? "M3OnError" : null, BadgeForeground);
        }
    }

    private void SyncBadgeVisual(bool pop)
    {
        bool show = IsBadgeVisible && (IsDot || Count.HasValue);
        _badgePill.IsVisible = show;

        bool hasHost = _childHost.Child is not null;
        if (IsDot)
        {
            _badgePill.Width = 6;
            _badgePill.Height = 6;
            _badgePill.MinWidth = 6;
            _badgePill.CornerRadius = new CornerRadius(3);
            _badgePill.Padding = new Thickness(0);
            _badgePill.Margin = new Thickness(0);
            _childHost.Margin = show && hasHost ? new Thickness(0, 2, 2, 0) : new Thickness(0);
            _badgeText.IsVisible = false;
        }
        else
        {
            _badgePill.Width = double.NaN;
            _badgePill.Height = 16;
            _badgePill.MinWidth = 16;
            _badgePill.CornerRadius = new CornerRadius(8);
            _badgePill.Padding = new Thickness(4.5, 0);
            _badgePill.Margin = new Thickness(0);
            _childHost.Margin = show && hasHost ? new Thickness(0, 5, 10, 0) : new Thickness(0);
            _badgeText.IsVisible = true;
            _badgeText.Text = DisplayText;
        }

        if (show && pop)
        {
            _scaleSolver.ConfigureForCurrentScheme(0.52, 760, 0.90, 1100);
            _scaleSolver.Snap(0.45);
            _scaleSolver.SetTarget(1.0);
            _loop.Start();
        }
        else
        {
            _scaleSolver.Snap(1.0);
            _scaleTransform.ScaleX = 1.0;
            _scaleTransform.ScaleY = 1.0;
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _scaleSolver.Step(dt);
        double s = Math.Max(0.1, _scaleSolver.Value);
        _scaleTransform.ScaleX = s;
        _scaleTransform.ScaleY = s;
        return moving;
    }
}
