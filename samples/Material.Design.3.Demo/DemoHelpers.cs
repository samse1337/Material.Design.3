using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using MaterialDesign3.Controls;

namespace MaterialDesign3.Demo;

internal static class DemoHelpers
{
    public static StackPanel CreatePageStack(string title, string description)
    {
        var titleBlock = new TextBlock { Text = title, Classes = { "m3-headline-m" } };
        var descBlock = new TextBlock
        {
            Text = description,
            Classes = { "m3-body-m" },
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.82
        };

        return new StackPanel
        {
            Spacing = 20,
            Margin = new Thickness(28, 24, 28, 84),
            Children =
            {
                new StackPanel { Spacing = 6, Children = { titleBlock, descBlock } }
            }
        };
    }

    public static M3Card SectionCard(string title, string? subtitle, Control body, M3CardVariant variant = M3CardVariant.Filled)
    {
        var stack = new StackPanel { Spacing = 14 };
        var headerStack = new StackPanel
        {
            Spacing = 3,
            Children = { new TextBlock { Text = title, Classes = { "m3-title-m" } } }
        };
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            headerStack.Children.Add(new TextBlock
            {
                Text = subtitle,
                Classes = { "m3-body-s" },
                TextWrapping = TextWrapping.Wrap
            });
        }
        stack.Children.Add(headerStack);
        stack.Children.Add(body);

        return new M3Card
        {
            Variant = variant,
            CardCornerRadius = new CornerRadius(16),
            CardPadding = new Thickness(20),
            Content = stack
        };
    }

    public static TextBlock Caption(string text)
    {
        var tb = new TextBlock
        {
            Text = text,
            Classes = { "m3-label-m" },
            VerticalAlignment = VerticalAlignment.Center
        };
        tb.Bind(TextBlock.ForegroundProperty, tb.GetResourceObservable("M3OnSurfaceVariant"));
        return tb;
    }

    public static WriteableBitmap CreateAbstractArt(Color c1, Color c2, Color c3, int seed)
    {
        const int w = 480;
        const int h = 280;
        var bmp = new WriteableBitmap(new PixelSize(w, h), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using var fb = bmp.Lock();
        byte[] buf = new byte[w * h * 4];

        for (int y = 0; y < h; y++)
        {
            double ny = y / (double)h;
            for (int x = 0; x < w; x++)
            {
                double nx = x / (double)w;
                double wave1 = 0.5 + 0.5 * Math.Sin(nx * 4.2 + ny * 2.1 + seed * 1.1);
                double wave2 = 0.5 + 0.5 * Math.Cos(nx * 2.6 - ny * 3.8 + seed * 0.7);
                double d = Math.Sqrt((nx - 0.65) * (nx - 0.65) + (ny - 0.35) * (ny - 0.35));
                double glow = Math.Exp(-d * 3.4);

                double r = Lerp(c1.R, c2.R, wave1) * (1 - glow * 0.45) + c3.R * glow * 0.45 + wave2 * 18;
                double g = Lerp(c1.G, c2.G, wave1) * (1 - glow * 0.45) + c3.G * glow * 0.45 + wave2 * 18;
                double b = Lerp(c1.B, c2.B, wave1) * (1 - glow * 0.45) + c3.B * glow * 0.45 + wave2 * 18;

                int idx = (y * w + x) * 4;
                buf[idx + 0] = (byte)Math.Clamp(b, 0, 255);
                buf[idx + 1] = (byte)Math.Clamp(g, 0, 255);
                buf[idx + 2] = (byte)Math.Clamp(r, 0, 255);
                buf[idx + 3] = 255;
            }
        }
        Marshal.Copy(buf, 0, fb.Address, buf.Length);
        return bmp;
    }

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
}
