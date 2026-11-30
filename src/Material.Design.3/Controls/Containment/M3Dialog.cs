using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public sealed class M3DialogRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Message { get; init; }
    public object? Body { get; init; }
    public M3IconKind? IconKind { get; init; }
    public string ConfirmText { get; init; } = "Confirm";
    public string? CancelText { get; init; } = "Cancel";
    public bool IsFullScreen { get; init; }
    public bool DismissOnBackdropClick { get; init; } = true;
}

/// <summary>
/// Official Material Design 3 Dialog Host supporting Basic Alert, Hero Icon Alert,
/// Confirmation Dialogs, and Full-Screen Dialogs with scrim fade and 120Hz spring entrance/exit.
/// </summary>
public sealed class M3DialogHost : Panel
{
    private readonly Border _scrim;
    private readonly Border _dialogBox;
    private readonly M3Icon _heroIcon;
    private readonly TextBlock _titleBlock;
    private readonly ContentControl _bodyPresenter;
    private readonly M3Button _cancelBtn;
    private readonly M3Button _confirmBtn;
    private readonly M3IconButton _fullScreenCloseBtn;
    private readonly Grid _fullScreenTopBar;
    private readonly TextBlock _fullScreenTitle;
    private readonly M3Button _fullScreenSaveBtn;
    private readonly StackPanel _standardHeader;
    private readonly StackPanel _standardActions;

    private readonly M3SpringSolver _openSolver = new(0, 0.72, 520);
    private readonly ScaleTransform _scaleTransform = new(0.92, 0.92);
    private readonly TranslateTransform _translateTransform = new(0, 16);
    private readonly M3VsyncLoop _loop;
    private TaskCompletionSource<bool>? _pendingTcs;
    private bool _isOpen;
    private bool _dismissOnScrim = true;

    public bool IsOpen => _isOpen;

    public M3DialogHost()
    {
        IsVisible = false;
        IsHitTestVisible = true;

        _scrim = new Border
        {
            Opacity = 0,
            IsHitTestVisible = true
        };
        _scrim.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3Scrim"));
        _scrim.PointerPressed += (_, e) =>
        {
            if (_isOpen && _dismissOnScrim)
            {
                Close(false);
                e.Handled = true;
            }
        };

        _heroIcon = new M3Icon
        {
            Size = 24,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsVisible = false
        };
        _heroIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3Secondary"));

        _titleBlock = new TextBlock
        {
            FontSize = 22,
            FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap
        };
        _titleBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));

        _standardHeader = new StackPanel
        {
            Spacing = 12,
            Children = { _heroIcon, _titleBlock }
        };

        _fullScreenCloseBtn = new M3IconButton { IconKind = M3IconKind.Close };
        _fullScreenCloseBtn.Click += (_, _) => Close(false);
        _fullScreenTitle = new TextBlock
        {
            FontSize = 20,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        _fullScreenTitle.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurface"));
        _fullScreenSaveBtn = new M3Button { Variant = M3ButtonVariant.Text, Text = "Save" };
        _fullScreenSaveBtn.Click += (_, _) => Close(true);

        _fullScreenTopBar = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("Auto,*,Auto"),
            Margin = new Thickness(0, 0, 0, 16),
            IsVisible = false,
            Children = { _fullScreenCloseBtn, _fullScreenTitle, _fullScreenSaveBtn }
        };
        Grid.SetColumn(_fullScreenTitle, 1);
        _fullScreenTitle.Margin = new Thickness(12, 0);
        Grid.SetColumn(_fullScreenSaveBtn, 2);

        _bodyPresenter = new ContentControl();

        _cancelBtn = new M3Button { Variant = M3ButtonVariant.Text, Text = "Cancel" };
        _cancelBtn.Click += (_, _) => Close(false);
        _confirmBtn = new M3Button { Variant = M3ButtonVariant.Text, Text = "OK" };
        _confirmBtn.Click += (_, _) => Close(true);

        _standardActions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children = { _cancelBtn, _confirmBtn }
        };

        var layout = new Grid
        {
            RowDefinitions = RowDefinitions.Parse("Auto,*,Auto"),
            Children = { _fullScreenTopBar, _standardHeader, _bodyPresenter, _standardActions }
        };
        Grid.SetRow(_bodyPresenter, 1);
        _bodyPresenter.Margin = new Thickness(0, 14, 0, 20);
        Grid.SetRow(_standardActions, 2);

        var group = new TransformGroup();
        group.Children.Add(_scaleTransform);
        group.Children.Add(_translateTransform);

        _dialogBox = new Border
        {
            MinWidth = 312,
            MaxWidth = 520,
            CornerRadius = new CornerRadius(28),
            Padding = new Thickness(24),
            BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            BoxShadow = BoxShadows.Parse("0 12 36 0 #55000000"),
            RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RenderTransform = group,
            Opacity = 0,
            Child = layout
        };
        _dialogBox.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerHigh"));
        _dialogBox.Bind(Border.BorderBrushProperty, this.GetResourceObservable("M3OutlineVariant"));
        _dialogBox.PointerPressed += (_, e) => e.Handled = true;

        Children.Add(_scrim);
        Children.Add(_dialogBox);
        M3ScrollGuard.BlockWheelPropagation(this, () => IsOpen);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    public Task<bool> ShowAsync(M3DialogRequest request)
    {
        _pendingTcs?.TrySetResult(false);
        _pendingTcs = new TaskCompletionSource<bool>();

        _dismissOnScrim = request.DismissOnBackdropClick && !request.IsFullScreen;
        _heroIcon.IsVisible = request.IconKind.HasValue && !request.IsFullScreen;
        if (request.IconKind.HasValue) _heroIcon.Kind = request.IconKind.Value;
        _titleBlock.HorizontalAlignment = _heroIcon.IsVisible ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        _titleBlock.Text = request.Title;

        if (request.Body is not null)
        {
            _bodyPresenter.Content = request.Body;
        }
        else
        {
            var msg = new TextBlock
            {
                Text = request.Message ?? string.Empty,
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20
            };
            msg.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));
            _bodyPresenter.Content = msg;
        }

        if (request.IsFullScreen)
        {
            _fullScreenTopBar.IsVisible = true;
            _standardHeader.IsVisible = false;
            _standardActions.IsVisible = false;
            _fullScreenTitle.Text = request.Title;
            _fullScreenSaveBtn.Text = request.ConfirmText;
            _dialogBox.HorizontalAlignment = HorizontalAlignment.Stretch;
            _dialogBox.VerticalAlignment = VerticalAlignment.Stretch;
            _dialogBox.MaxWidth = double.PositiveInfinity;
            _dialogBox.Margin = new Thickness(0);
            _dialogBox.CornerRadius = new CornerRadius(0);
        }
        else
        {
            _fullScreenTopBar.IsVisible = false;
            _standardHeader.IsVisible = true;
            _standardActions.IsVisible = true;
            _cancelBtn.IsVisible = !string.IsNullOrWhiteSpace(request.CancelText);
            _cancelBtn.Text = request.CancelText ?? "Cancel";
            _confirmBtn.Text = request.ConfirmText;
            _dialogBox.HorizontalAlignment = HorizontalAlignment.Center;
            _dialogBox.VerticalAlignment = VerticalAlignment.Center;
            _dialogBox.MaxWidth = 520;
            _dialogBox.Margin = new Thickness(24);
            _dialogBox.CornerRadius = new CornerRadius(28);
        }

        _isOpen = true;
        IsVisible = true;
        _openSolver.ConfigureForCurrentScheme(0.72, 520, 0.92, 860);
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

        return _pendingTcs.Task;
    }

    public void Close(bool result = false)
    {
        if (!_isOpen) return;
        _isOpen = false;
        _pendingTcs?.TrySetResult(result);
        _pendingTcs = null;

        if (TopLevel.GetTopLevel(this) is not null && IsEffectivelyVisible)
        {
            _openSolver.ConfigureForCurrentScheme(0.92, 920, 0.95, 1100);
            _openSolver.SetTarget(0.0);
            _loop.Start();
        }
        else
        {
            IsVisible = false;
        }
    }

    private void ApplyAnim(double v)
    {
        double c = Math.Clamp(v, 0, 1);
        _scrim.Opacity = c;
        _dialogBox.Opacity = c;
        double s = 0.90 + 0.10 * v;
        _scaleTransform.ScaleX = Math.Max(0.5, s);
        _scaleTransform.ScaleY = Math.Max(0.5, s);
        _translateTransform.Y = 18.0 * (1.0 - v);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _openSolver.Step(dt);
        ApplyAnim(_openSolver.Value);
        if (!moving && !_isOpen)
            IsVisible = false;
        return moving;
    }
}
