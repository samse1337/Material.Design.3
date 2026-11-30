using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

public enum M3BannerTone
{
    Neutral,
    Info,
    Warning,
    Error,
    Success
}

/// <summary>
/// Material Design 3 in-page persistent Banner with tonal icon badge,
/// optional title + wrapping message, primary/secondary text actions, and spring collapse/expand.
/// </summary>
public sealed class M3Banner : Control
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<M3Banner, string?>(nameof(Title));

    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<M3Banner, string>(nameof(Message), string.Empty);

    public static readonly StyledProperty<M3BannerTone> ToneProperty =
        AvaloniaProperty.Register<M3Banner, M3BannerTone>(nameof(Tone), M3BannerTone.Neutral);

    public static readonly StyledProperty<M3IconKind?> IconKindProperty =
        AvaloniaProperty.Register<M3Banner, M3IconKind?>(nameof(IconKind));

    public static readonly StyledProperty<string?> PrimaryActionTextProperty =
        AvaloniaProperty.Register<M3Banner, string?>(nameof(PrimaryActionText));

    public static readonly StyledProperty<string?> SecondaryActionTextProperty =
        AvaloniaProperty.Register<M3Banner, string?>(nameof(SecondaryActionText));

    public static readonly StyledProperty<bool> IsDismissibleProperty =
        AvaloniaProperty.Register<M3Banner, bool>(nameof(IsDismissible), false);

    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<M3Banner, bool>(nameof(IsOpen), true, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public M3BannerTone Tone
    {
        get => GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    public M3IconKind? IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public string? PrimaryActionText
    {
        get => GetValue(PrimaryActionTextProperty);
        set => SetValue(PrimaryActionTextProperty, value);
    }

    public string? SecondaryActionText
    {
        get => GetValue(SecondaryActionTextProperty);
        set => SetValue(SecondaryActionTextProperty, value);
    }

    public bool IsDismissible
    {
        get => GetValue(IsDismissibleProperty);
        set => SetValue(IsDismissibleProperty, value);
    }

    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public event EventHandler? PrimaryActionClicked;
    public event EventHandler? SecondaryActionClicked;
    public event EventHandler? Dismissed;

    private readonly Border _card;
    private readonly Border _iconBadge;
    private readonly M3Icon _icon;
    private readonly TextBlock _titleBlock;
    private readonly TextBlock _messageBlock;
    private readonly M3Button _secondaryBtn;
    private readonly M3Button _primaryBtn;
    private readonly M3IconButton _closeBtn;
    private readonly ScaleTransform _scaleTransform = new(1, 1);
    private readonly M3SpringSolver _openSolver = new(1.0, 0.80, 460);
    private readonly M3VsyncLoop _loop;

    public M3Banner()
    {
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Top;
        ClipToBounds = true;

        _icon = new M3Icon
        {
            Size = 18,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        _iconBadge = new Border
        {
            Width = 36,
            Height = 36,
            CornerRadius = new CornerRadius(18),
            VerticalAlignment = VerticalAlignment.Top,
            Child = _icon
        };

        _titleBlock = new TextBlock
        {
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            IsVisible = false
        };
        _messageBlock = new TextBlock
        {
            FontSize = 13.5,
            LineHeight = 20,
            TextWrapping = TextWrapping.Wrap
        };
        var textStack = new StackPanel
        {
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _titleBlock, _messageBlock }
        };

        _secondaryBtn = new M3Button
        {
            Variant = M3ButtonVariant.Text,
            Size = M3ButtonSize.ExtraSmall,
            IsVisible = false
        };
        _secondaryBtn.Click += (_, _) => SecondaryActionClicked?.Invoke(this, EventArgs.Empty);

        _primaryBtn = new M3Button
        {
            Variant = M3ButtonVariant.Text,
            Size = M3ButtonSize.ExtraSmall,
            IsVisible = false
        };
        _primaryBtn.Click += (_, _) => PrimaryActionClicked?.Invoke(this, EventArgs.Empty);

        _closeBtn = new M3IconButton
        {
            Variant = M3IconButtonVariant.Standard,
            IconKind = M3IconKind.Close,
            ButtonSize = 32,
            IconSize = 16,
            IsVisible = false
        };
        ToolTip.SetTip(_closeBtn, "Dismiss banner");
        _closeBtn.Click += (_, _) => Dismiss();

        var actionsRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _secondaryBtn, _primaryBtn, _closeBtn }
        };

        var grid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            ColumnSpacing = 14,
            Children = { _iconBadge, textStack, actionsRow }
        };
        Grid.SetColumn(textStack, 1);
        Grid.SetColumn(actionsRow, 2);

        _card = new Border
        {
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(16, 14),
            RenderTransformOrigin = new RelativePoint(0.5, 0.0, RelativeUnit.Relative),
            RenderTransform = _scaleTransform,
            Child = grid
        };

        VisualChildren.Add(_card);
        LogicalChildren.Add(_card);
        _loop = new M3VsyncLoop(this, OnFrame);

        ApplyTone();
        SyncContent();
        ApplyOpenState(snap: true);
    }

    public void Show()
    {
        IsOpen = true;
    }

    public void Dismiss()
    {
        if (!IsOpen)
            return;
        IsOpen = false;
        Dismissed?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ToneProperty || change.Property == IconKindProperty)
        {
            ApplyTone();
        }
        else if (change.Property == TitleProperty ||
                 change.Property == MessageProperty ||
                 change.Property == PrimaryActionTextProperty ||
                 change.Property == SecondaryActionTextProperty ||
                 change.Property == IsDismissibleProperty)
        {
            SyncContent();
        }
        else if (change.Property == IsOpenProperty)
        {
            ApplyOpenState(snap: TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible);
        }
    }

    private void ApplyTone()
    {
        (string bg, string border, string badgeBg, string iconFg, string textFg, string subFg, M3IconKind defaultIcon) = Tone switch
        {
            M3BannerTone.Info => ("M3PrimaryContainer", "M3Primary", "M3Primary", "M3OnPrimary", "M3OnPrimaryContainer", "M3OnPrimaryContainer", M3IconKind.Info),
            M3BannerTone.Warning => ("M3TertiaryContainer", "M3Tertiary", "M3Tertiary", "M3OnTertiary", "M3OnTertiaryContainer", "M3OnTertiaryContainer", M3IconKind.Warning),
            M3BannerTone.Error => ("M3ErrorContainer", "M3Error", "M3Error", "M3OnError", "M3OnErrorContainer", "M3OnErrorContainer", M3IconKind.Error),
            M3BannerTone.Success => ("M3SecondaryContainer", "M3Secondary", "M3Primary", "M3OnPrimary", "M3OnSecondaryContainer", "M3OnSecondaryContainer", M3IconKind.InboxCheck),
            _ => ("M3SurfaceContainerLow", "M3OutlineVariant", "M3SecondaryContainer", "M3OnSecondaryContainer", "M3OnSurface", "M3OnSurfaceVariant", M3IconKind.Notifications)
        };

        M3BrushBind.SetResource(_card, Border.BackgroundProperty, this, bg);
        M3BrushBind.SetResource(_card, Border.BorderBrushProperty, this, border);
        M3BrushBind.SetResource(_iconBadge, Border.BackgroundProperty, this, badgeBg);
        M3BrushBind.SetResource(_icon, M3Icon.ForegroundProperty, this, iconFg);
        M3BrushBind.SetResource(_titleBlock, TextBlock.ForegroundProperty, this, textFg);
        M3BrushBind.SetResource(_messageBlock, TextBlock.ForegroundProperty, this, subFg);

        _icon.Kind = IconKind ?? defaultIcon;
        _icon.IsFilled = Tone is M3BannerTone.Info or M3BannerTone.Error;
    }

    private void SyncContent()
    {
        _titleBlock.Text = Title ?? string.Empty;
        _titleBlock.IsVisible = !string.IsNullOrWhiteSpace(Title);

        _messageBlock.Text = Message ?? string.Empty;

        _secondaryBtn.Text = SecondaryActionText ?? string.Empty;
        _secondaryBtn.IsVisible = !string.IsNullOrWhiteSpace(SecondaryActionText);

        _primaryBtn.Text = PrimaryActionText ?? string.Empty;
        _primaryBtn.IsVisible = !string.IsNullOrWhiteSpace(PrimaryActionText);

        _closeBtn.IsVisible = IsDismissible;
    }

    private void ApplyOpenState(bool snap)
    {
        double target = IsOpen ? 1.0 : 0.0;
        _openSolver.ConfigureForCurrentScheme(0.76, 460, 0.92, 680);
        _openSolver.SetTarget(target);

        if (snap)
        {
            _openSolver.Snap(target);
            ApplyFactor(target);
            _card.IsVisible = IsOpen;
            InvalidateMeasure();
        }
        else
        {
            _card.IsVisible = true;
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _openSolver.Step(dt);
        double t = Math.Clamp(_openSolver.Value, 0.0, 1.0);
        ApplyFactor(t);
        if (!moving && !IsOpen)
            _card.IsVisible = false;
        InvalidateMeasure();
        return moving;
    }

    private void ApplyFactor(double t)
    {
        double clamped = Math.Clamp(t, 0.0, 1.0);
        _card.Opacity = clamped;
        _scaleTransform.ScaleY = 0.90 + 0.10 * clamped;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (!_card.IsVisible && !IsOpen)
            return new Size(0, 0);

        _card.Measure(new Size(availableSize.Width, double.PositiveInfinity));
        double t = Math.Clamp(_openSolver.Value, 0.0, 1.0);
        return new Size(_card.DesiredSize.Width, _card.DesiredSize.Height * t);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (!_card.IsVisible && !IsOpen)
            return finalSize;

        _card.Measure(new Size(finalSize.Width, double.PositiveInfinity));
        _card.Arrange(new Rect(0, 0, finalSize.Width, Math.Max(finalSize.Height, _card.DesiredSize.Height)));
        return finalSize;
    }
}
