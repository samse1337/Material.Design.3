using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3TextFieldVariant
{
    Outlined,
    Filled
}

/// <summary>
/// Official Material Design 3 TextField supporting both Filled and Outlined variants,
/// spring-animated floating label, leading/trailing icons, prefix/suffix, supporting &amp; error messages,
/// live character counter, and built-in password visibility toggle.
/// </summary>
public sealed class M3TextField : Control
{
    public static readonly StyledProperty<M3TextFieldVariant> VariantProperty =
        AvaloniaProperty.Register<M3TextField, M3TextFieldVariant>(nameof(Variant), M3TextFieldVariant.Outlined);

    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(Text), default, defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(Label));

    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(PlaceholderText));

    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(SupportingText));

    public static readonly StyledProperty<string?> ErrorTextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(ErrorText));

    public static readonly StyledProperty<bool> IsErrorProperty =
        AvaloniaProperty.Register<M3TextField, bool>(nameof(IsError), false);

    public static readonly StyledProperty<string?> PrefixTextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(PrefixText));

    public static readonly StyledProperty<string?> SuffixTextProperty =
        AvaloniaProperty.Register<M3TextField, string?>(nameof(SuffixText));

    public static readonly StyledProperty<M3IconKind?> LeadingIconProperty =
        AvaloniaProperty.Register<M3TextField, M3IconKind?>(nameof(LeadingIcon));

    public static readonly StyledProperty<M3IconKind?> TrailingIconProperty =
        AvaloniaProperty.Register<M3TextField, M3IconKind?>(nameof(TrailingIcon));

    public static readonly StyledProperty<int> MaxLengthProperty =
        AvaloniaProperty.Register<M3TextField, int>(nameof(MaxLength), 0);

    public static readonly StyledProperty<bool> IsPasswordProperty =
        AvaloniaProperty.Register<M3TextField, bool>(nameof(IsPassword), false);

    public static readonly StyledProperty<bool> AcceptsReturnProperty =
        AvaloniaProperty.Register<M3TextField, bool>(nameof(AcceptsReturn), false);

    public M3TextFieldVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public bool IsError
    {
        get => GetValue(IsErrorProperty);
        set => SetValue(IsErrorProperty, value);
    }

    public string? PrefixText
    {
        get => GetValue(PrefixTextProperty);
        set => SetValue(PrefixTextProperty, value);
    }

    public string? SuffixText
    {
        get => GetValue(SuffixTextProperty);
        set => SetValue(SuffixTextProperty, value);
    }

    public M3IconKind? LeadingIcon
    {
        get => GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    public M3IconKind? TrailingIcon
    {
        get => GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }

    public int MaxLength
    {
        get => GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    public bool IsPassword
    {
        get => GetValue(IsPasswordProperty);
        set => SetValue(IsPasswordProperty, value);
    }

    public bool AcceptsReturn
    {
        get => GetValue(AcceptsReturnProperty);
        set => SetValue(AcceptsReturnProperty, value);
    }

    public event EventHandler? TrailingIconClick;

    private readonly StackPanel _outerStack;
    private readonly Border _boxBorder;
    private readonly Border _filledBottomLine;
    private readonly M3Icon _leadingIcon;
    private readonly TextBlock _floatingLabel;
    private readonly TextBlock _prefixBlock;
    private readonly TextBox _innerTextBox;
    private readonly TextBlock _suffixBlock;
    private readonly M3IconButton _trailingBtn;
    private readonly TextBlock _helperBlock;
    private readonly TextBlock _counterBlock;
    private readonly Grid _helperRow;

    private readonly M3SpringSolver _labelSolver = new(0.0, 0.78, 520);
    private readonly TranslateTransform _labelTranslate = new(0, 0);
    private readonly ScaleTransform _labelScale = new(1, 1);
    private readonly M3VsyncLoop _loop;
    private bool _isFocused;
    private bool _passwordRevealed;
    private bool _syncingText;

    public M3TextField()
    {
        _leadingIcon = new M3Icon { Size = 20, VerticalAlignment = VerticalAlignment.Center, IsVisible = false, Margin = new Thickness(0, 0, 10, 0) };
        _leadingIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        var labelGroup = new TransformGroup();
        labelGroup.Children.Add(_labelScale);
        labelGroup.Children.Add(_labelTranslate);

        _floatingLabel = new TextBlock
        {
            FontSize = 14,
            IsHitTestVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Left,
            RenderTransformOrigin = new RelativePoint(0.0, 0.5, RelativeUnit.Relative),
            RenderTransform = labelGroup,
            IsVisible = false
        };

        _prefixBlock = new TextBlock { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, IsVisible = false, Margin = new Thickness(0, 0, 4, 0) };
        _prefixBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _innerTextBox = new TextBox
        {
            Classes = { "m3-bare" },
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            FontSize = 14,
            VerticalAlignment = VerticalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            MinHeight = 24
        };
        _innerTextBox.Bind(TextBox.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));
        _innerTextBox.Bind(TextBox.CaretBrushProperty, this.GetResourceObservable("M3Primary"));
        _innerTextBox.Bind(TextBox.SelectionBrushProperty, this.GetResourceObservable("M3PrimaryContainer"));

        _innerTextBox.GotFocus += (_, _) =>
        {
            _isFocused = true;
            SyncVisualState(snap: false);
        };
        _innerTextBox.LostFocus += (_, _) =>
        {
            _isFocused = false;
            SyncVisualState(snap: false);
        };
        _innerTextBox.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty && !_syncingText)
            {
                _syncingText = true;
                Text = _innerTextBox.Text;
                _syncingText = false;
                SyncVisualState(snap: false);
            }
        };

        _suffixBlock = new TextBlock { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, IsVisible = false, Margin = new Thickness(4, 0, 0, 0) };
        _suffixBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _trailingBtn = new M3IconButton { ButtonSize = 32, IconSize = 18, VerticalAlignment = VerticalAlignment.Center, IsVisible = false, Margin = new Thickness(6, 0, -4, 0) };
        _trailingBtn.Click += (_, _) =>
        {
            if (IsPassword)
            {
                _passwordRevealed = !_passwordRevealed;
                _innerTextBox.RevealPassword = _passwordRevealed;
                _trailingBtn.IconKind = _passwordRevealed ? M3IconKind.VisibilityOff : M3IconKind.Visibility;
            }
            else
            {
                TrailingIconClick?.Invoke(this, EventArgs.Empty);
            }
        };

        var inputLine = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Margin = new Thickness(0, 14, 0, 0),
            Children = { _prefixBlock, _innerTextBox, _suffixBlock }
        };
        Grid.SetColumn(_innerTextBox, 1);
        Grid.SetColumn(_suffixBlock, 2);

        var centerPanel = new Panel
        {
            Children = { _floatingLabel, inputLine }
        };

        var mainGrid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Margin = new Thickness(14, 6),
            Children = { _leadingIcon, centerPanel, _trailingBtn }
        };
        Grid.SetColumn(centerPanel, 1);
        Grid.SetColumn(_trailingBtn, 2);

        _filledBottomLine = new Border
        {
            Height = 1,
            VerticalAlignment = VerticalAlignment.Bottom,
            IsHitTestVisible = false,
            IsVisible = false
        };

        _boxBorder = new Border
        {
            MinHeight = 56,
            Child = new Panel { Children = { mainGrid, _filledBottomLine } }
        };
        _boxBorder.PointerPressed += (_, _) => _innerTextBox.Focus();

        _helperBlock = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, IsVisible = false };
        _counterBlock = new TextBlock { FontSize = 12, HorizontalAlignment = HorizontalAlignment.Right, IsVisible = false };
        _counterBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _helperRow = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"),
            Margin = new Thickness(14, 4, 14, 0),
            Children = { _helperBlock, _counterBlock }
        };
        Grid.SetColumn(_counterBlock, 1);

        _outerStack = new StackPanel
        {
            Children = { _boxBorder, _helperRow }
        };

        VisualChildren.Add(_outerStack);
        LogicalChildren.Add(_outerStack);
        _loop = new M3VsyncLoop(this, OnFrame);
        SyncVisualState(snap: true);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _outerStack.Measure(availableSize);
        return _outerStack.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _outerStack.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TextProperty && !_syncingText)
        {
            _syncingText = true;
            _innerTextBox.Text = Text ?? string.Empty;
            _syncingText = false;
            SyncVisualState(snap: TopLevel.GetTopLevel(this) is null);
        }
        else if (change.Property == VariantProperty
                 || change.Property == LabelProperty
                 || change.Property == PlaceholderTextProperty
                 || change.Property == SupportingTextProperty
                 || change.Property == ErrorTextProperty
                 || change.Property == IsErrorProperty
                 || change.Property == PrefixTextProperty
                 || change.Property == SuffixTextProperty
                 || change.Property == LeadingIconProperty
                 || change.Property == TrailingIconProperty
                 || change.Property == MaxLengthProperty
                 || change.Property == IsPasswordProperty
                 || change.Property == AcceptsReturnProperty
                 || change.Property == IsEnabledProperty)
        {
            SyncVisualState(snap: change.Property == VariantProperty);
        }
    }

    private void SyncVisualState(bool snap)
    {
        _outerStack.Opacity = IsEnabled ? 1.0 : 0.38;

        bool hasText = !string.IsNullOrEmpty(Text);
        bool hasLabel = !string.IsNullOrWhiteSpace(Label);
        bool lifted = _isFocused || hasText || !string.IsNullOrWhiteSpace(PrefixText);

        _floatingLabel.IsVisible = hasLabel;
        _floatingLabel.Text = Label ?? string.Empty;
        _innerTextBox.PlaceholderText = (!hasLabel || lifted) ? (PlaceholderText ?? string.Empty) : string.Empty;
        _innerTextBox.AcceptsReturn = AcceptsReturn;
        _innerTextBox.TextWrapping = AcceptsReturn ? TextWrapping.Wrap : TextWrapping.NoWrap;
        _innerTextBox.VerticalAlignment = AcceptsReturn ? VerticalAlignment.Top : VerticalAlignment.Center;
        _innerTextBox.VerticalContentAlignment = AcceptsReturn ? VerticalAlignment.Top : VerticalAlignment.Center;
        _innerTextBox.MinHeight = AcceptsReturn ? 52 : 24;
        _innerTextBox.MaxLength = MaxLength;
        _innerTextBox.PasswordChar = IsPassword ? '●' : '\0';
        _innerTextBox.RevealPassword = IsPassword && _passwordRevealed;

        _prefixBlock.Text = PrefixText ?? string.Empty;
        _prefixBlock.IsVisible = !string.IsNullOrWhiteSpace(PrefixText);
        _suffixBlock.Text = SuffixText ?? string.Empty;
        _suffixBlock.IsVisible = !string.IsNullOrWhiteSpace(SuffixText);

        _leadingIcon.IsVisible = LeadingIcon.HasValue;
        if (LeadingIcon.HasValue) _leadingIcon.Kind = LeadingIcon.Value;

        if (IsPassword)
        {
            _trailingBtn.IsVisible = true;
            _trailingBtn.IconKind = _passwordRevealed ? M3IconKind.VisibilityOff : M3IconKind.Visibility;
        }
        else if (TrailingIcon.HasValue)
        {
            _trailingBtn.IsVisible = true;
            _trailingBtn.IconKind = TrailingIcon.Value;
        }
        else
        {
            _trailingBtn.IsVisible = false;
        }

        if (Variant == M3TextFieldVariant.Filled)
        {
            _boxBorder.CornerRadius = new CornerRadius(6, 6, 0, 0);
            M3BrushBind.SetResource(_boxBorder, Border.BackgroundProperty, this, "M3SurfaceContainerHighest");
            M3BrushBind.SetResource(_boxBorder, Border.BorderBrushProperty, this, null, Brushes.Transparent);
            _boxBorder.BorderThickness = new Thickness(0);
            _boxBorder.Padding = new Thickness(0);
            _filledBottomLine.IsVisible = true;
            _filledBottomLine.Height = _isFocused ? 2.0 : 1.0;
            M3BrushBind.SetResource(_filledBottomLine, Border.BackgroundProperty, this,
                IsError ? "M3Error" : (_isFocused ? "M3Primary" : "M3OnSurfaceVariant"));
        }
        else
        {
            _boxBorder.CornerRadius = new CornerRadius(6);
            M3BrushBind.SetResource(_boxBorder, Border.BackgroundProperty, this, null, Brushes.Transparent);
            _boxBorder.BorderThickness = new Thickness(_isFocused ? 2.0 : 1.0);
            _boxBorder.Padding = new Thickness(_isFocused ? 0.0 : 1.0);
            M3BrushBind.SetResource(_boxBorder, Border.BorderBrushProperty, this,
                IsError ? "M3Error" : (_isFocused ? "M3Primary" : "M3Outline"));
            _filledBottomLine.IsVisible = false;
        }

        string labelColorKey = IsError ? "M3Error" : (_isFocused ? "M3Primary" : "M3OnSurfaceVariant");
        M3BrushBind.SetResource(_floatingLabel, TextBlock.ForegroundProperty, this, labelColorKey);

        string? helperMsg = (IsError && !string.IsNullOrWhiteSpace(ErrorText)) ? ErrorText : SupportingText;
        _helperBlock.Text = helperMsg ?? string.Empty;
        _helperBlock.IsVisible = !string.IsNullOrWhiteSpace(helperMsg);
        M3BrushBind.SetResource(_helperBlock, TextBlock.ForegroundProperty, this, IsError ? "M3Error" : "M3OnSurfaceVariant");

        if (MaxLength > 0)
        {
            int len = Text?.Length ?? 0;
            _counterBlock.IsVisible = true;
            _counterBlock.Text = $"{len}/{MaxLength}";
        }
        else
        {
            _counterBlock.IsVisible = false;
        }
        _helperRow.IsVisible = _helperBlock.IsVisible || _counterBlock.IsVisible;

        double target = lifted ? 1.0 : 0.0;
        _labelSolver.ConfigureForCurrentScheme(0.76, 520, 0.92, 900);
        _labelSolver.SetTarget(target);
        if (snap || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _labelSolver.Snap(target);
            ApplyLabel(target);
        }
        else
        {
            _loop.Start();
        }
    }

    private void ApplyLabel(double v)
    {
        double s = 1.0 - 0.20 * v;
        _labelScale.ScaleX = s;
        _labelScale.ScaleY = s;
        _labelTranslate.Y = -12.0 * v;
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _labelSolver.Step(dt);
        ApplyLabel(_labelSolver.Value);
        return moving;
    }
}
