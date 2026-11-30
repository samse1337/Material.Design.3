using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Demo;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        M3ThemeManager.Instance.Initialize();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var args = desktop.Args;
            if (args is not null)
            {
                for (int i = 0; i < args.Length - 1; i++)
                {
                    if (string.Equals(args[i], "--export-previews", StringComparison.OrdinalIgnoreCase))
                    {
                        var outputDir = args[i + 1];
                        Dispatcher.UIThread.Post(async () => await PreviewExporter.RunAsync(desktop, outputDir));
                        base.OnFrameworkInitializationCompleted();
                        return;
                    }
                }
            }

            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
