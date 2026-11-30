using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

/// <summary>
/// Official Material Design 3 Rich Tooltip container supporting Title, SupportingText,
/// optional Action buttons, and spring-animated popup reveal on hover or click.
/// </summary>
public sealed class M3Tooltip : ContentControl
{
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<M3Tooltip, string?>(nameof(Title));

    public static readonly StyledProperty<string?> SupportingTextProperty =
        AvaloniaProperty.Register<M3Tooltip, string?>(nameof(SupportingText));

    public static readonly StyledProperty<string?> ActionTextProperty =
        AvaloniaProperty.Register<M3Tooltip, string?>(nameof(ActionText));

    public static readonly StyledProperty<ICommand?> ActionCommandProperty =
        AvaloniaProperty.Register<M3Tooltip, ICommand?>(nameof(ActionCommand));

    public static readonly StyledProperty<bool> IsRichOpenProperty =
        AvaloniaProperty.Register<M3Tooltip, bool>(nameof(IsRichOpen), false);

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? SupportingText
    {
        get => GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    public string? ActionText
    {
        get => GetValue(ActionTextProperty);
        set => SetValue(ActionTextProperty, value);
    }

    public ICommand? ActionCommand
    {
        get => GetValue(ActionCommandProperty);
        set => SetValue(ActionCommandProperty, value);
    }

    public bool IsRichOpen
    {
        get => GetValue(IsRichOpenProperty);
        set => SetValue(IsRichOpenProperty, value);
    }

    public event EventHandler? ActionClicked;

    private readonly Border _anchorHost;
    private readonly Border _popupSurface;
    private readonly Popup _popup;
    private readonly TextBlock _titleBlock;
    private readonly TextBlock _bodyBlock;
    private readonly M3Button _actionBtn;
    private bool _pointerOverTrigger;
    private bool _pointerOverPopup;
    private int _closeGeneration;

    public M3Tooltip()
    {
        _anchorHost = new Border { Background = Brushes.Transparent };
        _titleBlock = new TextBlock
        {
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            IsVisible = false
        };
        _titleBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _bodyBlock = new TextBlock
        {
            FontSize = 13,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 280,
            IsVisible = false
        };
        _bodyBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

        _actionBtn = new M3Button
        {
            Variant = M3ButtonVariant.Text,
            Size = M3ButtonSize.ExtraSmall,
            IsVisible = false,
            Margin = new Thickness(-8, 4, 0, -4)
        };
        _actionBtn.Click += (_, _) =>
        {
            _closeGeneration++;
            IsRichOpen = false;
            ActionClicked?.Invoke(this, EventArgs.Empty);
            if (ActionCommand?.CanExecute(null) == true)
                ActionCommand.Execute(null);
        };

        var card = new Border
        {
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(16, 12),
            BorderThickness = new Thickness(1),
            BoxShadow = BoxShadows.Parse("0 3 12 0 #24000000"),
            Child = new StackPanel
            {
                Spacing = 6,
                Children = { _titleBlock, _bodyBlock, _actionBtn }
            }
        };
        card.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainer"));
        card.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        M3MotionBehavior.SetAnimateDropdown(card, true);

        _popupSurface = new Border
        {
            Background = Brushes.Transparent,
            Padding = new Thickness(12, 8, 12, 16),
            Child = card
        };
        _popupSurface.PointerEntered += (_, _) =>
        {
            _pointerOverPopup = true;
            _closeGeneration++;
        };
        _popupSurface.PointerExited += (_, _) =>
        {
            _pointerOverPopup = false;
            ScheduleCloseIfOutside();
        };

        _popup = new Popup
        {
            Placement = PlacementMode.BottomEdgeAlignedLeft,
            PlacementTarget = _anchorHost,
            HorizontalOffset = -12,
            VerticalOffset = -2,
            IsLightDismissEnabled = false,
            Child = _popupSurface
        };
        _popup.Closed += (_, _) =>
        {
            _pointerOverPopup = false;
            IsRichOpen = false;
        };

        _anchorHost.PointerEntered += (_, _) =>
        {
            _pointerOverTrigger = true;
            _closeGeneration++;
            IsRichOpen = true;
        };
        _anchorHost.PointerExited += (_, _) =>
        {
            _pointerOverTrigger = false;
            ScheduleCloseIfOutside();
        };

        base.Content = new Panel { Children = { _anchorHost, _popup } };
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _closeGeneration++;
        _pointerOverTrigger = false;
        _pointerOverPopup = false;
        IsRichOpen = false;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && change.NewValue is not Panel)
        {
            var userContent = change.NewValue;
            base.Content = _anchorHost.Parent;
            _anchorHost.Child = userContent as Control ?? (userContent is not null ? new ContentControl { Content = userContent } : null);
        }
        else if (change.Property == TitleProperty)
        {
            _titleBlock.Text = Title ?? string.Empty;
            _titleBlock.IsVisible = !string.IsNullOrWhiteSpace(Title);
        }
        else if (change.Property == SupportingTextProperty)
        {
            _bodyBlock.Text = SupportingText ?? string.Empty;
            _bodyBlock.IsVisible = !string.IsNullOrWhiteSpace(SupportingText);
        }
        else if (change.Property == ActionTextProperty)
        {
            _actionBtn.Text = ActionText;
            _actionBtn.IsVisible = !string.IsNullOrWhiteSpace(ActionText);
        }
        else if (change.Property == IsRichOpenProperty)
        {
            _popup.IsOpen = IsRichOpen;
        }
    }

    private void ScheduleCloseIfOutside()
    {
        int gen = ++_closeGeneration;
        Avalonia.Threading.DispatcherTimer.RunOnce(() =>
        {
            if (gen == _closeGeneration &&
                !_pointerOverTrigger &&
                !_pointerOverPopup &&
                !_anchorHost.IsPointerOver &&
                !_popupSurface.IsPointerOver)
            {
                IsRichOpen = false;
            }
        }, TimeSpan.FromMilliseconds(220));
    }
}
