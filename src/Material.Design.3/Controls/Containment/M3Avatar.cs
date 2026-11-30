using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using MaterialDesign3.Motion;
using MaterialDesign3.Shapes;

namespace MaterialDesign3.Controls;

/// <summary>
/// Material Design 3 Shape-Clipped Avatar supporting photo images, automatic display-name initials,
/// fallback icon, expressive hover shape morphing, optional outer cutout ring, and live status badge.
/// </summary>
public sealed class M3Avatar : Control
{
    public static readonly StyledProperty<string?> DisplayNameProperty =
        AvaloniaProperty.Register<M3Avatar, string?>(nameof(DisplayName));

    public static readonly StyledProperty<string?> InitialsProperty =
        AvaloniaProperty.Register<M3Avatar, string?>(nameof(Initials));

    public static readonly StyledProperty<Bitmap?> ImageProperty =
        AvaloniaProperty.Register<M3Avatar, Bitmap?>(nameof(Image));

    public static readonly StyledProperty<M3IconKind?> IconKindProperty =
        AvaloniaProperty.Register<M3Avatar, M3IconKind?>(nameof(IconKind));

    public static readonly StyledProperty<double> AvatarSizeProperty =
        AvaloniaProperty.Register<M3Avatar, double>(nameof(AvatarSize), 44.0);

    public static readonly StyledProperty<M3ShapeKind> ShapeProperty =
        AvaloniaProperty.Register<M3Avatar, M3ShapeKind>(nameof(Shape), M3ShapeKind.Circle);

    public static readonly StyledProperty<M3ShapeKind?> ActiveShapeProperty =
        AvaloniaProperty.Register<M3Avatar, M3ShapeKind?>(nameof(ActiveShape));

    public static readonly StyledProperty<IBrush?> RingBrushProperty =
        AvaloniaProperty.Register<M3Avatar, IBrush?>(nameof(RingBrush));

    public static readonly StyledProperty<double> RingThicknessProperty =
        AvaloniaProperty.Register<M3Avatar, double>(nameof(RingThickness), 0.0);

    public static readonly StyledProperty<bool> ShowStatusDotProperty =
        AvaloniaProperty.Register<M3Avatar, bool>(nameof(ShowStatusDot), false);

    public static readonly StyledProperty<Color> StatusColorProperty =
        AvaloniaProperty.Register<M3Avatar, Color>(nameof(StatusColor), Color.FromRgb(46, 125, 50));

    public static readonly StyledProperty<IBrush?> ContainerBrushProperty =
        AvaloniaProperty.Register<M3Avatar, IBrush?>(nameof(ContainerBrush));

    public static readonly StyledProperty<IBrush?> ForegroundBrushProperty =
        AvaloniaProperty.Register<M3Avatar, IBrush?>(nameof(ForegroundBrush));

    public string? DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    public string? Initials
    {
        get => GetValue(InitialsProperty);
        set => SetValue(InitialsProperty, value);
    }

    public Bitmap? Image
    {
        get => GetValue(ImageProperty);
        set => SetValue(ImageProperty, value);
    }

    public M3IconKind? IconKind
    {
        get => GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public double AvatarSize
    {
        get => GetValue(AvatarSizeProperty);
        set => SetValue(AvatarSizeProperty, value);
    }

    public M3ShapeKind Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    public M3ShapeKind? ActiveShape
    {
        get => GetValue(ActiveShapeProperty);
        set => SetValue(ActiveShapeProperty, value);
    }

    public IBrush? RingBrush
    {
        get => GetValue(RingBrushProperty);
        set => SetValue(RingBrushProperty, value);
    }

    public double RingThickness
    {
        get => GetValue(RingThicknessProperty);
        set => SetValue(RingThicknessProperty, value);
    }

    public bool ShowStatusDot
    {
        get => GetValue(ShowStatusDotProperty);
        set => SetValue(ShowStatusDotProperty, value);
    }

    public Color StatusColor
    {
        get => GetValue(StatusColorProperty);
        set => SetValue(StatusColorProperty, value);
    }

    public IBrush? ContainerBrush
    {
        get => GetValue(ContainerBrushProperty);
        set => SetValue(ContainerBrushProperty, value);
    }

    public IBrush? ForegroundBrush
    {
        get => GetValue(ForegroundBrushProperty);
        set => SetValue(ForegroundBrushProperty, value);
    }

    private readonly M3SpringSolver _morphSolver = new(0.0, 0.70, 560);
    private readonly M3VsyncLoop _loop;

    static M3Avatar()
    {
        AffectsRender<M3Avatar>(
            DisplayNameProperty,
            InitialsProperty,
            ImageProperty,
            IconKindProperty,
            AvatarSizeProperty,
            ShapeProperty,
            ActiveShapeProperty,
            RingBrushProperty,
            RingThicknessProperty,
            ShowStatusDotProperty,
            StatusColorProperty,
            ContainerBrushProperty,
            ForegroundBrushProperty);
        AffectsMeasure<M3Avatar>(AvatarSizeProperty);
    }

    public M3Avatar()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        _loop = new M3VsyncLoop(this, OnFrame);
    }

    public static string ExtractInitials(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        string[] parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
        {
            char first = char.ToUpperInvariant(parts[0][0]);
            char last = char.ToUpperInvariant(parts[^1][0]);
            return string.Concat(first, last);
        }

        string single = parts[0];
        return single.Length >= 2
            ? single[..2].ToUpperInvariant()
            : single.ToUpperInvariant();
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        double s = Math.Max(16.0, AvatarSize);
        return new Size(s, s);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (ActiveShape.HasValue && ActiveShape.Value != Shape)
        {
            _morphSolver.ConfigureForCurrentScheme(0.62, 620, 0.90, 960);
            _morphSolver.SetTarget(1.0);
            _loop.Start();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (ActiveShape.HasValue)
        {
            _morphSolver.ConfigureForCurrentScheme(0.68, 560, 0.90, 920);
            _morphSolver.SetTarget(0.0);
            _loop.Start();
        }
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool moving = _morphSolver.Step(dt);
        InvalidateVisual();
        return moving;
    }

    public override void Render(DrawingContext context)
    {
        double w = Bounds.Width > 1 ? Bounds.Width : AvatarSize;
        double h = Bounds.Height > 1 ? Bounds.Height : AvatarSize;
        double s = Math.Min(w, h);
        if (s <= 4)
            return;

        double ring = Math.Max(0.0, RingThickness);
        double morphT = ActiveShape.HasValue ? Math.Clamp(_morphSolver.Value, 0.0, 1.0) : 0.0;
        M3ShapeKind toShape = ActiveShape ?? Shape;

        IBrush bg = ContainerBrush ?? this.FindResource("M3PrimaryContainer") as IBrush ?? Brushes.CornflowerBlue;
        IBrush fg = ForegroundBrush ?? this.FindResource("M3OnPrimaryContainer") as IBrush ?? Brushes.White;
        IBrush surface = this.FindResource("M3Surface") as IBrush ?? Brushes.White;
        IBrush ringBrush = RingBrush ?? surface;

        if (ring > 0.1)
        {
            var outerGeom = M3ExpressiveShapes.BuildMorphedGeometry(Shape, toShape, morphT, w, h, 0, 1.0, 0);
            context.DrawGeometry(ringBrush, null, outerGeom);
        }

        double inset = ring > 0.1 ? ring : 0.0;
        var clipGeom = M3ExpressiveShapes.BuildMorphedGeometry(Shape, toShape, morphT, w, h, 0, 1.0, inset);

        using (context.PushGeometryClip(clipGeom))
        {
            context.FillRectangle(bg, new Rect(0, 0, w, h));

            if (Image is { } bmp && bmp.Size.Width > 0 && bmp.Size.Height > 0)
            {
                double innerW = Math.Max(1.0, w - inset * 2.0);
                double innerH = Math.Max(1.0, h - inset * 2.0);
                double scale = Math.Max(innerW / bmp.Size.Width, innerH / bmp.Size.Height);
                double dw = bmp.Size.Width * scale;
                double dh = bmp.Size.Height * scale;
                var dest = new Rect((w - dw) * 0.5, (h - dh) * 0.5, dw, dh);
                context.DrawImage(bmp, dest);
            }
            else
            {
                string label = !string.IsNullOrWhiteSpace(Initials)
                    ? Initials!.Trim()
                    : ExtractInitials(DisplayName);

                if (!string.IsNullOrEmpty(label))
                {
                    double fontSize = Math.Clamp((s - inset * 2.0) * 0.36, 10.0, 26.0);
                    var ft = new FormattedText(
                        label,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold),
                        fontSize,
                        fg);
                    context.DrawText(ft, new Point((w - ft.Width) * 0.5, (h - ft.Height) * 0.5));
                }
                else
                {
                    M3IconKind iconKind = IconKind ?? M3IconKind.Person;
                    var geom = M3Icon.GetCachedGeometry(iconKind, filled: true);
                    double iconSize = Math.Clamp((s - inset * 2.0) * 0.52, 12.0, 40.0);
                    double scale = iconSize / 24.0;
                    double tx = (w - iconSize) * 0.5;
                    double ty = (h - iconSize) * 0.5;
                    using (context.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(tx, ty)))
                    {
                        context.DrawGeometry(fg, null, geom);
                    }
                }
            }
        }

        if (ShowStatusDot)
        {
            double dotR = Math.Clamp(s * 0.14, 3.5, 8.0);
            var dotCenter = new Point(w - dotR - 1.5, h - dotR - 1.5);
            context.DrawEllipse(surface, null, dotCenter, dotR + 1.8, dotR + 1.8);
            context.DrawEllipse(new SolidColorBrush(StatusColor), null, dotCenter, dotR, dotR);
        }
    }
}

/// <summary>
/// Material Design 3 Stacked Avatar Group displaying up to <see cref="MaxVisible"/> overlapping
/// shape-clipped avatars with automatic surface cutout rings and a +N overflow pill avatar.
/// </summary>
public sealed class M3AvatarGroup : Control
{
    public static readonly StyledProperty<IList<M3Avatar>?> AvatarsProperty =
        AvaloniaProperty.Register<M3AvatarGroup, IList<M3Avatar>?>(nameof(Avatars));

    public static readonly StyledProperty<int> MaxVisibleProperty =
        AvaloniaProperty.Register<M3AvatarGroup, int>(nameof(MaxVisible), 4);

    public static readonly StyledProperty<double> AvatarSizeProperty =
        AvaloniaProperty.Register<M3AvatarGroup, double>(nameof(AvatarSize), 40.0);

    public static readonly StyledProperty<double> OverlapProperty =
        AvaloniaProperty.Register<M3AvatarGroup, double>(nameof(Overlap), 12.0);

    public IList<M3Avatar>? Avatars
    {
        get => GetValue(AvatarsProperty);
        set => SetValue(AvatarsProperty, value);
    }

    public int MaxVisible
    {
        get => GetValue(MaxVisibleProperty);
        set => SetValue(MaxVisibleProperty, value);
    }

    public double AvatarSize
    {
        get => GetValue(AvatarSizeProperty);
        set => SetValue(AvatarSizeProperty, value);
    }

    public double Overlap
    {
        get => GetValue(OverlapProperty);
        set => SetValue(OverlapProperty, value);
    }

    public int OverflowCount => Math.Max(0, (Avatars?.Count ?? 0) - Math.Max(1, MaxVisible));

    private readonly StackPanel _row;
    private readonly M3CollectionObserver _avatarsObserver;

    public M3AvatarGroup()
    {
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;

        _row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 0,
            VerticalAlignment = VerticalAlignment.Center
        };
        VisualChildren.Add(_row);
        LogicalChildren.Add(_row);
        _avatarsObserver = new M3CollectionObserver(Rebuild);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _avatarsObserver.Reattach();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _avatarsObserver.Detach();
        base.OnDetachedFromVisualTree(e);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _row.Measure(availableSize);
        return _row.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        _row.Arrange(new Rect(finalSize));
        return finalSize;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == AvatarsProperty)
        {
            _avatarsObserver.Attach(Avatars);
            Rebuild();
        }
        else if (change.Property == MaxVisibleProperty ||
                 change.Property == AvatarSizeProperty ||
                 change.Property == OverlapProperty)
        {
            Rebuild();
        }
    }

    private void Rebuild()
    {
        _row.Children.Clear();
        if (Avatars is not { Count: > 0 } items)
            return;

        int maxVis = Math.Max(1, MaxVisible);
        int visible = Math.Min(items.Count, maxVis);
        double size = Math.Max(20.0, AvatarSize);
        double overlap = Math.Max(0.0, Overlap);

        for (int i = 0; i < visible; i++)
        {
            var src = items[i];
            var clone = new M3Avatar
            {
                DisplayName = src.DisplayName,
                Initials = src.Initials,
                Image = src.Image,
                IconKind = src.IconKind,
                Shape = src.Shape,
                ActiveShape = src.ActiveShape,
                ContainerBrush = src.ContainerBrush,
                ForegroundBrush = src.ForegroundBrush,
                ShowStatusDot = src.ShowStatusDot,
                StatusColor = src.StatusColor,
                AvatarSize = size,
                RingThickness = 2.5,
                Margin = i == 0 ? new Thickness(0) : new Thickness(-overlap, 0, 0, 0)
            };

            if (!string.IsNullOrWhiteSpace(src.DisplayName))
                ToolTip.SetTip(clone, src.DisplayName);

            _row.Children.Add(clone);
        }

        int extra = OverflowCount;
        if (extra > 0)
        {
            var overflowAvatar = new M3Avatar
            {
                Initials = $"+{extra}",
                AvatarSize = size,
                Shape = M3ShapeKind.Circle,
                RingThickness = 2.5,
                Margin = new Thickness(-overlap, 0, 0, 0)
            };
            overflowAvatar.Bind(M3Avatar.ContainerBrushProperty, this.GetResourceObservable("M3SecondaryContainer"));
            overflowAvatar.Bind(M3Avatar.ForegroundBrushProperty, this.GetResourceObservable("M3OnSecondaryContainer"));
            ToolTip.SetTip(overflowAvatar, $"+{extra} more");
            _row.Children.Add(overflowAvatar);
        }

        InvalidateMeasure();
    }
}
