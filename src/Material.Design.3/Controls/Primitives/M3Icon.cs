using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MaterialDesign3.Controls;

public enum M3IconKind
{
    TwinsLogo,
    Home,
    Play,
    Pause,
    Gamepad,
    Globe,
    Accounts,
    Workshop,
    Settings,
    Menu,
    MenuOpen,
    Search,
    Refresh,
    Add,
    Remove,
    ChevronDown,
    ChevronUp,
    ChevronLeft,
    ChevronRight,
    ArrowUp,
    ArrowBack,
    ArrowForward,
    Check,
    Close,
    Minimize,
    Maximize,
    DarkMode,
    LightMode,
    Shield,
    Download,
    Upload,
    Folder,
    Delete,
    Edit,
    Palette,
    Person,
    Logout,
    Visibility,
    VisibilityOff,
    Bolt,
    Drag,
    Sparkle,
    Clock,
    Info,
    QrCode,
    Skin,
    Tune,
    Layers,
    Terrain,
    Cube,
    Explore,
    Star,
    Favorite,
    Share,
    Bookmark,
    Calendar,
    Mail,
    Notifications,
    Warning,
    Error,
    Help,
    MoreVert,
    MoreHoriz,
    Filter,
    Sort,
    Copy,
    Undo,
    Redo,
    FormatBold,
    FormatItalic,
    FormatUnderlined,
    AttachFile,
    Image,
    Camera,
    Mic,
    VolumeUp,
    SkipNext,
    SkipPrevious,
    Send,
    Lock,
    Unlock,
    Key,
    Inbox,
    Archive,
    Label,
    Location,
    Phone,
    Wifi,
    Bluetooth,
    InboxCheck,
    Sliders,
    Widgets,
    Animation,
    Navigation,
    TextFields
}

/// <summary>
/// 24x24 optical-grid Material Symbols Rounded vector icon control.
/// Supports Outlined vs Filled dual-state rendering across 85+ standard icons.
/// </summary>
public sealed class M3Icon : Control
{
    private enum DrawMode { Stroke, Fill }
    private sealed record IconSpec(Geometry Geometry, DrawMode Mode);

    private static readonly Dictionary<(M3IconKind, bool), IconSpec> Cache = new();

    public static readonly StyledProperty<M3IconKind> KindProperty =
        AvaloniaProperty.Register<M3Icon, M3IconKind>(nameof(Kind), M3IconKind.Home);

    public static readonly StyledProperty<bool> IsFilledProperty =
        AvaloniaProperty.Register<M3Icon, bool>(nameof(IsFilled), false);

    public static readonly StyledProperty<IBrush?> ForegroundProperty =
        AvaloniaProperty.Register<M3Icon, IBrush?>(nameof(Foreground));

    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<M3Icon, double>(nameof(Size), 20.0);

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<M3Icon, double>(nameof(StrokeThickness), 1.85);

    public M3IconKind Kind
    {
        get => GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    public bool IsFilled
    {
        get => GetValue(IsFilledProperty);
        set => SetValue(IsFilledProperty, value);
    }

    public IBrush? Foreground
    {
        get => GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    static M3Icon()
    {
        AffectsRender<M3Icon>(KindProperty, IsFilledProperty, ForegroundProperty, SizeProperty, StrokeThicknessProperty);
        AffectsMeasure<M3Icon>(SizeProperty);
    }

    public M3Icon()
    {
        IsHitTestVisible = false;
    }

    protected override Size MeasureOverride(Size availableSize) => new(Size, Size);

    public override void Render(DrawingContext context)
    {
        double box = Math.Min(Bounds.Width, Bounds.Height);
        if (box <= 0) box = Size;
        if (box <= 0) return;

        IBrush brush = Foreground
            ?? this.FindResource("M3OnSurfaceVariant") as IBrush
            ?? Brushes.White;

        var spec = ResolveSpec(Kind, IsFilled);
        double scale = box / 24.0;
        double offsetX = (Bounds.Width - box) / 2.0;
        double offsetY = (Bounds.Height - box) / 2.0;

        var transform = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(offsetX, offsetY);
        using (context.PushTransform(transform))
        {
            if (spec.Mode == DrawMode.Fill)
            {
                context.DrawGeometry(brush, null, spec.Geometry);
            }
            else
            {
                var pen = new Pen(brush, StrokeThickness, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
                context.DrawGeometry(null, pen, spec.Geometry);
            }
        }
    }

    public static bool TryGetRawPath(M3IconKind kind, bool filled, out string path)
    {
        (path, _) = GetDefinition(kind, filled);
        return !string.IsNullOrWhiteSpace(path);
    }

    internal static Geometry GetCachedGeometry(M3IconKind kind, bool filled) =>
        ResolveSpec(kind, filled).Geometry;

    private static IconSpec ResolveSpec(M3IconKind kind, bool filled)
    {
        if (Cache.TryGetValue((kind, filled), out var cached))
            return cached;

        var (path, mode) = GetDefinition(kind, filled);
        var spec = new IconSpec(Geometry.Parse(path), mode);
        Cache[(kind, filled)] = spec;
        return spec;
    }

    private static (string Path, DrawMode Mode) GetDefinition(M3IconKind kind, bool filled) => kind switch
    {
        M3IconKind.TwinsLogo => ("M8.02 2.74A2.86 2.86 0 0 1 13.33 4.89L9.55 14.24A2.86 2.86 0 0 1 4.24 12.10ZM15.98 21.26A2.86 2.86 0 0 1 10.67 19.11L14.45 9.76A2.86 2.86 0 0 1 19.76 11.90Z", DrawMode.Fill),

        M3IconKind.Home => filled
            ? ("M4 19V10.5C4 9.85 4.3 9.25 4.82 8.86L10.82 4.36C11.52 3.84 12.48 3.84 13.18 4.36L19.18 8.86C19.7 9.25 20 9.85 20 10.5V19C20 20.1 19.1 21 18 21H14.5V15C14.5 14.17 13.83 13.5 13 13.5H11C10.17 13.5 9.5 14.17 9.5 15V21H6C4.9 21 4 20.1 4 19Z", DrawMode.Fill)
            : ("M4.5 19.5V10.5C4.5 9.95 4.76 9.43 5.2 9.1L11.2 4.6C11.68 4.24 12.32 4.24 12.8 4.6L18.8 9.1C19.24 9.43 19.5 9.95 19.5 10.5V19.5C19.5 20.05 19.05 20.5 18.5 20.5H14.5V15C14.5 14.17 13.83 13.5 13 13.5H11C10.17 13.5 9.5 14.17 9.5 15V20.5H5.5C4.95 20.5 4.5 20.05 4.5 19.5Z", DrawMode.Stroke),

        M3IconKind.Play => filled
            ? ("M7 6.3C7 5.24 8.14 4.58 9.06 5.12L18.36 10.82C19.23 11.35 19.23 12.65 18.36 13.18L9.06 18.88C8.14 19.42 7 18.76 7 17.7V6.3Z", DrawMode.Fill)
            : ("M7.5 6.8C7.5 5.95 8.42 5.42 9.15 5.86L17.85 11.06C18.55 11.48 18.55 12.52 17.85 12.94L9.15 18.14C8.42 18.58 7.5 18.05 7.5 17.2V6.8Z", DrawMode.Stroke),

        M3IconKind.Pause => filled
            ? ("M6.5 5H10V19H6.5ZM14 5H17.5V19H14Z", DrawMode.Fill)
            : ("M8 5.5V18.5M16 5.5V18.5", DrawMode.Stroke),

        M3IconKind.Gamepad => filled
            ? ("M6 6H18C20.21 6 22 7.79 22 10V15C22 16.66 20.66 18 19 18C17.9 18 16.89 17.4 16.36 16.44L15.56 15H8.44L7.64 16.44C7.11 17.4 6.1 18 5 18C3.34 18 2 16.66 2 15V10C2 7.79 3.79 6 6 6ZM7 9.5V11H5.5V12.5H7V14H8.5V12.5H10V11H8.5V9.5H7ZM15.5 13.2A1 1 0 1 0 15.5 11.2A1 1 0 1 0 15.5 13.2ZM18 11.2A1 1 0 1 0 18 9.2A1 1 0 1 0 18 11.2Z", DrawMode.Fill)
            : ("M6.5 6.5H17.5C19.71 6.5 21.5 8.29 21.5 10.5V15C21.5 16.38 20.38 17.5 19 17.5C18.08 17.5 17.24 17 16.8 16.2L15.9 14.5H8.1L7.2 16.2C6.76 17 5.92 17.5 5 17.5C3.62 17.5 2.5 16.38 2.5 15V10.5C2.5 8.29 4.29 6.5 6.5 6.5ZM6 11.5H9.5M7.75 9.75V13.25M15.2 12.6A0.5 0.5 0 1 0 15.2 11.6A0.5 0.5 0 1 0 15.2 12.6ZM17.6 10.6A0.5 0.5 0 1 0 17.6 9.6A0.5 0.5 0 1 0 17.6 10.6Z", DrawMode.Stroke),

        M3IconKind.Globe => ("M12 3A9 9 0 1 0 12 21A9 9 0 1 0 12 3ZM3.4 12H20.6M12 3C14.5 5.4 15.8 8.6 15.8 12C15.8 15.4 14.5 18.6 12 21M12 3C9.5 5.4 8.2 8.6 8.2 12C8.2 15.4 9.5 18.6 12 21", DrawMode.Stroke),

        M3IconKind.Accounts => filled
            ? ("M9.5 11C11.43 11 13 9.43 13 7.5C13 5.57 11.43 4 9.5 4C7.57 4 6 5.57 6 7.5C6 9.43 7.57 11 9.5 11ZM16.5 11C17.88 11 19 9.88 19 8.5C19 7.12 17.88 6 16.5 6C15.12 6 14 7.12 14 8.5C14 9.88 15.12 11 16.5 11ZM9.5 13C6.67 13 3 14.42 3 17.25V19C3 19.55 3.45 20 4 20H15C15.55 20 16 19.55 16 19V17.25C16 14.42 12.33 13 9.5 13ZM16.5 13.5C15.8 13.5 15.16 13.62 14.62 13.81C15.96 14.77 17 16.03 17 17.6V20H20C20.55 20 21 19.55 21 19V17.25C21 15.17 18.55 13.5 16.5 13.5Z", DrawMode.Fill)
            : ("M9.5 10.5A3 3 0 1 0 9.5 4.5A3 3 0 1 0 9.5 10.5ZM16.2 10.5A2.4 2.4 0 1 0 16.2 5.7A2.4 2.4 0 1 0 16.2 10.5ZM3.8 19.5V17.5C3.8 15.2 6.3 13.8 9.5 13.8C12.7 13.8 15.2 15.2 15.2 17.5V19.5M17.2 14.2C19.1 14.7 20.4 15.8 20.4 17.5V19.5", DrawMode.Stroke),

        M3IconKind.Workshop => filled
            ? ("M12 3L4.5 7.5V16.5L12 21L19.5 16.5V7.5L12 3ZM12 5.4L17 8.4L12 11.4L7 8.4L12 5.4ZM6.5 10.3L11 13V18.4L6.5 15.7V10.3ZM17.5 10.3V15.7L13 18.4V13L17.5 10.3Z", DrawMode.Fill)
            : ("M12 3.2L4.5 7.6V16.4L12 20.8L19.5 16.4V7.6L12 3.2ZM4.8 7.8L12 12L19.2 7.8M12 12V20.5", DrawMode.Stroke),

        M3IconKind.Settings => filled
            ? ("M19.14 12.94C19.18 12.64 19.2 12.33 19.2 12C19.2 11.67 19.18 11.36 19.13 11.06L21.16 9.48C21.34 9.34 21.39 9.07 21.28 8.87L19.36 5.55C19.24 5.33 18.99 5.26 18.77 5.33L16.38 6.29C15.88 5.91 15.35 5.59 14.76 5.35L14.4 2.81C14.36 2.57 14.16 2.4 13.92 2.4H10.08C9.84 2.4 9.65 2.57 9.61 2.81L9.25 5.35C8.66 5.59 8.12 5.92 7.63 6.29L5.24 5.33C5.02 5.25 4.77 5.33 4.65 5.55L2.74 8.87C2.62 9.08 2.66 9.34 2.86 9.48L4.89 11.06C4.84 11.36 4.8 11.69 4.8 12C4.8 12.31 4.82 12.64 4.87 12.94L2.84 14.52C2.66 14.66 2.61 14.93 2.72 15.13L4.64 18.45C4.76 18.67 5.01 18.74 5.23 18.67L7.62 17.71C8.12 18.09 8.65 18.41 9.24 18.65L9.6 21.19C9.65 21.43 9.84 21.6 10.08 21.6H13.92C14.16 21.6 14.36 21.43 14.39 21.19L14.75 18.65C15.34 18.41 15.88 18.09 16.37 17.71L18.76 18.67C18.98 18.75 19.23 18.67 19.35 18.45L21.27 15.13C21.39 14.91 21.34 14.66 21.15 14.52L19.14 12.94ZM12 15.4C10.12 15.4 8.6 13.88 8.6 12C8.6 10.12 10.12 8.6 12 8.6C13.88 8.6 15.4 10.12 15.4 12C15.4 13.88 13.88 15.4 12 15.4Z", DrawMode.Fill)
            : ("M12 15A3 3 0 1 0 12 9A3 3 0 1 0 12 15ZM19.4 15A1.65 1.65 0 0 0 19.73 16.82L19.79 16.88A2 2 0 1 1 16.96 19.71L16.9 19.65A1.65 1.65 0 0 0 15.08 19.32A1.65 1.65 0 0 0 14.08 20.83V21A2 2 0 1 1 10.08 21V20.91A1.65 1.65 0 0 0 9 19.4A1.65 1.65 0 0 0 7.18 19.73L7.12 19.79A2 2 0 1 1 4.29 16.96L4.35 16.9A1.65 1.65 0 0 0 4.68 15.08A1.65 1.65 0 0 0 3.17 14.08H3A2 2 0 1 1 3 10.08H3.09A1.65 1.65 0 0 0 4.6 9A1.65 1.65 0 0 0 4.27 7.18L4.21 7.12A2 2 0 1 1 7.04 4.29L7.1 4.35A1.65 1.65 0 0 0 8.92 4.68H9A1.65 1.65 0 0 0 10 3.17V3A2 2 0 1 1 14 3V3.09A1.65 1.65 0 0 0 15 4.6A1.65 1.65 0 0 0 16.82 4.27L16.88 4.21A2 2 0 1 1 19.71 7.04L19.65 7.1A1.65 1.65 0 0 0 19.32 8.92V9A1.65 1.65 0 0 0 20.83 10H21A2 2 0 1 1 21 14H20.91A1.65 1.65 0 0 0 19.4 15Z", DrawMode.Stroke),

        M3IconKind.Menu => ("M4 7H20M4 12H20M4 17H20", DrawMode.Stroke),
        M3IconKind.MenuOpen => ("M3.5 7H15.5M3.5 12H12.5M3.5 17H15.5M20.5 8.5L17 12L20.5 15.5", DrawMode.Stroke),
        M3IconKind.Search => ("M11 17.5A6.5 6.5 0 1 0 11 4.5A6.5 6.5 0 1 0 11 17.5ZM15.8 15.8L20 20", DrawMode.Stroke),
        M3IconKind.Refresh => ("M19.5 12A7.5 7.5 0 1 1 17.3 6.7L19.5 8.8M19.5 4.5V8.8H15.2", DrawMode.Stroke),
        M3IconKind.Add => ("M12 5V19M5 12H19", DrawMode.Stroke),
        M3IconKind.Remove => ("M5 12H19", DrawMode.Stroke),
        M3IconKind.ChevronDown => ("M6.5 9.5L12 15L17.5 9.5", DrawMode.Stroke),
        M3IconKind.ChevronUp => ("M6.5 14.5L12 9L17.5 14.5", DrawMode.Stroke),
        M3IconKind.ChevronLeft => ("M14.5 6.5L9 12L14.5 17.5", DrawMode.Stroke),
        M3IconKind.ChevronRight => ("M9.5 6.5L15 12L9.5 17.5", DrawMode.Stroke),
        M3IconKind.ArrowUp => ("M6.5 14.5L12 9L17.5 14.5", DrawMode.Stroke),
        M3IconKind.ArrowBack => ("M19 12H5M11 6L5 12L11 18", DrawMode.Stroke),
        M3IconKind.ArrowForward => ("M5 12H19M13 6L19 12L13 18", DrawMode.Stroke),
        M3IconKind.Check => ("M5 12.5L9.5 17L19 7.5", DrawMode.Stroke),
        M3IconKind.Close => ("M6.5 6.5L17.5 17.5M17.5 6.5L6.5 17.5", DrawMode.Stroke),
        M3IconKind.Minimize => ("M6 12H18", DrawMode.Stroke),
        M3IconKind.Maximize => ("M6.5 6.5H17.5V17.5H6.5Z", DrawMode.Stroke),

        M3IconKind.DarkMode => filled
            ? ("M12 3C7.03 3 3 7.03 3 12C3 16.97 7.03 21 12 21C16.38 21 20.03 17.87 20.84 13.73C20.95 13.17 20.36 12.74 19.86 13.02C18.78 13.62 17.53 13.95 16.2 13.95C12.06 13.95 8.7 10.59 8.7 6.45C8.7 5.39 8.92 4.38 9.31 3.47C9.53 2.95 9.09 2.41 8.54 2.5C8.36 2.53 8.18 2.57 8 2.61", DrawMode.Fill)
            : ("M20 14.5A8 8 0 0 1 9.5 4A8 8 0 1 0 20 14.5Z", DrawMode.Stroke),

        M3IconKind.LightMode => ("M12 16A4 4 0 1 0 12 8A4 4 0 1 0 12 16ZM12 3V4.8M12 19.2V21M3 12H4.8M19.2 12H21M5.6 5.6L6.9 6.9M17.1 17.1L18.4 18.4M18.4 5.6L17.1 6.9M6.9 17.1L5.6 18.4", DrawMode.Stroke),

        M3IconKind.Shield => filled
            ? ("M12 2.5L4.5 5.8V11.3C4.5 16.25 7.7 20.77 12 22C16.3 20.77 19.5 16.25 19.5 11.3V5.8L12 2.5ZM10.7 15.6L7.4 12.3L8.8 10.9L10.7 12.8L15.2 8.3L16.6 9.7L10.7 15.6Z", DrawMode.Fill)
            : ("M12 3L4.5 6.2V11.4C4.5 16 7.6 20.1 12 21.3C16.4 20.1 19.5 16 19.5 11.4V6.2L12 3ZM9 12.2L11 14.2L15.2 10", DrawMode.Stroke),

        M3IconKind.Download => ("M12 4V15M7.5 11L12 15.5L16.5 11M5 19.5H19", DrawMode.Stroke),
        M3IconKind.Upload => ("M12 15V4M7.5 8L12 3.5L16.5 8M5 19.5H19", DrawMode.Stroke),

        M3IconKind.Folder => filled
            ? ("M4 6C4 4.9 4.9 4 6 4H9.6C10.2 4 10.77 4.27 11.15 4.74L12.1 5.9C12.29 6.13 12.57 6.25 12.87 6.25H18C19.1 6.25 20 7.15 20 8.25V17.75C20 18.85 19.1 19.75 18 19.75H6C4.9 19.75 4 18.85 4 17.75V6Z", DrawMode.Fill)
            : ("M4 6.5C4 5.4 4.9 4.5 6 4.5H9.5L11.5 7H18C19.1 7 20 7.9 20 9V17.5C20 18.6 19.1 19.5 18 19.5H6C4.9 19.5 4 18.6 4 17.5V6.5Z", DrawMode.Stroke),

        M3IconKind.Delete => ("M5 7H19M9.5 4.5H14.5M7.5 7V18.5C7.5 19.3 8.2 20 9 20H15C15.8 20 16.5 19.3 16.5 18.5V7M10.5 10.5V16.5M13.5 10.5V16.5", DrawMode.Stroke),
        M3IconKind.Edit => ("M4 20H8L18.5 9.5C19.3 8.7 19.3 7.3 18.5 6.5L17.5 5.5C16.7 4.7 15.3 4.7 14.5 5.5L4 16V20ZM13.5 6.5L17.5 10.5", DrawMode.Stroke),

        M3IconKind.Palette => ("M12 3.5C7.3 3.5 3.5 7.3 3.5 12C3.5 16.7 7.3 20.5 12 20.5C13.1 20.5 13.8 19.7 13.8 18.7C13.8 18.2 13.6 17.8 13.3 17.4C13 17 12.9 16.5 13.1 16C13.3 15.5 13.8 15.2 14.4 15.2H16.5C18.9 15.2 20.5 13.5 20.5 11.2C20.5 6.9 16.7 3.5 12 3.5ZM7.8 11.5A0.8 0.8 0 1 0 7.8 9.9A0.8 0.8 0 1 0 7.8 11.5ZM10.4 8.2A0.8 0.8 0 1 0 10.4 6.6A0.8 0.8 0 1 0 10.4 8.2ZM14.6 8.2A0.8 0.8 0 1 0 14.6 6.6A0.8 0.8 0 1 0 14.6 8.2ZM16.8 11.5A0.8 0.8 0 1 0 16.8 9.9A0.8 0.8 0 1 0 16.8 11.5Z", DrawMode.Stroke),

        M3IconKind.Person => filled
            ? ("M12 12C14.21 12 16 10.21 16 8C16 5.79 14.21 4 12 4C9.79 4 8 5.79 8 8C8 10.21 9.79 12 12 12ZM12 14C9.33 14 4 15.34 4 18V19C4 19.55 4.45 20 5 20H19C19.55 20 20 19.55 20 19V18C20 15.34 14.67 14 12 14Z", DrawMode.Fill)
            : ("M12 11A3.5 3.5 0 1 0 12 4A3.5 3.5 0 1 0 12 11ZM5.5 19.5C5.5 16.2 8.4 14.5 12 14.5C15.6 14.5 18.5 16.2 18.5 19.5", DrawMode.Stroke),

        M3IconKind.Logout => ("M10 19.5H6C4.9 19.5 4 18.6 4 17.5V6.5C4 5.4 4.9 4.5 6 4.5H10M15.5 8L19.5 12L15.5 16M9.5 12H19.5", DrawMode.Stroke),
        M3IconKind.Visibility => ("M2.8 12C4.6 8.2 8 6 12 6C16 6 19.4 8.2 21.2 12C19.4 15.8 16 18 12 18C8 18 4.6 15.8 2.8 12ZM12 14.8A2.8 2.8 0 1 0 12 9.2A2.8 2.8 0 1 0 12 14.8Z", DrawMode.Stroke),
        M3IconKind.VisibilityOff => ("M4 4L20 20M10.2 6.3C10.8 6.1 11.4 6 12 6C16 6 19.4 8.2 21.2 12C20.4 13.7 19.3 15.1 17.9 16.1M6.3 7.9C4.8 9 3.6 10.4 2.8 12C4.6 15.8 8 18 12 18C13.3 18 14.5 17.8 15.6 17.3", DrawMode.Stroke),

        M3IconKind.Bolt => filled
            ? ("M13.2 2.8L5.2 12.6C4.7 13.2 5.1 14 5.9 14H11.2L10 21.2L18.8 11.4C19.3 10.8 18.9 10 18.1 10H12.8L13.2 2.8Z", DrawMode.Fill)
            : ("M13 3L5.5 13H11.5L10.5 21L18.5 11H12.5L13 3Z", DrawMode.Stroke),

        M3IconKind.Drag => ("M9 6.5A1 1 0 1 0 9 5.5A1 1 0 1 0 9 6.5ZM9 12.5A1 1 0 1 0 9 11.5A1 1 0 1 0 9 12.5ZM9 18.5A1 1 0 1 0 9 17.5A1 1 0 1 0 9 18.5ZM15 6.5A1 1 0 1 0 15 5.5A1 1 0 1 0 15 6.5ZM15 12.5A1 1 0 1 0 15 11.5A1 1 0 1 0 15 12.5ZM15 18.5A1 1 0 1 0 15 17.5A1 1 0 1 0 15 18.5Z", DrawMode.Fill),

        M3IconKind.Sparkle => filled
            ? ("M12 2.5L14.3 9.7L21.5 12L14.3 14.3L12 21.5L9.7 14.3L2.5 12L9.7 9.7L12 2.5Z", DrawMode.Fill)
            : ("M12 3.2L14.1 9.9L20.8 12L14.1 14.1L12 20.8L9.9 14.1L3.2 12L9.9 9.9L12 3.2Z", DrawMode.Stroke),

        M3IconKind.Clock => ("M12 20.5A8.5 8.5 0 1 0 12 3.5A8.5 8.5 0 1 0 12 20.5ZM12 7.5V12.2L15.2 14.2", DrawMode.Stroke),
        M3IconKind.Info => ("M12 20.5A8.5 8.5 0 1 0 12 3.5A8.5 8.5 0 1 0 12 20.5ZM12 11V16M12 8V8.2", DrawMode.Stroke),
        M3IconKind.QrCode => ("M3 11H11V3H3V11ZM5 5H9V9H5V5ZM13 3V11H21V3H13ZM19 9H15V5H19V9ZM3 21H11V13H3V21ZM5 15H9V19H5V15ZM18 13H16V16H13V18H18V13ZM13 20H15V21H13V20ZM16 20H18V21H16V20ZM19 17H21V21H19V17ZM19 13H21V15H19V13Z", DrawMode.Fill),
        M3IconKind.Skin => ("M12 8A3 3 0 1 0 12 2A3 3 0 1 0 12 8ZM6 10.5H18V16H15.5V21H8.5V16H6V10.5Z", DrawMode.Stroke),
        M3IconKind.Tune => ("M4 7H14M18 7H20M14 5V9M4 12H8M12 12H20M8 10V14M4 17H15M19 17H20M15 15V19", DrawMode.Stroke),
        M3IconKind.Layers => ("M12 3.5L3.5 8L12 12.5L20.5 8L12 3.5ZM3.5 12L12 16.5L20.5 12M3.5 16L12 20.5L20.5 16", DrawMode.Stroke),
        M3IconKind.Terrain => ("M3 18.5L9.2 9.5L13.6 15.6L16.3 11.8L21 18.5H3Z", DrawMode.Stroke),
        M3IconKind.Cube => ("M12 3L20 7.5V16.5L12 21L4 16.5V7.5L12 3ZM4.3 7.7L12 12L19.7 7.7M12 12V20.8", DrawMode.Stroke),
        M3IconKind.Explore => ("M12 21A9 9 0 1 0 12 3A9 9 0 1 0 12 21ZM15.5 8.5L13.5 13.5L8.5 15.5L10.5 10.5L15.5 8.5Z", DrawMode.Stroke),

        M3IconKind.Star => filled
            ? ("M12 3L14.8 8.7L21 9.6L16.5 14L17.6 20.2L12 17.2L6.4 20.2L7.5 14L3 9.6L9.2 8.7Z", DrawMode.Fill)
            : ("M12 3.4L14.7 8.8L20.6 9.7L16.3 13.9L17.3 19.8L12 17L6.7 19.8L7.7 13.9L3.4 9.7L9.3 8.8Z", DrawMode.Stroke),

        M3IconKind.Favorite => filled
            ? ("M12 20.5C12 20.5 4 15.3 4 9.4C4 6.7 6.1 4.5 8.8 4.5C10.3 4.5 11.4 5.2 12 6.2C12.6 5.2 13.7 4.5 15.2 4.5C17.9 4.5 20 6.7 20 9.4C20 15.3 12 20.5 12 20.5Z", DrawMode.Fill)
            : ("M12 20C12 20 4.2 15 4.2 9.4C4.2 6.8 6.2 4.8 8.7 4.8C10.2 4.8 11.4 5.6 12 6.6C12.6 5.6 13.8 4.8 15.3 4.8C17.8 4.8 19.8 6.8 19.8 9.4C19.8 15 12 20 12 20Z", DrawMode.Stroke),

        M3IconKind.Share => ("M18 8A2.5 2.5 0 1 0 18 3A2.5 2.5 0 1 0 18 8ZM6 14.5A2.5 2.5 0 1 0 6 9.5A2.5 2.5 0 1 0 6 14.5ZM18 21A2.5 2.5 0 1 0 18 16A2.5 2.5 0 1 0 18 21ZM8.3 10.8L15.7 6.7M8.3 13.2L15.7 17.3", DrawMode.Stroke),

        M3IconKind.Bookmark => filled
            ? ("M6.5 4H17.5C18.3 4 19 4.7 19 5.5V20.5L12 16.5L5 20.5V5.5C5 4.7 5.7 4 6.5 4Z", DrawMode.Fill)
            : ("M6.5 4.5H17.5C18.1 4.5 18.5 4.9 18.5 5.5V19.5L12 16L5.5 19.5V5.5C5.5 4.9 5.9 4.5 6.5 4.5Z", DrawMode.Stroke),

        M3IconKind.Calendar => ("M4.5 6.5H19.5V19.5H4.5ZM4.5 10.5H19.5M8.5 4V7.5M15.5 4V7.5", DrawMode.Stroke),
        M3IconKind.Mail => ("M4 6.5H20V17.5H4ZM4.5 7L12 13L19.5 7", DrawMode.Stroke),
        M3IconKind.Notifications => filled
            ? ("M12 3C8.9 3 6.5 5.4 6.5 8.5V13.5L4.5 16.5H19.5L17.5 13.5V8.5C17.5 5.4 15.1 3 12 3ZM10 18C10 19.1 10.9 20 12 20C13.1 20 14 19.1 14 18Z", DrawMode.Fill)
            : ("M7 10A5 5 0 0 1 17 10V14.5L19 17H5L7 14.5ZM10.2 19A1.8 1.8 0 0 0 13.8 19", DrawMode.Stroke),

        M3IconKind.Warning => ("M12 4L21 19.5H3ZM12 10V14M12 16.5V16.7", DrawMode.Stroke),
        M3IconKind.Error => ("M12 20.5A8.5 8.5 0 1 0 12 3.5A8.5 8.5 0 1 0 12 20.5ZM12 8.5V13M12 15.8V16", DrawMode.Stroke),
        M3IconKind.Help => ("M12 20.5A8.5 8.5 0 1 0 12 3.5A8.5 8.5 0 1 0 12 20.5ZM9.6 9.5C9.9 8.3 10.9 7.6 12.1 7.6C13.4 7.6 14.4 8.4 14.4 9.5C14.4 10.6 13.5 11.1 12.6 11.6C12.1 11.9 12 12.4 12 13M12 16V16.2", DrawMode.Stroke),

        M3IconKind.MoreVert => ("M12 6.2A1.2 1.2 0 1 0 12 3.8A1.2 1.2 0 1 0 12 6.2ZM12 13.2A1.2 1.2 0 1 0 12 10.8A1.2 1.2 0 1 0 12 13.2ZM12 20.2A1.2 1.2 0 1 0 12 17.8A1.2 1.2 0 1 0 12 20.2Z", DrawMode.Fill),
        M3IconKind.MoreHoriz => ("M5 13.2A1.2 1.2 0 1 0 5 10.8A1.2 1.2 0 1 0 5 13.2ZM12 13.2A1.2 1.2 0 1 0 12 10.8A1.2 1.2 0 1 0 12 13.2ZM19 13.2A1.2 1.2 0 1 0 19 10.8A1.2 1.2 0 1 0 19 13.2Z", DrawMode.Fill),

        M3IconKind.Filter => ("M4 6H20M7 12H17M10 18H14", DrawMode.Stroke),
        M3IconKind.Sort => ("M4 7H20M4 12H14M4 17H9", DrawMode.Stroke),
        M3IconKind.Copy => ("M8.5 8.5H19V19H8.5ZM5.5 15V5.5H15", DrawMode.Stroke),
        M3IconKind.Undo => ("M9 14L4 9L9 4M4 9H14.5C17.5 9 20 11.5 20 14.5C20 17.5 17.5 20 14.5 20H11", DrawMode.Stroke),
        M3IconKind.Redo => ("M15 14L20 9L15 4M20 9H9.5C6.5 9 4 11.5 4 14.5C4 17.5 6.5 20 9.5 20H13", DrawMode.Stroke),
        M3IconKind.FormatBold => ("M7 5H13.5A3.5 3.5 0 0 1 13.5 12H7ZM7 12H14.5A3.5 3.5 0 0 1 14.5 19H7Z", DrawMode.Stroke),
        M3IconKind.FormatItalic => ("M10 5H17M7 19H14M13.5 5L10.5 19", DrawMode.Stroke),
        M3IconKind.FormatUnderlined => ("M7 5V11A5 5 0 0 0 17 11V5M5.5 19.5H18.5", DrawMode.Stroke),
        M3IconKind.AttachFile => ("M15.5 7V15.5A3.5 3.5 0 0 1 8.5 15.5V6.5A2.2 2.2 0 0 1 12.9 6.5V15A0.9 0.9 0 0 1 11.1 15V7.5", DrawMode.Stroke),
        M3IconKind.Image => ("M4.5 5.5H19.5V18.5H4.5ZM5 16L9.5 11.5L13.5 15.5L16.2 12.8L19.5 16M9 9.2A1 1 0 1 0 9 7.2A1 1 0 1 0 9 9.2Z", DrawMode.Stroke),
        M3IconKind.Camera => ("M4.5 7.5H8L9.5 5H14.5L16 7.5H19.5V18.5H4.5ZM12 16A3.2 3.2 0 1 0 12 9.6A3.2 3.2 0 1 0 12 16Z", DrawMode.Stroke),
        M3IconKind.Mic => ("M12 14A3 3 0 0 0 15 11V6A3 3 0 0 0 9 6V11A3 3 0 0 0 12 14ZM6 11A6 6 0 0 0 18 11M12 17V20.5M9 20.5H15", DrawMode.Stroke),
        M3IconKind.VolumeUp => ("M4.5 9.5H8.5L13.5 5.5V18.5L8.5 14.5H4.5ZM16.5 9A4.5 4.5 0 0 1 16.5 15M18.8 6.8A7.5 7.5 0 0 1 18.8 17.2", DrawMode.Stroke),
        M3IconKind.SkipNext => ("M6 6L14.5 12L6 18ZM17.5 6V18", DrawMode.Stroke),
        M3IconKind.SkipPrevious => ("M18 6L9.5 12L18 18ZM6.5 6V18", DrawMode.Stroke),
        M3IconKind.Send => ("M3.5 19.5L20.5 12L3.5 4.5L3.5 10.5L14 12L3.5 13.5Z", DrawMode.Stroke),
        M3IconKind.Lock => ("M6 10.5H18V19.5H6ZM8.5 10.5V7.5A3.5 3.5 0 0 1 15.5 7.5V10.5", DrawMode.Stroke),
        M3IconKind.Unlock => ("M6 10.5H18V19.5H6ZM8.5 10.5V7.5A3.5 3.5 0 0 1 15 6", DrawMode.Stroke),
        M3IconKind.Key => ("M8.5 15A4 4 0 1 0 8.5 7A4 4 0 1 0 8.5 15ZM12.5 11H20.5M17.5 11V14.5", DrawMode.Stroke),
        M3IconKind.Inbox => ("M4.5 5.5H19.5V18.5H4.5ZM4.5 13.5H8.5L10 15.5H14L15.5 13.5H19.5", DrawMode.Stroke),
        M3IconKind.Archive => ("M4 6H20V9H4ZM5.5 9V18.5H18.5V9M10 12.5H14", DrawMode.Stroke),
        M3IconKind.Label => ("M4 6.5H14.5L19.5 12L14.5 17.5H4Z", DrawMode.Stroke),
        M3IconKind.Location => ("M12 20.5C12 20.5 18 14.8 18 10A6 6 0 1 0 6 10C6 14.8 12 20.5 12 20.5ZM12 12A2 2 0 1 0 12 8A2 2 0 1 0 12 12Z", DrawMode.Stroke),
        M3IconKind.Phone => ("M6.5 4.5H9.5L11 8.5L9 10A11 11 0 0 0 14 15L15.5 13L19.5 14.5V17.5C19.5 18.6 18.6 19.5 17.5 19.5C10.3 19.5 4.5 13.7 4.5 6.5C4.5 5.4 5.4 4.5 6.5 4.5Z", DrawMode.Stroke),
        M3IconKind.Wifi => ("M3.5 9.5A12 12 0 0 1 20.5 9.5M6.5 12.8A8 8 0 0 1 17.5 12.8M9.5 16A4 4 0 0 1 14.5 16M12 19.2V19.4", DrawMode.Stroke),
        M3IconKind.Bluetooth => ("M12 3.5V20.5L17 16L7 8M7 16L17 8L12 3.5", DrawMode.Stroke),
        M3IconKind.InboxCheck => ("M4.5 5.5H19.5V18.5H4.5ZM8.5 12L11 14.5L15.8 9.5", DrawMode.Stroke),
        M3IconKind.Sliders => ("M4 7H14M18 7H20M14 5V9M4 12H8M12 12H20M8 10V14M4 17H15M19 17H20M15 15V19", DrawMode.Stroke),
        M3IconKind.Widgets => ("M4.5 4.5H10.5V10.5H4.5ZM13.5 4.5H19.5V10.5H13.5ZM4.5 13.5H10.5V19.5H4.5ZM16.5 13L20 16.5L16.5 20L13 16.5Z", DrawMode.Stroke),
        M3IconKind.Animation => ("M15 14A5 5 0 1 0 15 4A5 5 0 1 0 15 14ZM7.5 19.5A3.5 3.5 0 1 0 7.5 12.5A3.5 3.5 0 1 0 7.5 19.5ZM11.5 17A3 3 0 1 0 11.5 11", DrawMode.Stroke),
        M3IconKind.Navigation => ("M12 3.5L19 19.5L12 16.5L5 19.5Z", DrawMode.Stroke),
        M3IconKind.TextFields => ("M4 6H16M10 6V18M14 11H21M17.5 11V18", DrawMode.Stroke),

        _ => ("M12 20.5A8.5 8.5 0 1 0 12 3.5A8.5 8.5 0 1 0 12 20.5Z", DrawMode.Stroke)
    };
}
