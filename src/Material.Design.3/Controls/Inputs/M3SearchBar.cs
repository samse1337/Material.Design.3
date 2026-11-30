using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 56dp Pill SearchBar with leading icon, query binding,
/// built-in clear button, trailing content slot, and Submitted event.
/// </summary>
public sealed class M3SearchBar : Control
{
    public static readonly StyledProperty<string?> QueryProperty =
        AvaloniaProperty.Register<M3SearchBar, string?>(nameof(Query), default, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string> PlaceholderTextProperty =
        AvaloniaProperty.Register<M3SearchBar, string>(nameof(PlaceholderText), "Search Material 3...");

    public static readonly StyledProperty<M3IconKind> LeadingIconProperty =
        AvaloniaProperty.Register<M3SearchBar, M3IconKind>(nameof(LeadingIcon), M3IconKind.Search);

    public static readonly StyledProperty<object?> TrailingContentProperty =
        AvaloniaProperty.Register<M3SearchBar, object?>(nameof(TrailingContent));

    public string? Query
    {
        get => GetValue(QueryProperty);
        set => SetValue(QueryProperty, value);
    }

    public string PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public M3IconKind LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    public object? TrailingContent
    {
        get => GetValue(TrailingContentProperty);
        set => SetValue(TrailingContentProperty, value);
    }

    public event EventHandler<string>? Submitted;

    private readonly Border _pill;
    private readonly M3Icon _leadingIcon;
    private readonly TextBox _input;
    private readonly M3IconButton _clearBtn;
    private readonly ContentControl _trailingHost;
    private bool _syncing;

    public M3SearchBar()
    {
        _leadingIcon = new M3Icon { Kind = LeadingIcon, Size = 20, VerticalAlignment = VerticalAlignment.Center };
        _leadingIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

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
        _input.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter)
                Submitted?.Invoke(this, Query ?? string.Empty);
        };
        _clearBtn = new M3IconButton { IconKind = M3IconKind.Close, ButtonSize = 32, IconSize = 16, IsVisible = false };
        _clearBtn.Click += (_, _) =>
        {
            Query = string.Empty;
            _input.Focus();
        };

        _input.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty && !_syncing)
            {
                _syncing = true;
                Query = _input.Text;
                _syncing = false;
                _clearBtn.IsVisible = !string.IsNullOrEmpty(Query);
            }
        };

        _trailingHost = new ContentControl { VerticalAlignment = VerticalAlignment.Center };

        var row = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto,Auto"),
            Margin = new Thickness(18, 0, 12, 0),
            Children = { _leadingIcon, _input, _clearBtn, _trailingHost }
        };
        Grid.SetColumn(_input, 1);
        _input.Margin = new Thickness(12, 0);
        Grid.SetColumn(_clearBtn, 2);
        Grid.SetColumn(_trailingHost, 3);

        _pill = new Border
        {
            Height = 52,
            CornerRadius = new CornerRadius(26),
            BorderThickness = new Thickness(1),
            Child = row
        };
        _pill.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _pill.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        _pill.PointerPressed += (_, _) => _input.Focus();

        VisualChildren.Add(_pill);
        LogicalChildren.Add(_pill);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _pill.Measure(availableSize);
        return _pill.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _pill.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == QueryProperty && !_syncing)
        {
            _syncing = true;
            _input.Text = Query ?? string.Empty;
            _syncing = false;
            _clearBtn.IsVisible = !string.IsNullOrEmpty(Query);
        }
        else if (change.Property == PlaceholderTextProperty)
            _input.PlaceholderText = PlaceholderText;
        else if (change.Property == LeadingIconProperty)
            _leadingIcon.Kind = LeadingIcon;
        else if (change.Property == TrailingContentProperty)
            _trailingHost.Content = TrailingContent;
    }
}
