using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Metadata;

namespace MaterialDesign3.Motion;

public enum M3TransitionKind
{
    SharedAxisX,
    SharedAxisY,
    SharedAxisZ,
    FadeThrough,
    ContainerTransform,
    Fade
}

/// <summary>
/// Content host implementing all official Material Design 3 transition patterns
/// (Shared Axis X/Y/Z, Fade Through, Container Transform, Fade) at display refresh rate.
/// </summary>
public class M3TransitionContentControl : ContentControl
{
    public static readonly StyledProperty<M3TransitionKind> TransitionKindProperty =
        AvaloniaProperty.Register<M3TransitionContentControl, M3TransitionKind>(nameof(TransitionKind), M3TransitionKind.FadeThrough);

    public static readonly StyledProperty<bool> IsForwardProperty =
        AvaloniaProperty.Register<M3TransitionContentControl, bool>(nameof(IsForward), true);

    public static readonly StyledProperty<double> SlideDistanceProperty =
        AvaloniaProperty.Register<M3TransitionContentControl, double>(nameof(SlideDistance), 30.0);

    public M3TransitionKind TransitionKind
    {
        get => GetValue(TransitionKindProperty);
        set => SetValue(TransitionKindProperty, value);
    }

    public bool IsForward
    {
        get => GetValue(IsForwardProperty);
        set => SetValue(IsForwardProperty, value);
    }

    public double SlideDistance
    {
        get => GetValue(SlideDistanceProperty);
        set => SetValue(SlideDistanceProperty, value);
    }

    private ContentPresenter? _presenter;
    private M3VsyncLoop? _activeLoop;
    private ScaleTransform? _scale;
    private TranslateTransform? _translate;

    protected override void OnApplyTemplate(Avalonia.Controls.Primitives.TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _presenter = e.NameScope.Find<ContentPresenter>("PART_ContentPresenter");
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _activeLoop?.Stop();
        _activeLoop = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && change.NewValue is not null)
        {
            PlayTransition();
        }
    }

    public void PlayTransition()
    {
        Visual target = (Visual?)_presenter ?? this;
        if (TopLevel.GetTopLevel(target) is null || !target.IsEffectivelyVisible)
        {
            target.Opacity = 1.0;
            target.RenderTransform = null;
            return;
        }

        _activeLoop?.Stop();

        var spatial = M3SpringEasing.CurrentDefaultSpatial;
        var effects = M3SpringEasing.DefaultEffects;
        double totalSpatial = spatial.DurationSeconds;
        double totalEffects = effects.DurationSeconds;

        double dir = IsForward ? 1.0 : -1.0;
        double startX = 0, startY = 0, startScale = 1.0;
        double dist = SlideDistance;

        switch (TransitionKind)
        {
            case M3TransitionKind.SharedAxisX:
                startX = dist * dir;
                break;
            case M3TransitionKind.SharedAxisY:
                startY = dist * dir;
                break;
            case M3TransitionKind.SharedAxisZ:
                startScale = IsForward ? 0.88 : 1.08;
                break;
            case M3TransitionKind.FadeThrough:
                startScale = 0.94;
                startY = 8.0;
                break;
            case M3TransitionKind.ContainerTransform:
                startScale = 0.80;
                startY = 14.0;
                break;
            case M3TransitionKind.Fade:
                break;
        }

        _scale = new ScaleTransform(startScale, startScale);
        _translate = new TranslateTransform(startX, startY);
        var group = new TransformGroup();
        group.Children.Add(_scale);
        group.Children.Add(_translate);
        target.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        target.RenderTransform = group;
        target.Opacity = 0.0;

        double elapsed = 0;
        _activeLoop = new M3VsyncLoop(target, (dt, _) =>
        {
            elapsed += dt;
            double ps = Math.Clamp(elapsed / totalSpatial, 0, 1);
            double pe = Math.Clamp(elapsed / totalEffects, 0, 1);
            double sVal = spatial.Ease(ps);
            double eVal = effects.Ease(pe);

            double curScale = startScale + (1.0 - startScale) * sVal;
            _scale.ScaleX = curScale;
            _scale.ScaleY = curScale;
            _translate.X = startX * (1.0 - sVal);
            _translate.Y = startY * (1.0 - sVal);
            target.Opacity = Math.Clamp(eVal, 0, 1);

            if (ps >= 1.0 && pe >= 1.0)
            {
                target.RenderTransform = null;
                target.Opacity = 1.0;
                return false;
            }
            return true;
        }, () =>
        {
            target.RenderTransform = null;
            target.Opacity = 1.0;
        });

        _activeLoop.Start();
        if (!_activeLoop.IsRunning)
        {
            target.RenderTransform = null;
            target.Opacity = 1.0;
        }
    }
}
