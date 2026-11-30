using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;

namespace MaterialDesign3.Shapes;

/// <summary>
/// Official Material 3 Expressive 36 geometric &amp; organic shape library.
/// Every shape is pre-sampled to a unified 96-point closed contour on [-1, 1]^2
/// so any pair of shapes can morph seamlessly at display refresh rate.
/// </summary>
public enum M3ShapeKind
{
    Circle,
    Square,
    Slanted,
    Arch,
    Fan,
    Arrow,
    SemiCircle,
    Oval,
    Pill,
    Triangle,
    Diamond,
    ClamShell,
    Pentagon,
    Gem,
    Sunny,
    VerySunny,
    Cookie4,
    Cookie6,
    Cookie7,
    Cookie8,
    Cookie9,
    Cookie12,
    Ghostish,
    Clover4,
    Clover8,
    Burst,
    SoftBurst,
    Boom,
    SoftBoom,
    Flower,
    Puffy,
    PuffyDiamond,
    PixelCircle,
    PixelTriangle,
    Bun,
    Heart
}

/// <summary>
/// Official Material Design 3 Shape Scale corner radius tokens (dp).
/// </summary>
public static class M3ShapeScale
{
    public const double None = 0.0;
    public const double ExtraSmall = 4.0;
    public const double Small = 8.0;
    public const double Medium = 12.0;
    public const double Large = 16.0;
    public const double LargeIncreased = 20.0;
    public const double ExtraLarge = 28.0;
    public const double ExtraLargeIncreased = 32.0;
    public const double ExtraExtraLarge = 48.0;
    public const double Full = 9999.0;
}

public static class M3ExpressiveShapes
{
    public const int SampleCount = 96;

    private static readonly Dictionary<M3ShapeKind, (double X, double Y)[]> Contours = new();
    private static readonly object CacheLock = new();

    /// <summary>
    /// Official Material 3 Expressive Loading Indicator morph sequence.
    /// </summary>
    public static readonly M3ShapeKind[] DefaultLoadingSequence =
    [
        M3ShapeKind.SoftBurst,
        M3ShapeKind.Cookie9,
        M3ShapeKind.Pentagon,
        M3ShapeKind.Pill,
        M3ShapeKind.Sunny,
        M3ShapeKind.Cookie4,
        M3ShapeKind.Oval
    ];

    public static (double X, double Y)[] GetContour(M3ShapeKind kind)
    {
        lock (CacheLock)
        {
            if (Contours.TryGetValue(kind, out var cached))
                return cached;

            var generated = BuildContour(kind);
            Contours[kind] = generated;
            return generated;
        }
    }

    public static StreamGeometry BuildMorphedGeometry(
        M3ShapeKind from,
        M3ShapeKind to,
        double t,
        double width,
        double height,
        double rotationDegrees = 0.0,
        double scale = 1.0,
        double padding = 0.0)
    {
        var geometry = new StreamGeometry();
        double availW = Math.Max(1.0, width - padding * 2.0);
        double availH = Math.Max(1.0, height - padding * 2.0);
        double rx = availW * 0.5 * scale;
        double ry = availH * 0.5 * scale;
        double cx = width * 0.5;
        double cy = height * 0.5;

        var a = GetContour(from);
        var b = from == to ? a : GetContour(to);

        double rad = rotationDegrees * Math.PI / 180.0;
        double cosR = Math.Cos(rad);
        double sinR = Math.Sin(rad);
        bool rotated = Math.Abs(rotationDegrees) > 1e-4;

        Span<Point> pts = stackalloc Point[SampleCount];
        for (int i = 0; i < SampleCount; i++)
        {
            double x = a[i].X + (b[i].X - a[i].X) * t;
            double y = a[i].Y + (b[i].Y - a[i].Y) * t;
            if (rotated)
            {
                double nx = x * cosR - y * sinR;
                double ny = x * sinR + y * cosR;
                x = nx;
                y = ny;
            }
            pts[i] = new Point(cx + x * rx, cy + y * ry);
        }

        using var ctx = geometry.Open();
        Point firstMid = Mid(pts[SampleCount - 1], pts[0]);
        ctx.BeginFigure(firstMid, isFilled: true);
        for (int i = 0; i < SampleCount; i++)
        {
            Point curr = pts[i];
            Point next = pts[(i + 1) % SampleCount];
            ctx.QuadraticBezierTo(curr, Mid(curr, next));
        }
        ctx.EndFigure(isClosed: true);
        return geometry;
    }

    private static Point Mid(Point a, Point b) => new((a.X + b.X) * 0.5, (a.Y + b.Y) * 0.5);

    private static (double X, double Y)[] BuildContour(M3ShapeKind kind)
    {
        return kind switch
        {
            M3ShapeKind.Circle => SamplePolar(_ => 1.0),
            M3ShapeKind.Square => SampleSuperellipse(1.0, 1.0, 6.0),
            M3ShapeKind.Slanted => SampleRoundedPolygon(
            [
                (-0.74, -0.92), (0.96, -0.92), (0.74, 0.92), (-0.96, 0.92)
            ], 0.28),
            M3ShapeKind.Arch => SampleArch(),
            M3ShapeKind.Fan => SampleRoundedPolygon(
            [
                (-0.92, -0.92), (0.88, -0.92), (0.94, 0.05), (0.35, 0.85), (-0.92, 0.92)
            ], 0.34),
            M3ShapeKind.Arrow => SampleRoundedPolygon(
            [
                (0.0, -0.98), (0.94, 0.14), (0.44, 0.14), (0.44, 0.96),
                (-0.44, 0.96), (-0.44, 0.14), (-0.94, 0.14)
            ], 0.18),
            M3ShapeKind.SemiCircle => SampleSemiCircle(),
            M3ShapeKind.Oval => SamplePolar(_ => 1.0, scaleX: 1.0, scaleY: 0.72),
            M3ShapeKind.Pill => SampleSuperellipse(1.0, 0.64, 3.4),
            M3ShapeKind.Triangle => SampleRegularRoundedPolygon(3, -Math.PI / 2.0, 0.28),
            M3ShapeKind.Diamond => SampleRoundedPolygon(
            [
                (0.0, -1.0), (0.82, 0.0), (0.0, 1.0), (-0.82, 0.0)
            ], 0.26),
            M3ShapeKind.ClamShell => SamplePolar(theta => 0.88 + 0.12 * Math.Cos(5 * (theta + Math.PI / 2.0)) * (theta < 0 ? 1.0 : 0.35)),
            M3ShapeKind.Pentagon => SampleRegularRoundedPolygon(5, -Math.PI / 2.0, 0.26),
            M3ShapeKind.Gem => SampleRegularRoundedPolygon(6, -Math.PI / 2.0, 0.22),
            M3ShapeKind.Sunny => SampleScallop(8, innerRatio: 0.81, sharpness: 1.35),
            M3ShapeKind.VerySunny => SampleScallop(12, innerRatio: 0.82, sharpness: 1.45),
            M3ShapeKind.Cookie4 => SampleScallop(4, innerRatio: 0.78, sharpness: 0.90, phaseOffset: Math.PI / 4.0),
            M3ShapeKind.Cookie6 => SampleScallop(6, innerRatio: 0.82, sharpness: 0.95),
            M3ShapeKind.Cookie7 => SampleScallop(7, innerRatio: 0.84, sharpness: 0.95),
            M3ShapeKind.Cookie8 => SampleScallop(8, innerRatio: 0.85, sharpness: 0.92),
            M3ShapeKind.Cookie9 => SampleScallop(9, innerRatio: 0.86, sharpness: 0.95),
            M3ShapeKind.Cookie12 => SampleScallop(12, innerRatio: 0.88, sharpness: 0.95),
            M3ShapeKind.Ghostish => SampleGhostish(),
            M3ShapeKind.Clover4 => SampleClover(4, depth: 0.28, phaseOffset: Math.PI / 4.0),
            M3ShapeKind.Clover8 => SampleClover(8, depth: 0.20, phaseOffset: 0.0),
            M3ShapeKind.Burst => SampleStar(12, innerRatio: 0.70),
            M3ShapeKind.SoftBurst => SampleScallop(10, innerRatio: 0.77, sharpness: 1.15),
            M3ShapeKind.Boom => SampleStar(15, innerRatio: 0.62),
            M3ShapeKind.SoftBoom => SampleScallop(14, innerRatio: 0.76, sharpness: 1.25),
            M3ShapeKind.Flower => SampleClover(8, depth: 0.24, phaseOffset: Math.PI / 8.0),
            M3ShapeKind.Puffy => SampleScallop(6, innerRatio: 0.84, sharpness: 0.78, scaleX: 1.0, scaleY: 0.82),
            M3ShapeKind.PuffyDiamond => SampleClover(4, depth: 0.24, phaseOffset: 0.0),
            M3ShapeKind.PixelCircle => SamplePixelCircle(),
            M3ShapeKind.PixelTriangle => SampleRegularRoundedPolygon(3, -Math.PI / 2.0, 0.08),
            M3ShapeKind.Bun => SamplePolar(theta => 0.86 + 0.14 * Math.Cos(2 * theta), scaleX: 1.0, scaleY: 0.86),
            M3ShapeKind.Heart => SampleHeart(),
            _ => SamplePolar(_ => 1.0)
        };
    }

    private static (double X, double Y)[] SamplePolar(
        Func<double, double> radiusFn,
        double scaleX = 1.0,
        double scaleY = 1.0)
    {
        var pts = new (double X, double Y)[SampleCount];
        double maxExtent = 1e-6;
        for (int i = 0; i < SampleCount; i++)
        {
            double theta = -Math.PI / 2.0 + 2.0 * Math.PI * i / SampleCount;
            double r = radiusFn(theta);
            double x = Math.Cos(theta) * r * scaleX;
            double y = Math.Sin(theta) * r * scaleY;
            pts[i] = (x, y);
            maxExtent = Math.Max(maxExtent, Math.Max(Math.Abs(x), Math.Abs(y)));
        }
        return Normalize(pts, maxExtent);
    }

    private static (double X, double Y)[] SampleSuperellipse(double rx, double ry, double power)
    {
        var pts = new (double X, double Y)[SampleCount];
        double inv = 2.0 / power;
        for (int i = 0; i < SampleCount; i++)
        {
            double theta = -Math.PI / 2.0 + 2.0 * Math.PI * i / SampleCount;
            double c = Math.Cos(theta);
            double s = Math.Sin(theta);
            double x = Math.Sign(c) * Math.Pow(Math.Abs(c), inv) * rx;
            double y = Math.Sign(s) * Math.Pow(Math.Abs(s), inv) * ry;
            pts[i] = (x, y);
        }
        return ResampleUniform(pts);
    }

    private static (double X, double Y)[] SampleScallop(
        int lobes,
        double innerRatio,
        double sharpness,
        double phaseOffset = 0.0,
        double scaleX = 1.0,
        double scaleY = 1.0)
    {
        double amp = 1.0 - innerRatio;
        return SamplePolar(theta =>
        {
            double raw = 0.5 + 0.5 * Math.Cos(lobes * (theta + Math.PI / 2.0 + phaseOffset));
            double shaped = Math.Pow(raw, sharpness);
            return innerRatio + amp * shaped;
        }, scaleX, scaleY);
    }

    private static (double X, double Y)[] SampleClover(int leaves, double depth, double phaseOffset)
    {
        return SamplePolar(theta =>
        {
            double wave = Math.Abs(Math.Cos(leaves * 0.5 * (theta + Math.PI / 2.0 + phaseOffset)));
            double petal = Math.Pow(wave, 0.72);
            return (1.0 - depth) + depth * petal;
        });
    }

    private static (double X, double Y)[] SampleStar(int points, double innerRatio)
    {
        var verts = new (double X, double Y)[points * 2];
        for (int i = 0; i < points * 2; i++)
        {
            double theta = -Math.PI / 2.0 + Math.PI * i / points;
            double r = (i % 2 == 0) ? 1.0 : innerRatio;
            verts[i] = (Math.Cos(theta) * r, Math.Sin(theta) * r);
        }
        return SampleRoundedPolygon(verts, 0.16);
    }

    private static (double X, double Y)[] SampleRegularRoundedPolygon(int sides, double startAngle, double cornerRounding)
    {
        var verts = new (double X, double Y)[sides];
        for (int i = 0; i < sides; i++)
        {
            double angle = startAngle + 2.0 * Math.PI * i / sides;
            verts[i] = (Math.Cos(angle), Math.Sin(angle));
        }
        return SampleRoundedPolygon(verts, cornerRounding);
    }

    private static (double X, double Y)[] SampleRoundedPolygon((double X, double Y)[] vertices, double cornerRounding)
    {
        int n = vertices.Length;
        double rFrac = Math.Clamp(cornerRounding, 0.02, 0.45);
        var dense = new List<(double X, double Y)>(n * 14);

        for (int i = 0; i < n; i++)
        {
            var prev = vertices[(i - 1 + n) % n];
            var curr = vertices[i];
            var next = vertices[(i + 1) % n];

            var inPt = (curr.X + (prev.X - curr.X) * rFrac, curr.Y + (prev.Y - curr.Y) * rFrac);
            var outPt = (curr.X + (next.X - curr.X) * rFrac, curr.Y + (next.Y - curr.Y) * rFrac);

            const int arcSteps = 8;
            for (int s = 0; s <= arcSteps; s++)
            {
                double u = s / (double)arcSteps;
                double oneMinus = 1.0 - u;
                double x = oneMinus * oneMinus * inPt.Item1 + 2.0 * oneMinus * u * curr.X + u * u * outPt.Item1;
                double y = oneMinus * oneMinus * inPt.Item2 + 2.0 * oneMinus * u * curr.Y + u * u * outPt.Item2;
                dense.Add((x, y));
            }
        }

        return ResampleUniform(dense);
    }

    private static (double X, double Y)[] SampleArch()
    {
        var dense = new List<(double X, double Y)>(64);
        for (int i = 0; i <= 24; i++)
        {
            double a = Math.PI + Math.PI * i / 24.0;
            dense.Add((Math.Cos(a) * 0.94, Math.Sin(a) * 0.94));
        }
        dense.Add((0.94, 0.72));
        dense.Add((0.84, 0.92));
        dense.Add((0.68, 0.95));
        dense.Add((-0.68, 0.95));
        dense.Add((-0.84, 0.92));
        dense.Add((-0.94, 0.72));
        return ResampleUniform(dense);
    }

    private static (double X, double Y)[] SampleSemiCircle()
    {
        var dense = new List<(double X, double Y)>(48);
        for (int i = 0; i <= 28; i++)
        {
            double a = Math.PI + Math.PI * i / 28.0;
            dense.Add((Math.Cos(a) * 0.98, 0.38 + Math.Sin(a) * 0.98));
        }
        dense.Add((0.90, 0.50));
        dense.Add((-0.90, 0.50));
        return ResampleUniform(dense);
    }

    private static (double X, double Y)[] SampleGhostish()
    {
        var dense = new List<(double X, double Y)>(64);
        for (int i = 0; i <= 24; i++)
        {
            double a = Math.PI + Math.PI * i / 24.0;
            dense.Add((Math.Cos(a) * 0.88, -0.05 + Math.Sin(a) * 0.88));
        }
        dense.Add((0.88, 0.72));
        for (int i = 0; i <= 24; i++)
        {
            double u = i / 24.0;
            double x = 0.88 - 1.76 * u;
            double y = 0.82 + 0.13 * Math.Sin(u * Math.PI * 5.0);
            dense.Add((x, y));
        }
        dense.Add((-0.88, 0.72));
        return ResampleUniform(dense);
    }

    private static (double X, double Y)[] SamplePixelCircle()
    {
        var verts = new (double X, double Y)[]
        {
            (-0.42, -0.96), (0.42, -0.96),
            (0.42, -0.78), (0.78, -0.78),
            (0.78, -0.42), (0.96, -0.42),
            (0.96, 0.42), (0.78, 0.42),
            (0.78, 0.78), (0.42, 0.78),
            (0.42, 0.96), (-0.42, 0.96),
            (-0.42, 0.78), (-0.78, 0.78),
            (-0.78, 0.42), (-0.96, 0.42),
            (-0.96, -0.42), (-0.78, -0.42),
            (-0.78, -0.78), (-0.42, -0.78)
        };
        return SampleRoundedPolygon(verts, 0.08);
    }

    private static (double X, double Y)[] SampleHeart()
    {
        var raw = new (double X, double Y)[SampleCount];
        for (int i = 0; i < SampleCount; i++)
        {
            double t = 2.0 * Math.PI * i / SampleCount;
            double sinT = Math.Sin(t);
            double x = 16.0 * sinT * sinT * sinT;
            double y = -(13.0 * Math.Cos(t) - 5.0 * Math.Cos(2 * t) - 2.0 * Math.Cos(3 * t) - Math.Cos(4 * t));
            raw[i] = (x, y);
        }
        return ResampleUniform(raw);
    }

    private static (double X, double Y)[] ResampleUniform(IReadOnlyList<(double X, double Y)> source)
    {
        int m = source.Count;
        var cum = new double[m + 1];
        for (int i = 0; i < m; i++)
        {
            var p0 = source[i];
            var p1 = source[(i + 1) % m];
            double dx = p1.X - p0.X;
            double dy = p1.Y - p0.Y;
            cum[i + 1] = cum[i] + Math.Sqrt(dx * dx + dy * dy);
        }

        double total = Math.Max(1e-6, cum[m]);
        var resampled = new (double X, double Y)[SampleCount];
        int seg = 0;
        double minX = double.MaxValue, maxX = double.MinValue;
        double minY = double.MaxValue, maxY = double.MinValue;

        for (int i = 0; i < SampleCount; i++)
        {
            double targetDist = total * i / SampleCount;
            while (seg < m - 1 && cum[seg + 1] < targetDist)
                seg++;

            double segLen = Math.Max(1e-8, cum[seg + 1] - cum[seg]);
            double localT = Math.Clamp((targetDist - cum[seg]) / segLen, 0.0, 1.0);
            var p0 = source[seg];
            var p1 = source[(seg + 1) % m];
            double x = p0.X + (p1.X - p0.X) * localT;
            double y = p0.Y + (p1.Y - p0.Y) * localT;
            resampled[i] = (x, y);

            if (x < minX) minX = x;
            if (x > maxX) maxX = x;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }

        double cx = (minX + maxX) * 0.5;
        double cy = (minY + maxY) * 0.5;
        double halfSpan = Math.Max(1e-6, Math.Max(maxX - minX, maxY - minY) * 0.5);
        for (int i = 0; i < SampleCount; i++)
        {
            resampled[i] = ((resampled[i].X - cx) / halfSpan, (resampled[i].Y - cy) / halfSpan);
        }

        AlignToTopClockwise(resampled);
        return resampled;
    }

    private static (double X, double Y)[] Normalize((double X, double Y)[] pts, double maxExtent)
    {
        double scale = 1.0 / Math.Max(1e-6, maxExtent);
        for (int i = 0; i < pts.Length; i++)
            pts[i] = (pts[i].X * scale, pts[i].Y * scale);
        return pts;
    }

    private static void AlignToTopClockwise((double X, double Y)[] pts)
    {
        double area2 = 0;
        for (int i = 0; i < pts.Length; i++)
        {
            var a = pts[i];
            var b = pts[(i + 1) % pts.Length];
            area2 += a.X * b.Y - b.X * a.Y;
        }
        if (area2 < 0)
            Array.Reverse(pts);

        int bestIdx = 0;
        double bestScore = double.MaxValue;
        for (int i = 0; i < pts.Length; i++)
        {
            double angle = Math.Atan2(pts[i].Y, pts[i].X);
            double diff = Math.Abs(NormalizeAngle(angle - (-Math.PI / 2.0)));
            if (diff < bestScore)
            {
                bestScore = diff;
                bestIdx = i;
            }
        }

        if (bestIdx == 0) return;
        var rotated = new (double X, double Y)[pts.Length];
        for (int i = 0; i < pts.Length; i++)
            rotated[i] = pts[(bestIdx + i) % pts.Length];
        Array.Copy(rotated, pts, pts.Length);
    }

    private static double NormalizeAngle(double a)
    {
        while (a > Math.PI) a -= 2.0 * Math.PI;
        while (a < -Math.PI) a += 2.0 * Math.PI;
        return a;
    }
}
