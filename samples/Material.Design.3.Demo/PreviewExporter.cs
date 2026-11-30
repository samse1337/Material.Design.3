using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using MaterialDesign3.Controls;
using MaterialDesign3.Demo.Views;
using MaterialDesign3.Shapes;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Demo;

internal static class PreviewExporter
{
    public static async Task RunAsync(IClassicDesktopStyleApplicationLifetime desktop, string outputDir)
    {
        try
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Directory.CreateDirectory(outputDir);

            // Render inside an unconstrained ScrollViewer at 96 DPI using LayoutTransformControl
            // for crisp 2x scaling without triggering Avalonia 12's non-96-DPI BoxShadow transform bug.
            var scrollHost = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
                VerticalScrollBarVisibility = ScrollBarVisibility.Hidden
            };

            var hostWindow = new Window
            {
                Width = 1400,
                Height = 900,
                Background = Brushes.Transparent,
                ShowInTaskbar = false,
                WindowDecorations = WindowDecorations.None,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Position = new PixelPoint(-24000, -24000),
                Content = scrollHost
            };
            desktop.MainWindow = hostWindow;
            hostWindow.Show();

            // 1. Export brand icon (256x256 @ 2x)
            await ExportIconAsync(scrollHost, Path.Combine(outputDir, "icon.png"));

            // 2. Export Hero Dark & Hero Light using a real MainWindow shell moved into a scalable container
            await ExportHeroAsync(scrollHost, "m3-baseline", M3ThemeMode.Dark, Path.Combine(outputDir, "hero-dark.png"));
            await ExportHeroAsync(scrollHost, "google-blue", M3ThemeMode.Light, Path.Combine(outputDir, "hero-light.png"));

            // 3. Export full-height category showcase sheets
            var sheets = new (string FileName, string PresetId, M3ThemeMode Mode, Func<Control> Factory)[]
            {
                ("actions.png", "m3-baseline", M3ThemeMode.Light, () => new ActionsPage()),
                ("communication.png", "m3-baseline", M3ThemeMode.Light, () => new CommunicationPage()),
                ("containment.png", "m3-baseline", M3ThemeMode.Light, () => new ContainmentPage()),
                ("navigation.png", "m3-baseline", M3ThemeMode.Light, () => new Views.NavigationPage()),
                ("selection.png", "m3-baseline", M3ThemeMode.Light, () => new SelectionPage()),
                ("inputs.png", "m3-baseline", M3ThemeMode.Light, () => new InputsPage()),
                ("motion-lab.png", "m3-baseline", M3ThemeMode.Dark, () => new MotionLabPage()),
                ("desktop-extended.png", "m3-baseline", M3ThemeMode.Light, () => new ExtendedPage())
            };

            foreach (var (fileName, presetId, mode, factory) in sheets)
            {
                M3ThemeManager.Instance.ApplyPreset(presetId, mode);

                var page = factory();
                // Trim redundant bottom FAB clearance in standalone sheet captures.
                page.Margin = new Thickness(0, 0, 0, -56);

                var card = new Border
                {
                    Width = 1080,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    CornerRadius = new CornerRadius(20),
                    BorderThickness = new Thickness(1),
                    ClipToBounds = true,
                    Child = page
                };
                card.Bind(Border.BackgroundProperty, card.GetResourceObservable("M3Surface"));
                card.Bind(Border.BorderBrushProperty, card.GetResourceObservable("M3OutlineVariant"));

                scrollHost.Content = card;
                await WaitForSettledLayoutAsync(card, 650);

                card.Measure(new Size(1080, double.PositiveInfinity));
                double height = Math.Max(480, Math.Ceiling(card.DesiredSize.Height));
                double scale = height > 2200 ? 1.5 : 2.0;

                var scaled = new LayoutTransformControl
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    LayoutTransform = new ScaleTransform(scale, scale)
                };
                scrollHost.Content = null;
                scaled.Child = card;
                scrollHost.Content = scaled;

                var targetSize = new Size(1080 * scale, height * scale);
                scaled.Measure(targetSize);
                scaled.Arrange(new Rect(targetSize));
                await WaitForSettledLayoutAsync(scaled, 220);

                RenderVisual96Dpi(scaled, targetSize, Path.Combine(outputDir, fileName));
            }

            hostWindow.Close();
            desktop.Shutdown(0);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Preview export failed: {ex}");
            desktop.Shutdown(1);
        }
    }

    private static async Task ExportIconAsync(ScrollViewer scrollHost, string outputPath)
    {
        var iconCard = new Grid
        {
            Width = 128,
            Height = 128,
            Background = Brushes.Transparent,
            Children =
            {
                new Border
                {
                    Width = 120,
                    Height = 120,
                    CornerRadius = new CornerRadius(30),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Background = new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                        GradientStops =
                        {
                            new GradientStop(Color.Parse("#4F378B"), 0),
                            new GradientStop(Color.Parse("#6750A4"), 0.55),
                            new GradientStop(Color.Parse("#7F67BE"), 1)
                        }
                    },
                    Child = new Grid
                    {
                        Children =
                        {
                            new M3MorphShape
                            {
                                Width = 98,
                                Height = 98,
                                Shape = M3ShapeKind.Cookie8,
                                ActiveShape = M3ShapeKind.Cookie8,
                                Fill = new SolidColorBrush(Color.Parse("#EADDFF"), 0.22),
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = "M3",
                                FontSize = 42,
                                FontWeight = FontWeight.Bold,
                                Foreground = Brushes.White,
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            }
                        }
                    }
                }
            }
        };

        var scaled = new LayoutTransformControl
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            LayoutTransform = new ScaleTransform(2.0, 2.0),
            Child = iconCard
        };
        scrollHost.Content = scaled;
        var targetSize = new Size(256, 256);
        scaled.Measure(targetSize);
        scaled.Arrange(new Rect(targetSize));
        await WaitForSettledLayoutAsync(scaled, 280);
        RenderVisual96Dpi(scaled, targetSize, outputPath);
    }

    private static async Task ExportHeroAsync(ScrollViewer scrollHost, string presetId, M3ThemeMode mode, string outputPath)
    {
        M3ThemeManager.Instance.ApplyPreset(presetId, mode);

        var tempShell = new MainWindow();
        var shellRoot = (Control)tempShell.Content!;
        tempShell.Content = null;

        var frame = new Border
        {
            Width = 1240,
            Height = 800,
            CornerRadius = new CornerRadius(16),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Child = shellRoot
        };
        frame.Bind(Border.BackgroundProperty, frame.GetResourceObservable("M3Surface"));
        frame.Bind(Border.BorderBrushProperty, frame.GetResourceObservable("M3OutlineVariant"));

        const double scale = 2.0;
        var scaled = new LayoutTransformControl
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            LayoutTransform = new ScaleTransform(scale, scale),
            Child = frame
        };

        scrollHost.Content = scaled;
        tempShell.PART_NavRail.IsExpanded = true;
        await WaitForSettledLayoutAsync(scaled, 800);

        var targetSize = new Size(1240 * scale, 800 * scale);
        scaled.Measure(targetSize);
        scaled.Arrange(new Rect(targetSize));
        await WaitForSettledLayoutAsync(scaled, 220);

        RenderVisual96Dpi(scaled, targetSize, outputPath);
    }

    private static async Task WaitForSettledLayoutAsync(Control control, int delayMs)
    {
        await Task.Delay(delayMs);
        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            control.InvalidateMeasure();
            control.UpdateLayout();
        }, DispatcherPriority.Render);
        await Task.Delay(80);
    }

    private static void RenderVisual96Dpi(Visual visual, Size pixelLogicalSize, string outputPath)
    {
        var pixelSize = new PixelSize(
            Math.Max(1, (int)Math.Round(pixelLogicalSize.Width)),
            Math.Max(1, (int)Math.Round(pixelLogicalSize.Height)));
        var dpi = new Vector(96.0, 96.0);

        using var bitmap = new RenderTargetBitmap(pixelSize, dpi);
        bitmap.Render(visual);
        bitmap.Save(outputPath, new PngBitmapEncoderOptions());
    }
}
