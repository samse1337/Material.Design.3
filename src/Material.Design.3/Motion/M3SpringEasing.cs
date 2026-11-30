using System;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Motion;

/// <summary>
/// Official Material Design 3 Expressive &amp; Standard damped spring physics presets.
/// Spatial springs allow natural overshoot/bounce; Effects springs are critically damped (1.0) with zero overshoot.
/// </summary>
public sealed class M3SpringEasing : Easing
{
    public static M3SpringEasing ExpressiveFastSpatial { get; } = new(damping: 0.60, stiffness: 800, durationSeconds: 0.35);
    public static M3SpringEasing ExpressiveDefaultSpatial { get; } = new(damping: 0.80, stiffness: 380, durationSeconds: 0.50);
    public static M3SpringEasing ExpressiveSlowSpatial { get; } = new(damping: 0.80, stiffness: 200, durationSeconds: 0.65);

    public static M3SpringEasing StandardFastSpatial { get; } = new(damping: 0.90, stiffness: 1400, durationSeconds: 0.25);
    public static M3SpringEasing StandardDefaultSpatial { get; } = new(damping: 0.90, stiffness: 700, durationSeconds: 0.35);
    public static M3SpringEasing StandardSlowSpatial { get; } = new(damping: 0.90, stiffness: 300, durationSeconds: 0.50);

    public static M3SpringEasing FastEffects { get; } = new(damping: 1.0, stiffness: 3800, durationSeconds: 0.15);
    public static M3SpringEasing DefaultEffects { get; } = new(damping: 1.0, stiffness: 1600, durationSeconds: 0.20);
    public static M3SpringEasing SlowEffects { get; } = new(damping: 1.0, stiffness: 800, durationSeconds: 0.30);

    public static M3SpringEasing CurrentFastSpatial =>
        M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive
            ? ExpressiveFastSpatial
            : StandardFastSpatial;

    public static M3SpringEasing CurrentDefaultSpatial =>
        M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive
            ? ExpressiveDefaultSpatial
            : StandardDefaultSpatial;

    public static M3SpringEasing CurrentSlowSpatial =>
        M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive
            ? ExpressiveSlowSpatial
            : StandardSlowSpatial;

    public double Damping { get; }
    public double Stiffness { get; }
    public double DurationSeconds { get; }

    private readonly double _omega;
    private readonly double _endValue;

    public M3SpringEasing(double damping = 0.80, double stiffness = 380, double durationSeconds = 0.50)
    {
        Damping = Math.Clamp(damping, 0.30, 1.0);
        Stiffness = Math.Max(50.0, stiffness);
        _omega = Math.Sqrt(Stiffness);
        DurationSeconds = Math.Max(0.10, durationSeconds);
        _endValue = EvaluateRaw(1.0);
    }

    public override double Ease(double progress)
    {
        if (progress <= 0) return 0;
        if (progress >= 1) return 1;
        double raw = EvaluateRaw(progress);
        return Math.Abs(_endValue) > 1e-6 ? raw / _endValue : progress;
    }

    /// <summary>
    /// Evaluates the raw physical spring step response at <paramref name="seconds"/> without normalizing to endValue.
    /// Useful for curve plotters and motion visualizers.
    /// </summary>
    public double EvaluateAtTime(double seconds)
    {
        if (seconds <= 0) return 0;
        double zeta = Damping;
        double w0 = _omega;

        if (zeta < 0.999)
        {
            double sqrtTerm = Math.Sqrt(1.0 - zeta * zeta);
            double wd = w0 * sqrtTerm;
            double envelope = Math.Exp(-zeta * w0 * seconds);
            return 1.0 - envelope * (Math.Cos(wd * seconds) + (zeta / sqrtTerm) * Math.Sin(wd * seconds));
        }

        return 1.0 - Math.Exp(-w0 * seconds) * (1.0 + w0 * seconds);
    }

    private double EvaluateRaw(double normalizedTime) => EvaluateAtTime(normalizedTime * DurationSeconds);

    public static M3VsyncLoop AnimateEntrance(
        Visual target,
        double fromTranslateY = 18,
        double fromScale = 0.975,
        double fromOpacity = 0,
        M3SpringEasing? spatialSpring = null)
    {
        if (TopLevel.GetTopLevel(target) is null || !target.IsEffectivelyVisible)
        {
            target.RenderTransform = null;
            target.Opacity = 1.0;
            return new M3VsyncLoop(target, (_, _) => false);
        }

        var spring = spatialSpring ?? CurrentDefaultSpatial;
        var effects = DefaultEffects;

        ScaleTransform? scaleTransform = null;
        var translateTransform = new TranslateTransform(0, fromTranslateY);
        if (Math.Abs(fromScale - 1.0) >= 1e-4)
        {
            scaleTransform = new ScaleTransform(fromScale, fromScale);
            var group = new TransformGroup();
            group.Children.Add(scaleTransform);
            group.Children.Add(translateTransform);
            target.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
            target.RenderTransform = group;
        }
        else
        {
            target.RenderTransform = translateTransform;
        }
        target.Opacity = fromOpacity;

        double elapsed = 0;
        double totalSec = spring.DurationSeconds;
        double effectsSec = effects.DurationSeconds;

        var loop = new M3VsyncLoop(target, (dt, _) =>
        {
            elapsed += dt;
            double pSpatial = Math.Clamp(elapsed / totalSec, 0, 1);
            double pEffects = Math.Clamp(elapsed / effectsSec, 0, 1);

            double sVal = spring.Ease(pSpatial);
            double eVal = effects.Ease(pEffects);

            if (scaleTransform is not null)
            {
                double curScale = fromScale + (1.0 - fromScale) * sVal;
                scaleTransform.ScaleX = curScale;
                scaleTransform.ScaleY = curScale;
            }
            translateTransform.Y = fromTranslateY * (1.0 - sVal);
            target.Opacity = Math.Clamp(fromOpacity + (1.0 - fromOpacity) * eVal, 0, 1);

            if (pSpatial >= 1.0 && pEffects >= 1.0)
            {
                target.RenderTransform = null;
                target.Opacity = 1.0;
                return false;
            }
            return true;
        });
        loop.Start();
        if (!loop.IsRunning)
        {
            target.RenderTransform = null;
            target.Opacity = 1.0;
        }
        return loop;
    }

    public static M3VsyncLoop AnimateDropdown(Visual target)
    {
        if (TopLevel.GetTopLevel(target) is null || !target.IsEffectivelyVisible)
        {
            target.RenderTransform = null;
            target.Opacity = 1.0;
            return new M3VsyncLoop(target, (_, _) => false);
        }

        var spatial = CurrentFastSpatial;
        var effects = FastEffects;

        const double fromScaleX = 0.96;
        const double fromScaleY = 0.88;
        const double fromY = -8.0;

        var scaleTransform = new ScaleTransform(fromScaleX, fromScaleY);
        var translateTransform = new TranslateTransform(0, fromY);
        var group = new TransformGroup();
        group.Children.Add(scaleTransform);
        group.Children.Add(translateTransform);

        target.RenderTransformOrigin = new RelativePoint(0.5, 0.0, RelativeUnit.Relative);
        target.RenderTransform = group;
        target.Opacity = 0.0;

        double elapsed = 0;
        double totalSec = spatial.DurationSeconds;
        double effectsSec = effects.DurationSeconds;

        var loop = new M3VsyncLoop(target, (dt, _) =>
        {
            elapsed += dt;
            double pSpatial = Math.Clamp(elapsed / totalSec, 0, 1);
            double pEffects = Math.Clamp(elapsed / effectsSec, 0, 1);

            double sVal = spatial.Ease(pSpatial);
            double eVal = effects.Ease(pEffects);

            scaleTransform.ScaleX = fromScaleX + (1.0 - fromScaleX) * sVal;
            scaleTransform.ScaleY = fromScaleY + (1.0 - fromScaleY) * sVal;
            translateTransform.Y = fromY * (1.0 - sVal);
            target.Opacity = Math.Clamp(eVal, 0, 1);

            if (pSpatial >= 1.0 && pEffects >= 1.0)
            {
                scaleTransform.ScaleX = 1.0;
                scaleTransform.ScaleY = 1.0;
                translateTransform.Y = 0;
                target.Opacity = 1.0;
                return false;
            }
            return true;
        });

        loop.Start();
        if (!loop.IsRunning)
        {
            scaleTransform.ScaleX = 1.0;
            scaleTransform.ScaleY = 1.0;
            translateTransform.Y = 0;
            target.Opacity = 1.0;
        }
        return loop;
    }
}
