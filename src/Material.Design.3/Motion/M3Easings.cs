using System;
using Avalonia.Animation.Easings;

namespace MaterialDesign3.Motion;

/// <summary>
/// Official Material Design 3 cubic-bezier easing tokens and duration scale constants.
/// </summary>
public sealed class M3CubicBezierEasing : Easing
{
    public double X1 { get; }
    public double Y1 { get; }
    public double X2 { get; }
    public double Y2 { get; }

    public M3CubicBezierEasing(double x1, double y1, double x2, double y2)
    {
        X1 = x1;
        Y1 = y1;
        X2 = x2;
        Y2 = y2;
    }

    public override double Ease(double progress)
    {
        if (progress <= 0) return 0;
        if (progress >= 1) return 1;

        double t = progress;
        for (int i = 0; i < 8; i++)
        {
            double omt = 1.0 - t;
            double x = 3.0 * omt * omt * t * X1 + 3.0 * omt * t * t * X2 + t * t * t;
            double dx = 3.0 * omt * omt * X1 + 6.0 * omt * t * (X2 - X1) + 3.0 * t * t * (1.0 - X2);
            if (Math.Abs(dx) < 1e-6) break;
            t = Math.Clamp(t - (x - progress) / dx, 0.0, 1.0);
        }

        double oneMinusT = 1.0 - t;
        return 3.0 * oneMinusT * oneMinusT * t * Y1 + 3.0 * oneMinusT * t * t * Y2 + t * t * t;
    }
}

/// <summary>
/// Two-segment Material 3 Emphasized curve: cubic-bezier(0.05, 0, 0.1333, 0.06) to (0.2083, 0.82, 0.25, 1).
/// </summary>
public sealed class M3EmphasizedEasing : Easing
{
    private const double MidX = 1.0 / 6.0;
    private const double MidY = 0.4;
    private static readonly M3CubicBezierEasing Seg1 = new(0.05 / MidX, 0.0, 0.133333 / MidX, 0.06 / MidY);
    private static readonly M3CubicBezierEasing Seg2 = new((0.208333 - MidX) / (1.0 - MidX), (0.82 - MidY) / (1.0 - MidY), (0.25 - MidX) / (1.0 - MidX), 1.0);

    public override double Ease(double progress)
    {
        if (progress <= 0) return 0;
        if (progress >= 1) return 1;
        if (progress <= MidX)
            return Seg1.Ease(progress / MidX) * MidY;
        return MidY + Seg2.Ease((progress - MidX) / (1.0 - MidX)) * (1.0 - MidY);
    }
}

public static class M3Easings
{
    public static Easing Emphasized { get; } = new M3EmphasizedEasing();
    public static M3CubicBezierEasing EmphasizedDecelerate { get; } = new(0.05, 0.7, 0.1, 1.0);
    public static M3CubicBezierEasing EmphasizedAccelerate { get; } = new(0.3, 0.0, 0.8, 0.15);

    public static M3CubicBezierEasing Standard { get; } = new(0.2, 0.0, 0.0, 1.0);
    public static M3CubicBezierEasing StandardDecelerate { get; } = new(0.0, 0.0, 0.0, 1.0);
    public static M3CubicBezierEasing StandardAccelerate { get; } = new(0.3, 0.0, 1.0, 1.0);
    public static M3CubicBezierEasing Linear { get; } = new(0.0, 0.0, 1.0, 1.0);
}

public static class M3Durations
{
    public static TimeSpan Short1 { get; } = TimeSpan.FromMilliseconds(50);
    public static TimeSpan Short2 { get; } = TimeSpan.FromMilliseconds(100);
    public static TimeSpan Short3 { get; } = TimeSpan.FromMilliseconds(150);
    public static TimeSpan Short4 { get; } = TimeSpan.FromMilliseconds(200);

    public static TimeSpan Medium1 { get; } = TimeSpan.FromMilliseconds(250);
    public static TimeSpan Medium2 { get; } = TimeSpan.FromMilliseconds(300);
    public static TimeSpan Medium3 { get; } = TimeSpan.FromMilliseconds(350);
    public static TimeSpan Medium4 { get; } = TimeSpan.FromMilliseconds(400);

    public static TimeSpan Long1 { get; } = TimeSpan.FromMilliseconds(450);
    public static TimeSpan Long2 { get; } = TimeSpan.FromMilliseconds(500);
    public static TimeSpan Long3 { get; } = TimeSpan.FromMilliseconds(550);
    public static TimeSpan Long4 { get; } = TimeSpan.FromMilliseconds(600);

    public static TimeSpan ExtraLong1 { get; } = TimeSpan.FromMilliseconds(700);
    public static TimeSpan ExtraLong2 { get; } = TimeSpan.FromMilliseconds(800);
    public static TimeSpan ExtraLong3 { get; } = TimeSpan.FromMilliseconds(900);
    public static TimeSpan ExtraLong4 { get; } = TimeSpan.FromMilliseconds(1000);
}
