using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public sealed record M3SearchSuggestion(string Title, string Subtitle, M3IconKind IconKind = M3IconKind.Search, object? Tag = null);

/// <summary>
/// Official Material Design 3 Expandable SearchView with live filtered suggestion list,
/// back navigation button, clear button, and spring expand/collapse transition.
/// </summary>
public sealed class M3SearchView : Control
{
    public static readonly StyledProperty<string?> QueryProperty =
        AvaloniaProperty.Register<M3SearchView, string?>(nameof(Query), default, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<IList<M3SearchSuggestion>?> SuggestionsProperty =
        AvaloniaProperty.Register<M3SearchView, IList<M3SearchSuggestion>?>(nameof(Suggestions));

    public static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<M3SearchView, bool>(nameof(IsExpanded), false, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string> PlaceholderTextProperty =
        AvaloniaProperty.Register<M3SearchView, string>(nameof(PlaceholderText), "Search components...");

    public string? Query
    {
        get => GetValue(QueryProperty);
        set => SetValue(QueryProperty, value);
    }

    public IList<M3SearchSuggestion>? Suggestions
    {
        get => GetValue(SuggestionsProperty);
        set => SetValue(SuggestionsProperty, value);
    }

    public bool IsExpanded
    {
        get => GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public string PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public event EventHandler<M3SearchSuggestion>? SuggestionSelected;

    private readonly Border _container;
    private readonly Border _collapsedPill;
    private readonly TextBlock _collapsedHint;
    private readonly StackPanel _expandedPanel;
    private readonly TextBox _input;
    private readonly M3IconButton _clearBtn;
    private readonly StackPanel _resultsHost;
    private readonly M3CollectionObserver _suggestionsObserver;
    private readonly M3SpringSolver _expandSolver = new(0, 0.78, 480);
    private readonly M3VsyncLoop _loop;
    private bool _syncing;

    public M3SearchView()
    {
        _collapsedHint = new TextBlock { Text = PlaceholderText, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        _collapsedHint.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        var collapsedIcon = new M3Icon { Kind = M3IconKind.Search, Size = 20, VerticalAlignment = VerticalAlignment.Center };
        collapsedIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _collapsedPill = new Border
        {
            Height = 52,
            CornerRadius = new CornerRadius(26),
            Padding = new Thickness(18, 0),
            Cursor = M3Cursors.Hand,
            Child = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 12,
                Children = { collapsedIcon, _collapsedHint }
            }
        };
        _collapsedPill.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _collapsedPill.PointerPressed += (_, _) => IsExpanded = true;

        var backBtn = new M3IconButton { IconKind = M3IconKind.ArrowBack, ButtonSize = 36, IconSize = 20 };
        backBtn.Click += (_, _) => IsExpanded = false;

        _input = new TextBox
        {
            Classes = { "m3-bare" },
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            FontSize = 14.5,
            PlaceholderText = PlaceholderText,
            VerticalAlignment = VerticalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center
        };
        _input.Bind(TextBox.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));
        _input.Bind(TextBox.CaretBrushProperty, this.GetResourceObservable("M3Primary"));
        _input.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty && !_syncing)
            {
                _syncing = true;
                Query = _input.Text;
                _syncing = false;
                RebuildResults();
            }
        };

        _clearBtn = new M3IconButton { IconKind = M3IconKind.Close, ButtonSize = 32, IconSize = 18, IsVisible = false };
        _clearBtn.Click += (_, _) =>
        {
            Query = string.Empty;
            _input.Focus();
        };

        var headerRow = new Grid
        {
            Height = 56,
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Margin = new Thickness(10, 0),
            Children = { backBtn, _input, _clearBtn }
        };
        Grid.SetColumn(_input, 1);
        _input.Margin = new Thickness(8, 0);
        Grid.SetColumn(_clearBtn, 2);

        _resultsHost = new StackPanel { Spacing = 2, Margin = new Thickness(8, 4, 8, 10) };

        var resultsScroll = new ScrollViewer { MaxHeight = 260, Content = _resultsHost };
        M3ScrollGuard.IsolateWheel(resultsScroll, alwaysContain: true);

        _expandedPanel = new StackPanel
        {
            IsVisible = false,
            Children =
            {
                headerRow,
                new M3Divider(),
                resultsScroll
            }
        };

        _container = new Border
        {
            CornerRadius = new CornerRadius(26),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = new Panel { Children = { _collapsedPill, _expandedPanel } }
        };
        _container.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _container.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));

        VisualChildren.Add(_container);
        LogicalChildren.Add(_container);
        _suggestionsObserver = new M3CollectionObserver(RebuildResults);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _container.Measure(availableSize);
        return _container.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _container.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _suggestionsObserver.Reattach();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _suggestionsObserver.Detach();
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsExpandedProperty)
        {
            SyncExpand();
        }
        else if (change.Property == QueryProperty && !_syncing)
        {
            _syncing = true;
            _input.Text = Query ?? string.Empty;
            _syncing = false;
            RebuildResults();
        }
        else if (change.Property == SuggestionsProperty)
        {
            _suggestionsObserver.Attach(Suggestions);
            RebuildResults();
        }
        else if (change.Property == PlaceholderTextProperty)
        {
            _collapsedHint.Text = PlaceholderText;
            _input.PlaceholderText = PlaceholderText;
        }
    }

    private void SyncExpand()
    {
        _collapsedPill.IsVisible = !IsExpanded;
        _expandedPanel.IsVisible = IsExpanded;
        _container.CornerRadius = new CornerRadius(IsExpanded ? 24 : 26);
        _container.BoxShadow = IsExpanded ? BoxShadows.Parse("0 8 24 0 #32000000") : default;
        if (IsExpanded)
        {
            RebuildResults();
            _input.Focus();
            _expandSolver.ConfigureForCurrentScheme(0.76, 480, 0.92, 860);
            _expandSolver.Snap(0.88);
            _expandSolver.SetTarget(1.0);
            _loop.Start();
        }
        InvalidateMeasure();
    }

    private void RebuildResults()
    {
        _resultsHost.Children.Clear();
        string q = (Query ?? string.Empty).Trim();
        _clearBtn.IsVisible = q.Length > 0;

        if (Suggestions is null) return;
        var filtered = string.IsNullOrEmpty(q)
            ? Suggestions.Take(6)
            : Suggestions.Where(s =>
                s.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                || s.Subtitle.Contains(q, StringComparison.OrdinalIgnoreCase)).Take(8);

        bool any = false;
        foreach (var item in filtered)
        {
            any = true;
            var row = new M3ListItem
            {
                LeadingIcon = item.IconKind,
                Headline = item.Title,
                SupportingText = item.Subtitle
            };
            var captured = item;
            row.Click += (_, _) =>
            {
                Query = captured.Title;
                IsExpanded = false;
                SuggestionSelected?.Invoke(this, captured);
            };
            _resultsHost.Children.Add(row);
        }

        if (!any)
        {
            var empty = new TextBlock
            {
                Text = "No matching components",
                FontSize = 13,
                Margin = new Thickness(16, 12)
            };
            empty.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
            _resultsHost.Children.Add(empty);
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _expandSolver.Step(dt);
        _expandedPanel.Opacity = Math.Clamp(_expandSolver.Value, 0, 1);
        return moving;
    }
}
