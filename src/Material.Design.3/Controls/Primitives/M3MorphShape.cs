using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Shapes;

namespace MaterialDesign3.Controls;

/// <summary>
/// Expressive Material 3 shape container &amp; decorator that smoothly spring-morphs
/// between any two <see cref="M3ShapeKind"/> polygons (e.g. Circle ↔ Cookie8 / Clover4 / SoftBurst).
/// </summary>
public sealed class M3MorphShape : Decorator
{
    public static readonly StyledProperty<M3ShapeKind> ShapeProperty =
        AvaloniaProperty.Register<M3MorphShape, M3ShapeKind>(nameof(Shape), M3ShapeKind.Circle);

    public static readonly StyledProperty<M3ShapeKind> ActiveShapeProperty =
        AvaloniaProperty.Register<M3MorphShape, M3ShapeKind>(nameof(ActiveShape), M3ShapeKind.Cookie8);

    public static readonly StyledProperty<bool> IsMorphedProperty =
        AvaloniaProperty.Register<M3MorphShape, bool>(nameof(IsMorphed), false);

    public static readonly StyledProperty<bool> MorphOnPointerOverProperty =
        AvaloniaProperty.Register<M3MorphShape, bool>(nameof(MorphOnPointerOver), false);

    public static readonly StyledProperty<bool> ClipChildProperty =
        AvaloniaProperty.Register<M3MorphShape, bool>(nameof(ClipChild), true);

    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<M3MorphShape, IBrush?>(nameof(Fill));

    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<M3MorphShape, IBrush?>(nameof(Stroke));

    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<M3MorphShape, double>(nameof(StrokeThickness), 0.0);

    public static readonly StyledProperty<double> MorphRotationDegreesProperty =
        AvaloniaProperty.Register<M3MorphShape, double>(nameof(MorphRotationDegrees), 0.0);

    public static readonly StyledProperty<double> AmbientRotateDegreesPerSecondProperty =
        AvaloniaProperty.Register<M3MorphShape, double>(nameof(AmbientRotateDegreesPerSecond), 0.0);

    public static readonly StyledProperty<double> AmbientBreatheAmplitudeProperty =
        AvaloniaProperty.Register<M3MorphShape, double>(nameof(AmbientBreatheAmplitude), 0.0);

    public static readonly StyledProperty<double> AmbientMorphPeriodSecondsProperty =
        AvaloniaProperty.Register<M3MorphShape, double>(nameof(AmbientMorphPeriodSeconds), 0.0);

    public M3ShapeKind Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    public M3ShapeKind ActiveShape
    {
        get => GetValue(ActiveShapeProperty);
        set => SetValue(ActiveShapeProperty, value);
    }

    public bool IsMorphed
    {
        get => GetValue(IsMorphedProperty);
        set => SetValue(IsMorphedProperty, value);
    }

    public bool MorphOnPointerOver
    {
        get => GetValue(MorphOnPointerOverProperty);
        set => SetValue(MorphOnPointerOverProperty, value);
    }

    public bool ClipChild
    {
        get => GetValue(ClipChildProperty);
        set => SetValue(ClipChildProperty, value);
    }

    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public double StrokeThickness
    {
        get => GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    public double MorphRotationDegrees
    {
        get => GetValue(MorphRotationDegreesProperty);
        set => SetValue(MorphRotationDegreesProperty, value);
    }

    public double AmbientRotateDegreesPerSecond
    {
        get => GetValue(AmbientRotateDegreesPerSecondProperty);
        set => SetValue(AmbientRotateDegreesPerSecondProperty, value);
    }

    public double AmbientBreatheAmplitude
    {
        get => GetValue(AmbientBreatheAmplitudeProperty);
        set => SetValue(AmbientBreatheAmplitudeProperty, value);
    }

    public double AmbientMorphPeriodSeconds
    {
        get => GetValue(AmbientMorphPeriodSecondsProperty);
        set => SetValue(AmbientMorphPeriodSecondsProperty, value);
    }

    private readonly M3SpringSolver _morphSolver = new(0.0, 0.62, 460);
    private readonly M3VsyncLoop _loop;
    private double _ambientElapsed;
    private bool _hasInitialized;
    private bool _isPointerOverLocal;
    private StreamGeometry? _cachedGeometry;

    static M3MorphShape()
    {
        AffectsRender<M3MorphShape>(
            ShapeProperty,
            ActiveShapeProperty,
            IsMorphedProperty,
            ClipChildProperty,
            FillProperty,
            StrokeProperty,
            StrokeThicknessProperty,
            MorphRotationDegreesProperty);
    }

    public M3MorphShape()
    {
        _loop = new M3VsyncLoop(this, OnFrame);
        EffectiveViewportChanged += (_, _) => SyncLoop();
        LayoutUpdated += (_, _) =>
        {
            if (NeedsAnimation() && IsEffectivelyVisible && !_loop.IsRunning)
                _loop.Start();
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (!_hasInitialized)
        {
            _morphSolver.Snap(EffectiveTarget());
            _hasInitialized = true;
        }
        UpdateGeometry();
        SyncLoop();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (MorphOnPointerOver)
        {
            _isPointerOverLocal = true;
            RetargetMorph();
        }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (MorphOnPointerOver)
        {
            _isPointerOverLocal = false;
            RetargetMorph();
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsMorphedProperty || change.Property == MorphOnPointerOverProperty)
        {
            RetargetMorph();
        }
        else if (change.Property == ShapeProperty
                 || change.Property == ActiveShapeProperty
                 || change.Property == BoundsProperty
                 || change.Property == ClipChildProperty
                 || change.Property == StrokeThicknessProperty
                 || change.Property == MorphRotationDegreesProperty)
        {
            UpdateGeometry();
            InvalidateVisual();
        }
        else if (change.Property == AmbientRotateDegreesPerSecondProperty
                 || change.Property == AmbientBreatheAmplitudeProperty
                 || change.Property == AmbientMorphPeriodSecondsProperty
                 || change.Property == IsVisibleProperty)
        {
            SyncLoop();
        }
    }

    private double EffectiveTarget() => (IsMorphed || (MorphOnPointerOver && _isPointerOverLocal)) ? 1.0 : 0.0;

    private bool HasAmbientMotion =>
        Math.Abs(AmbientRotateDegreesPerSecond) > 1e-3
        || Math.Abs(AmbientBreatheAmplitude) > 1e-4
        || AmbientMorphPeriodSeconds > 0.1;

    private bool NeedsAnimation() => !_morphSolver.IsSettled || HasAmbientMotion;

    private void RetargetMorph()
    {
        double target = EffectiveTarget();
        if (!_hasInitialized || TopLevel.GetTopLevel(this) is null || !IsEffectivelyVisible)
        {
            _morphSolver.Snap(target);
            UpdateGeometry();
            InvalidateVisual();
            return;
        }

        _morphSolver.ConfigureForCurrentScheme(0.60, 440, 0.90, 860);
        _morphSolver.SetTarget(target);
        _loop.Start();
    }

    private void SyncLoop()
    {
        if (!IsEffectivelyVisible || TopLevel.GetTopLevel(this) is null)
        {
            _loop.Stop();
            return;
        }

        if (NeedsAnimation())
            _loop.Start();
        else
            _loop.Stop();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        if (!IsEffectivelyVisible)
            return false;

        bool moving = _morphSolver.Step(dt);
        bool ambient = HasAmbientMotion;
        if (ambient)
            _ambientElapsed += dt;

        UpdateGeometry();
        InvalidateVisual();
        return moving || ambient;
    }

    private void UpdateGeometry()
    {
        double w = Bounds.Width;
        double h = Bounds.Height;
        if (w <= 2 || h <= 2)
        {
            _cachedGeometry = null;
            Clip = null;
            return;
        }

        double interactiveT = _morphSolver.Value;
        double t = interactiveT;
        if (AmbientMorphPeriodSeconds > 0.1)
        {
            double ambientT = 0.5 - 0.5 * Math.Cos(_ambientElapsed * (2.0 * Math.PI / AmbientMorphPeriodSeconds));
            t = interactiveT + (1.0 - interactiveT) * ambientT;
        }

        double rot = MorphRotationDegrees * interactiveT + AmbientRotateDegreesPerSecond * _ambientElapsed;
        double breathe = AmbientBreatheAmplitude > 0
            ? 1.0 + Math.Sin(_ambientElapsed * 1.15) * AmbientBreatheAmplitude
            : 1.0;
        double inset = Stroke is not null && StrokeThickness > 0 ? StrokeThickness * 0.5 : 0.0;

        _cachedGeometry = M3ExpressiveShapes.BuildMorphedGeometry(
            Shape,
            ActiveShape,
            t,
            w,
            h,
            rotationDegrees: rot,
            scale: breathe,
            padding: inset);

        Clip = (ClipChild && Child is not null) ? _cachedGeometry : null;
    }

    public override void Render(DrawingContext context)
    {
        if (NeedsAnimation() && IsEffectivelyVisible && !_loop.IsRunning)
            _loop.Start();

        if (_cachedGeometry is null && Bounds.Width > 2 && Bounds.Height > 2)
            UpdateGeometry();

        if (_cachedGeometry is null)
            return;

        Pen? pen = Stroke is not null && StrokeThickness > 0
            ? new Pen(Stroke, StrokeThickness, lineJoin: PenLineJoin.Round)
            : null;

        if (Fill is not null || pen is not null)
            context.DrawGeometry(Fill, pen, _cachedGeometry);
    }
}
