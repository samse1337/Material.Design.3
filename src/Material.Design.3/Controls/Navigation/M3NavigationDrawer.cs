using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Navigation Drawer (Standard or Modal) supporting section headers,
/// dividers, active capsule indicator pill, badges, and spring slide animation when modal.
/// </summary>
public sealed class M3NavigationDrawer : ContentControl
{
    public static readonly StyledProperty<IList<M3NavigationItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, IList<M3NavigationItem>?>(nameof(ItemsSource));

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsModalProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, bool>(nameof(IsModal), false);

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, bool>(nameof(IsOpen), true, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public static readonly StyledProperty<string?> HeaderProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, string?>(nameof(Header));

    public static readonly StyledProperty<double> DrawerWidthProperty =
        AvaloniaProperty.Register<M3NavigationDrawer, double>(nameof(DrawerWidth), 288.0);

    public IList<M3NavigationItem>? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public bool IsModal
    {
        get => GetValue(IsModalProperty);
        set => SetValue(IsModalProperty, value);
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public double DrawerWidth
    {
        get => GetValue(DrawerWidthProperty);
        set => SetValue(DrawerWidthProperty, value);
    }

    private sealed record DrawerRow(Border Pill, Border StateLayer, M3Icon Icon, TextBlock Label, TextBlock Badge);

    private readonly Panel _rootPanel;
    private readonly Border _scrim;
    private readonly Border _drawer;
    private readonly TextBlock _headerBlock;
    private readonly StackPanel _itemsHost;
    private readonly List<DrawerRow> _rows = [];
    private readonly M3CollectionObserver _itemsObserver;
    private readonly M3SpringSolver _openSolver = new(1, 0.78, 460);
    private readonly TranslateTransform _translate = new(0, 0);
    private readonly M3VsyncLoop _loop;

    public M3NavigationDrawer()
    {
        _scrim = new Border { Opacity = 0, IsVisible = false, IsHitTestVisible = true };
        _scrim.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Scrim"));
        _scrim.PointerPressed += (_, e) =>
        {
            if (IsModal && IsOpen)
            {
                IsOpen = false;
                e.Handled = true;
            }
        };

        _headerBlock = new TextBlock
        {
            FontSize = 16,
            FontWeight = FontWeight.SemiBold,
            Margin = new Thickness(16, 12, 16, 8),
            IsVisible = false
        };
        _headerBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _itemsHost = new StackPanel { Spacing = 2, Margin = new Thickness(12, 8) };
        var contentStack = new StackPanel { Children = { _headerBlock, _itemsHost } };

        var drawerScroll = new ScrollViewer { Content = contentStack };
        _drawer = new Border
        {
            Width = DrawerWidth,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Stretch,
            CornerRadius = new CornerRadius(0, 16, 16, 0),
            BorderThickness = new Thickness(0, 0, 1, 0),
            RenderTransform = _translate,
            Child = drawerScroll
        };
        _drawer.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));
        _drawer.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        _drawer.PointerPressed += (_, e) => e.Handled = true;
        M3ScrollGuard.IsolateWheel(drawerScroll, _drawer);

        _rootPanel = new Panel { Children = { _scrim, _drawer } };
        M3ScrollGuard.BlockWheelPropagation(_rootPanel, () => IsModal && IsOpen);
        base.Content = _rootPanel;
        _itemsObserver = new M3CollectionObserver(Rebuild);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _itemsObserver.Reattach();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _itemsObserver.Detach();
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            _itemsObserver.Attach(ItemsSource);
            Rebuild();
        }
        else if (change.Property == SelectedIndexProperty)
            UpdateStates();
        else if (change.Property == HeaderProperty)
        {
            _headerBlock.Text = Header ?? string.Empty;
            _headerBlock.IsVisible = !string.IsNullOrWhiteSpace(Header);
        }
        else if (change.Property == DrawerWidthProperty)
            _drawer.Width = DrawerWidth;
        else if (change.Property == IsModalProperty || change.Property == IsOpenProperty)
            SyncOpenState();
    }

    private void Rebuild()
    {
        _itemsHost.Children.Clear();
        _rows.Clear();
        if (ItemsSource is not { Count: > 0 } items) return;

        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            var item = items[i];

            if (item.PrecededByDivider)
                _itemsHost.Children.Add(new M3Divider { Margin = new Thickness(12, 8) });

            if (!string.IsNullOrWhiteSpace(item.SectionHeader))
            {
                var sec = new TextBlock
                {
                    Text = item.SectionHeader,
                    FontSize = 12,
                    FontWeight = FontWeight.SemiBold,
                    Margin = new Thickness(16, 10, 16, 4)
                };
                sec.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
                _itemsHost.Children.Add(sec);
            }

            var stateLayer = M3StateLayerHelper.Create(new CornerRadius(28));
            stateLayer.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3OnSurface"));

            var ripple = new M3RippleLayer { ClipCornerRadius = new CornerRadius(28) };
            ripple.Bind(M3RippleLayer.RippleBrushProperty, this.GetResourceObservable("M3OnSurface"));

            var icon = new M3Icon { Kind = item.IconKind, Size = 20, VerticalAlignment = VerticalAlignment.Center };
            var label = new TextBlock { Text = item.Label, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
            var badge = new TextBlock
            {
                Text = item.BadgeCount?.ToString() ?? string.Empty,
                FontSize = 12,
                FontWeight = FontWeight.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                IsVisible = item.BadgeCount.HasValue
            };

            var grid = new Grid
            {
                ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
                Margin = new Thickness(16, 0),
                Children = { icon, label, badge }
            };
            Grid.SetColumn(label, 1);
            label.Margin = new Thickness(12, 0);
            Grid.SetColumn(badge, 2);

            var pill = new Border
            {
                Height = 52,
                Background = Brushes.Transparent,
                CornerRadius = new CornerRadius(26),
                ClipToBounds = true,
                Cursor = M3Cursors.Hand,
                Child = new Panel { Children = { stateLayer, ripple, grid } }
            };
            ripple.HostControl = pill;

            pill.PointerEntered += (_, _) => stateLayer.Opacity = 0.08;
            pill.PointerExited += (_, _) => stateLayer.Opacity = 0.0;
            pill.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(pill).Properties.IsLeftButtonPressed) return;
                SelectedIndex = idx;
                item.Command?.Execute(item.Tag);
                if (IsModal) IsOpen = false;
            };

            _rows.Add(new DrawerRow(pill, stateLayer, icon, label, badge));
            _itemsHost.Children.Add(pill);
        }

        UpdateStates();
    }

    private void UpdateStates()
    {
        for (int i = 0; i < _rows.Count; i++)
        {
            bool sel = i == SelectedIndex;
            var row = _rows[i];
            row.Icon.IsFilled = sel;
            M3BrushBind.SetResource(row.Pill, Border.BackgroundProperty, this, sel ? "M3SecondaryContainer" : null, Brushes.Transparent);

            string fgKey = sel ? "M3OnSecondaryContainer" : "M3OnSurfaceVariant";
            M3BrushBind.SetResource(row.Icon, M3Icon.ForegroundProperty, this, fgKey);
            M3BrushBind.SetResource(row.Label, TextBlock.ForegroundProperty, this, sel ? "M3OnSecondaryContainer" : "M3OnSurface");
            row.Label.FontWeight = sel ? FontWeight.SemiBold : FontWeight.Medium;
            M3BrushBind.SetResource(row.Badge, TextBlock.ForegroundProperty, this, fgKey);
        }
    }

    private void SyncOpenState()
    {
        if (!IsModal)
        {
            _scrim.IsVisible = false;
            IsVisible = IsOpen;
            _translate.X = 0;
            return;
        }

        _scrim.IsVisible = true;
        if (IsOpen)
        {
            IsVisible = true;
            _openSolver.ConfigureForCurrentScheme(0.76, 460, 0.92, 820);
            if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
            {
                _openSolver.Snap(0.0);
                _openSolver.SetTarget(1.0);
                _loop.Start();
            }
            else
            {
                _openSolver.Snap(1.0);
                ApplyAnim(1.0);
            }
        }
        else
        {
            if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
            {
                _openSolver.ConfigureForCurrentScheme(0.92, 860, 0.95, 1050);
                _openSolver.SetTarget(0.0);
                _loop.Start();
            }
            else
            {
                IsVisible = false;
            }
        }
    }

    private void ApplyAnim(double v)
    {
        _scrim.Opacity = Math.Clamp(v, 0, 1);
        _translate.X = -DrawerWidth * (1.0 - v);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _openSolver.Step(dt);
        ApplyAnim(_openSolver.Value);
        if (!moving && !IsOpen && IsModal)
            IsVisible = false;
        return moving;
    }
}
