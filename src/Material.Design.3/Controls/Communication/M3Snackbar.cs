using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using MaterialDesign3.Motion;

namespace MaterialDesign3.Controls;

public sealed record M3SnackbarRequest(
    string Message,
    string? ActionLabel = null,
    Action? OnAction = null,
    bool ShowCloseButton = false,
    TimeSpan? Duration = null);

/// <summary>
/// Official Material Design 3 Snackbar with InverseSurface styling, optional Action and Close triggers,
/// and 120Hz spring slide/fade transitions.
/// </summary>
public sealed class M3Snackbar : Control
{
    private readonly Border _card;
    private readonly TextBlock _messageBlock;
    private readonly Button _actionBtn;
    private readonly TextBlock _actionText;
    private readonly Button _closeBtn;

    public event EventHandler? ActionInvoked;
    public event EventHandler? CloseInvoked;

    public M3Snackbar()
    {
        _messageBlock = new TextBlock
        {
            FontSize = 14,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
            MaxWidth = 420
        };
        _messageBlock.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3InverseOnSurface"));

        _actionText = new TextBlock
        {
            FontSize = 14,
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center
        };
        _actionText.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3InversePrimary"));

        _actionBtn = new Button
        {
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(10, 6),
            CornerRadius = new CornerRadius(8),
            Cursor = M3Cursors.Hand,
            IsVisible = false,
            Content = _actionText
        };
        _actionBtn.Click += (_, _) => ActionInvoked?.Invoke(this, EventArgs.Empty);

        var closeIcon = new M3Icon { Kind = M3IconKind.Close, Size = 18 };
        closeIcon.Bind(M3Icon.ForegroundProperty, this.GetResourceObservable("M3InverseOnSurface"));
        _closeBtn = new Button
        {
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Width = 32,
            Height = 32,
            Padding = new Thickness(0),
            CornerRadius = new CornerRadius(16),
            Cursor = M3Cursors.Hand,
            IsVisible = false,
            Content = closeIcon
        };
        _closeBtn.Click += (_, _) => CloseInvoked?.Invoke(this, EventArgs.Empty);

        var grid = new Grid
        {
            ColumnDefinitions = ColumnDefinitions.Parse("*,Auto,Auto"),
            VerticalAlignment = VerticalAlignment.Center
        };
        grid.Children.Add(_messageBlock);
        Grid.SetColumn(_actionBtn, 1);
        _actionBtn.Margin = new Thickness(12, 0, 0, 0);
        grid.Children.Add(_actionBtn);
        Grid.SetColumn(_closeBtn, 2);
        _closeBtn.Margin = new Thickness(6, 0, 0, 0);
        grid.Children.Add(_closeBtn);

        _card = new Border
        {
            MinHeight = 48,
            MinWidth = 288,
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(16, 10),
            BoxShadow = BoxShadows.Parse("0 6 20 0 #44000000"),
            Child = grid
        };
        _card.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3InverseSurface"));

        VisualChildren.Add(_card);
        LogicalChildren.Add(_card);
    }

    public void Configure(M3SnackbarRequest request)
    {
        _messageBlock.Text = request.Message;
        bool hasAction = !string.IsNullOrWhiteSpace(request.ActionLabel);
        _actionBtn.IsVisible = hasAction;
        _actionText.Text = request.ActionLabel ?? string.Empty;
        _closeBtn.IsVisible = request.ShowCloseButton;
        InvalidateMeasure();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _card.Measure(availableSize);
        return _card.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _card.Arrange(new Rect(finalSize));
        return finalSize;
    }
}

/// <summary>
/// Queue-managed Material Design 3 Snackbar Host overlay supporting sequential display,
/// timed auto-dismiss, action callbacks, and manual dismissal.
/// </summary>
public sealed class M3SnackbarHost : Panel
{
    private readonly Queue<M3SnackbarRequest> _queue = new();
    private readonly M3Snackbar _snackbar;
    private readonly M3SpringSolver _animSolver = new(0, 0.72, 520);
    private readonly TranslateTransform _translate = new(0, 28);
    private readonly M3VsyncLoop _loop;
    private DispatcherTimer? _timer;
    private M3SnackbarRequest? _current;

    public int QueuedCount => _queue.Count;
    public bool IsShowing => _current is not null;

    public M3SnackbarHost()
    {
        IsHitTestVisible = true;
        HorizontalAlignment = HorizontalAlignment.Center;
        VerticalAlignment = VerticalAlignment.Bottom;
        Margin = new Thickness(16, 0, 16, 20);

        _snackbar = new M3Snackbar
        {
            IsVisible = false,
            Opacity = 0,
            RenderTransform = _translate
        };
        _snackbar.ActionInvoked += (_, _) =>
        {
            var act = _current?.OnAction;
            DismissCurrent();
            act?.Invoke();
        };
        _snackbar.CloseInvoked += (_, _) => DismissCurrent();

        Children.Add(_snackbar);
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _timer?.Stop();
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    public void Show(string message, string? actionLabel = null, Action? onAction = null, bool showCloseButton = false, TimeSpan? duration = null)
        => Show(new M3SnackbarRequest(message, actionLabel, onAction, showCloseButton, duration));

    public void Show(M3SnackbarRequest request)
    {
        _queue.Enqueue(request);
        if (_current is null)
            ShowNext();
    }

    public void ClearQueue()
    {
        _queue.Clear();
        DismissCurrent();
    }

    public void DismissCurrent()
    {
        _timer?.Stop();
        _timer = null;
        if (_current is null) return;

        _current = null;
        if (TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _snackbar.IsVisible = false;
            ShowNext();
            return;
        }

        _animSolver.ConfigureForCurrentScheme(0.90, 900, 0.95, 1100);
        _animSolver.SetTarget(0.0);
        _loop.Start();
    }

    private void ShowNext()
    {
        if (_queue.Count == 0)
        {
            _snackbar.IsVisible = false;
            return;
        }

        _current = _queue.Dequeue();
        _snackbar.Configure(_current);
        _snackbar.IsVisible = true;

        var timeout = _current.Duration ?? TimeSpan.FromSeconds(_current.ActionLabel is not null ? 5 : 3.5);
        if (timeout > TimeSpan.Zero && TopLevel.GetTopLevel(this) is not null)
        {
            _timer?.Stop();
            _timer = new DispatcherTimer { Interval = timeout };
            _timer.Tick += (_, _) =>
            {
                _timer?.Stop();
                DismissCurrent();
            };
            _timer.Start();
        }

        if (TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _animSolver.Snap(1.0);
            ApplyAnim(1.0);
            return;
        }

        _animSolver.ConfigureForCurrentScheme(0.70, 520, 0.92, 860);
        _animSolver.Snap(0.0);
        _animSolver.SetTarget(1.0);
        _loop.Start();
    }

    private void ApplyAnim(double v)
    {
        double clamped = Math.Clamp(v, 0, 1);
        _snackbar.Opacity = clamped;
        _translate.Y = 28.0 * (1.0 - v);
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _animSolver.Step(dt);
        ApplyAnim(_animSolver.Value);

        if (!moving && _animSolver.Target <= 0.01)
        {
            _snackbar.IsVisible = false;
            ShowNext();
        }
        return moving;
    }
}
