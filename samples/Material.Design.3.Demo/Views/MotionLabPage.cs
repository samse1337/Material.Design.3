using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Controls;
using MaterialDesign3.Motion;
using MaterialDesign3.Shapes;

namespace MaterialDesign3.Demo.Views;

public sealed class MotionLabPage : UserControl
{
    private sealed class SpringCurvePlotter : Control
    {
        public static readonly StyledProperty<M3SpringEasing> SelectedSpringProperty =
            AvaloniaProperty.Register<SpringCurvePlotter, M3SpringEasing>(nameof(SelectedSpring), M3SpringEasing.ExpressiveFastSpatial);

        public M3SpringEasing SelectedSpring
        {
            get => GetValue(SelectedSpringProperty);
            set => SetValue(SelectedSpringProperty, value);
        }

        private readonly M3SpringSolver _ballSolver = new(0, 0.60, 800);
        private readonly M3VsyncLoop _loop;
        private double _ballTarget = 1.0;

        static SpringCurvePlotter()
        {
            AffectsRender<SpringCurvePlotter>(SelectedSpringProperty);
        }

        public SpringCurvePlotter()
        {
            Height = 200;
            Cursor = new Cursor(StandardCursorType.Hand);
            _loop = new M3VsyncLoop(this, OnFrame);
        }

        public void TriggerBounce()
        {
            var s = SelectedSpring;
            _ballSolver.DampingRatio = s.Damping;
            _ballSolver.Stiffness = s.Stiffness;
            _ballTarget = _ballTarget > 0.5 ? 0.0 : 1.0;
            _ballSolver.SetTarget(_ballTarget);
            _loop.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            _loop.Stop();
            base.OnDetachedFromVisualTree(e);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            TriggerBounce();
        }

        private bool OnFrame(double dt, TimeSpan _)
        {
            bool moving = _ballSolver.Step(dt);
            InvalidateVisual();
            return moving;
        }

        public override void Render(DrawingContext context)
        {
            double w = Bounds.Width;
            double h = Bounds.Height;
            if (w < 60 || h < 60) return;

            IBrush bg = this.FindResource("M3SurfaceContainerLowest") as IBrush ?? Brushes.Black;
            IBrush outline = this.FindResource("M3OutlineVariant") as IBrush ?? Brushes.Gray;
            IBrush primary = this.FindResource("M3Primary") as IBrush ?? Brushes.CornflowerBlue;
            IBrush tertiary = this.FindResource("M3Tertiary") as IBrush ?? Brushes.LightGreen;

            context.FillRectangle(bg, new Rect(0, 0, w, h), 16);
            context.DrawRectangle(null, new Pen(outline, 1), new Rect(0.5, 0.5, w - 1, h - 1), 16, 16);

            double padL = 24, padR = 76, padT = 30, padB = 26;
            double plotW = Math.Max(40, w - padL - padR);
            double plotH = Math.Max(40, h - padT - padB);
            double baseY = padT + plotH;
            double targetY = padT + plotH * 0.25; // leave headroom above 1.0 for overshoot

            // 0.0 and 1.0 target reference lines
            context.DrawLine(new Pen(outline, 1, new DashStyle([4, 4], 0)), new Point(padL, baseY), new Point(padL + plotW, baseY));
            context.DrawLine(new Pen(outline, 1, new DashStyle([4, 4], 0)), new Point(padL, targetY), new Point(padL + plotW, targetY));

            // Draw reference curve (StandardDefault) in muted tertiary, active spring in primary
            DrawSpringCurve(context, M3SpringEasing.StandardDefaultSpatial, padL, targetY, baseY, plotW, new Pen(tertiary, 1.5), 0.75);
            DrawSpringCurve(context, SelectedSpring, padL, targetY, baseY, plotW, new Pen(primary, 3.0), 0.75);

            // Live physics test ball on right track
            double trackX = w - 38;
            context.DrawLine(new Pen(outline, 3, lineCap: PenLineCap.Round), new Point(trackX, targetY), new Point(trackX, baseY));
            double ballY = baseY - (baseY - targetY) * _ballSolver.Value;
            context.DrawEllipse(primary, null, new Point(trackX, ballY), 11, 11);
        }

        private static void DrawSpringCurve(DrawingContext context, M3SpringEasing spring, double x0, double yTarget, double yBase, double width, Pen pen, double maxSec)
        {
            var geom = new StreamGeometry();
            using var ctx = geom.Open();
            const int steps = 120;
            for (int i = 0; i <= steps; i++)
            {
                double frac = i / (double)steps;
                double val = spring.EvaluateAtTime(frac * maxSec);
                double x = x0 + frac * width;
                double y = yBase - (yBase - yTarget) * val;
                if (i == 0) ctx.BeginFigure(new Point(x, y), isFilled: false);
                else ctx.LineTo(new Point(x, y));
            }
            ctx.EndFigure(isClosed: false);
            context.DrawGeometry(null, pen, geom);
        }
    }

    public MotionLabPage()
    {
        var stack = DemoHelpers.CreatePageStack(
            "Motion Physics, Transitions & 36 Expressive Shapes",
            "Inspect real-time M3 Expressive vs Standard spring physics, legacy easing curves, SharedAxis/FadeThrough/ContainerTransform transitions, all 36 official morphing shapes, rolling odometer numbers, and cursive Hello splashes.");

        // 1. Live Spring Curve Visualizer
        var plotter = new SpringCurvePlotter();
        var springSelector = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("Exp Fast"),
                new M3ButtonGroupItem("Exp Default"),
                new M3ButtonGroupItem("Exp Slow"),
                new M3ButtonGroupItem("Std Fast"),
                new M3ButtonGroupItem("Fast Effects")
            ]
        };
        M3SpringEasing[] springList =
        [
            M3SpringEasing.ExpressiveFastSpatial,
            M3SpringEasing.ExpressiveDefaultSpatial,
            M3SpringEasing.ExpressiveSlowSpatial,
            M3SpringEasing.StandardFastSpatial,
            M3SpringEasing.FastEffects
        ];
        var springStats = DemoHelpers.Caption("Damping: 0.60  |  Stiffness: 800  |  Duration: 350ms (Click plotter or Launch Ball to bounce)");
        springSelector.SelectionChanged += (_, _) =>
        {
            var s = springList[springSelector.SelectedIndex];
            plotter.SelectedSpring = s;
            springStats.Text = $"Damping: {s.Damping:0.00}  |  Stiffness: {s.Stiffness:0}  |  Duration: {s.DurationSeconds * 1000:0}ms";
            plotter.TriggerBounce();
        };
        var bounceBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Bounce Spring Sphere", IconKind = M3IconKind.Play };
        bounceBtn.Click += (_, _) => plotter.TriggerBounce();

        stack.Children.Add(DemoHelpers.SectionCard("Live Spring Physics Curve Plotter", "Thick Primary curve shows selected spring step response (notice Expressive overshoot vs Effects critical damping).",
            new StackPanel { Spacing = 12, Children = { springSelector, plotter, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Children = { bounceBtn, springStats } } } }));

        // 2. M3 TransitionContentControl Playground
        int cardIdx = 0;
        var transitionHost = new M3TransitionContentControl
        {
            TransitionKind = M3TransitionKind.SharedAxisX,
            Height = 110
        };
        Control MakeTransitionCard(int i)
        {
            string[] names = ["Shared Axis / Step 1", "Container Morph / Step 2", "Fade Through / Step 3"];
            M3CardVariant[] vars = [M3CardVariant.Tonal, M3CardVariant.Hero, M3CardVariant.Elevated];
            return new M3Card
            {
                Variant = vars[i % 3],
                Content = new StackPanel
                {
                    Spacing = 4,
                    Children =
                    {
                        new TextBlock { Text = names[i % 3], Classes = { "m3-title-l" } },
                        new TextBlock { Text = $"Active Transition: {transitionHost.TransitionKind} (Direction: {(transitionHost.IsForward ? "Forward" : "Backward")})", Classes = { "m3-body-m" } }
                    }
                }
            };
        }
        transitionHost.Content = MakeTransitionCard(cardIdx);

        var transGroup = new M3ButtonGroup
        {
            GroupStyle = M3ButtonGroupStyle.Connected,
            SelectionMode = M3SelectionMode.Single,
            Size = M3ButtonSize.ExtraSmall,
            ItemsSource =
            [
                new M3ButtonGroupItem("SharedAxisX"),
                new M3ButtonGroupItem("SharedAxisY"),
                new M3ButtonGroupItem("SharedAxisZ"),
                new M3ButtonGroupItem("FadeThrough"),
                new M3ButtonGroupItem("Container"),
                new M3ButtonGroupItem("Fade")
            ]
        };
        transGroup.SelectionChanged += (_, _) => transitionHost.TransitionKind = (M3TransitionKind)transGroup.SelectedIndex;

        var prevTransBtn = new M3Button { Variant = M3ButtonVariant.Outlined, Size = M3ButtonSize.ExtraSmall, Text = "Backward", IconKind = M3IconKind.ArrowBack };
        prevTransBtn.Click += (_, _) => { transitionHost.IsForward = false; transitionHost.Content = MakeTransitionCard(++cardIdx); };
        var nextTransBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "Forward", TrailingIconKind = M3IconKind.ArrowForward };
        nextTransBtn.Click += (_, _) => { transitionHost.IsForward = true; transitionHost.Content = MakeTransitionCard(++cardIdx); };

        stack.Children.Add(DemoHelpers.SectionCard("M3 Transition Patterns Playground", "Switch transition types and trigger Forward / Backward animations.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    transGroup,
                    transitionHost,
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Children = { prevTransBtn, nextTransBtn } }
                }
            }));

        // 3. All 36 Official M3 Expressive Shapes + Live Morph Sandbox
        var morphStage = new M3MorphShape
        {
            Width = 112,
            Height = 112,
            Shape = M3ShapeKind.Circle,
            ActiveShape = M3ShapeKind.SoftBurst,
            MorphOnPointerOver = true,
            MorphRotationDegrees = 35,
            AmbientRotateDegreesPerSecond = 18
        };
        morphStage.Bind(M3MorphShape.FillProperty, this.GetResourceObservable("M3PrimaryContainer"));
        morphStage.Bind(M3MorphShape.StrokeProperty, this.GetResourceObservable("M3Primary"));
        morphStage.StrokeThickness = 2;

        var morphInfo = DemoHelpers.Caption("Hover or toggle below: Circle ↔ SoftBurst (All 36 shapes clickable!)");
        var morphToggle = new M3Switch { Label = "Force Morphed Target" };
        morphToggle.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Switch.IsCheckedProperty) morphStage.IsMorphed = morphToggle.IsChecked;
        };

        var shapesGrid = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
        bool assignActiveNext = true;
        foreach (M3ShapeKind kind in Enum.GetValues<M3ShapeKind>())
        {
            var preview = new M3MorphShape
            {
                Width = 42,
                Height = 42,
                Shape = kind,
                ActiveShape = M3ShapeKind.Circle,
                MorphOnPointerOver = true
            };
            preview.Bind(M3MorphShape.FillProperty, this.GetResourceObservable("M3SecondaryContainer"));

            var lbl = new TextBlock
            {
                Text = kind.ToString(),
                FontSize = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxWidth = 74
            };
            lbl.Bind(TextBlock.ForegroundProperty, this.GetResourceObservable("M3OnSurfaceVariant"));

            var tile = new Border
            {
                Width = 82,
                Padding = new Thickness(4, 8),
                Margin = new Thickness(0, 0, 6, 6),
                CornerRadius = new CornerRadius(10),
                Cursor = new Cursor(StandardCursorType.Hand),
                Child = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center, Children = { preview, lbl } }
            };
            tile.Bind(Border.BackgroundProperty, this.GetResourceObservable("M3SurfaceContainerLow"));

            var capturedKind = kind;
            tile.PointerPressed += (_, _) =>
            {
                if (assignActiveNext)
                {
                    morphStage.ActiveShape = capturedKind;
                    morphStage.IsMorphed = true;
                    morphToggle.IsChecked = true;
                }
                else
                {
                    morphStage.Shape = capturedKind;
                    morphStage.IsMorphed = false;
                    morphToggle.IsChecked = false;
                }
                assignActiveNext = !assignActiveNext;
                morphInfo.Text = $"Morph Pair: {morphStage.Shape} ↔ {morphStage.ActiveShape}";
            };
            shapesGrid.Children.Add(tile);
        }

        stack.Children.Add(DemoHelpers.SectionCard("36 Official M3 Expressive Shapes & Morph Sandbox", "Click shapes in the grid to alternate setting Base Shape and Active Morph Target.",
            new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 20,
                        Children = { morphStage, new StackPanel { Spacing = 8, VerticalAlignment = VerticalAlignment.Center, Children = { morphInfo, morphToggle } } }
                    },
                    shapesGrid
                }
            }));

        // 4. Expressive M3RollingNumber & M3HelloSplash
        int odometerVal = 128;
        var rolling = new M3RollingNumber { Text = "128.4h", FontSize = 36, FontWeight = FontWeight.Bold };
        var rollIncBtn = new M3Button { Variant = M3ButtonVariant.Filled, Size = M3ButtonSize.ExtraSmall, Text = "+17" };
        rollIncBtn.Click += (_, _) => { odometerVal += 17; rolling.Text = $"{odometerVal}.{(odometerVal * 3) % 10}h"; };
        var rollRandBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.ExtraSmall, Text = "Randomize" };
        rollRandBtn.Click += (_, _) => { odometerVal = Random.Shared.Next(10, 9999); rolling.Text = $"{odometerVal}.{Random.Shared.Next(0, 9)}h"; };

        var splash = new M3HelloSplash { Preset = M3HelloSplashPreset.Hello, Height = 136, AutoPlay = true };
        var replayBtn = new M3Button { Variant = M3ButtonVariant.Tonal, Size = M3ButtonSize.ExtraSmall, Text = "Replay Cursive", IconKind = M3IconKind.Refresh };
        replayBtn.Click += (_, _) => splash.Replay();

        var scrubSlider = new M3Slider { Minimum = 0, Maximum = 1.9, Value = 1.9, Width = 240, ShowValueIndicator = false };
        scrubSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == M3Slider.ValueProperty)
                splash.SetElapsed(scrubSlider.Value);
        };

        stack.Children.Add(DemoHelpers.SectionCard("Expressive Motion Controls: M3RollingNumber & M3HelloSplash", "Spring-driven odometer digit drums + Apple Hello-inspired cursive stroke timeline.",
            new StackPanel
            {
                Spacing = 14,
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, Children = { rolling, rollIncBtn, rollRandBtn } },
                    new M3Divider(),
                    new Border
                    {
                        CornerRadius = new CornerRadius(16),
                        Padding = new Thickness(16),
                        Background = new SolidColorBrush(Color.Parse("#141926")),
                        Child = splash
                    },
                    new WrapPanel
                    {
                        Children =
                        {
                            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 16, 8), Children = { replayBtn } },
                            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { DemoHelpers.Caption("Scrub Timeline:"), scrubSlider } }
                        }
                    }
                }
            }));

        Content = stack;
    }
}
