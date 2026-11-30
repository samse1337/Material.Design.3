using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using MaterialDesign3.Motion;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Controls;

/// <summary>
/// Sleek capsule segmented control with recessed track, floating elevated pill, and 120Hz spring sliding motion.
/// </summary>
public partial class M3SegmentedTabs : UserControl
{
    public static readonly StyledProperty<string> LabelsProperty =
        AvaloniaProperty.Register<M3SegmentedTabs, string>(nameof(Labels), "");

    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<M3SegmentedTabs, int>(nameof(SelectedIndex), 0, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    public string Labels
    {
        get => GetValue(LabelsProperty);
        set => SetValue(LabelsProperty, value);
    }

    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    private readonly List<Button> _buttons = [];
    private readonly List<TextBlock> _labels = [];
    private readonly M3SpringSolver _xSolver = new(0, 0.72, 580);
    private readonly M3SpringSolver _wSolver = new(88, 0.76, 540);
    private readonly M3VsyncLoop _loop;
    private bool _snappedOnce;

    public M3SegmentedTabs()
    {
        InitializeComponent();
        _loop = new M3VsyncLoop(this, OnFrame);
        PART_TabsHost.LayoutUpdated += (_, _) => UpdateSliderTarget(snap: !_snappedOnce);
        EffectiveViewportChanged += (_, _) => UpdateSliderTarget(snap: !_snappedOnce);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        M3ThemeManager.Instance.ThemeChanged += UpdateVisuals;
        UpdateVisuals();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        M3ThemeManager.Instance.ThemeChanged -= UpdateVisuals;
        _loop.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == LabelsProperty)
            RebuildButtons();
        else if (change.Property == SelectedIndexProperty)
        {
            UpdateVisuals();
            UpdateSliderTarget(snap: false);
        }
    }

    private void RebuildButtons()
    {
        _buttons.Clear();
        _labels.Clear();
        PART_TabsHost.Children.Clear();
        _snappedOnce = false;

        string[] parts = Labels.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (int i = 0; i < parts.Length; i++)
        {
            int idx = i;
            var label = new TextBlock
            {
                Text = parts[i],
                FontSize = 13,
                FontWeight = FontWeight.Medium,
                VerticalAlignment = VerticalAlignment.Center
            };

            var btn = new Button
            {
                Content = label,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                CornerRadius = new CornerRadius(16),
                Height = 32,
                Padding = new Thickness(16, 0),
                Cursor = M3Cursors.Hand,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            btn.Click += (_, _) => SelectedIndex = idx;

            _labels.Add(label);
            _buttons.Add(btn);
            PART_TabsHost.Children.Add(btn);
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        IBrush activeFg = this.FindResource("M3SegmentPillForeground") as IBrush ?? Brushes.White;
        IBrush inactiveFg = this.FindResource("M3OnSurfaceVariant") as IBrush ?? Brushes.Gray;

        for (int i = 0; i < _buttons.Count; i++)
        {
            bool selected = i == SelectedIndex;
            IBrush fg = selected ? activeFg : inactiveFg;
            _buttons[i].Foreground = fg;
            _labels[i].Foreground = fg;
            _labels[i].FontWeight = selected ? FontWeight.SemiBold : FontWeight.Medium;
        }
    }

    private void UpdateSliderTarget(bool snap)
    {
        if (SelectedIndex < 0 || SelectedIndex >= _buttons.Count)
            return;

        var targetBtn = _buttons[SelectedIndex];
        double targetX = targetBtn.Bounds.X;
        double targetW = targetBtn.Bounds.Width;
        if (targetW <= 2) return;

        _xSolver.ConfigureForCurrentScheme(0.70, 580, 0.92, 920);
        _wSolver.ConfigureForCurrentScheme(0.74, 540, 0.92, 920);

        if (snap)
        {
            _xSolver.Snap(targetX);
            _wSolver.Snap(targetW);
            PART_Slider.Width = targetW;
            Canvas.SetLeft(PART_Slider, targetX);
            _snappedOnce = true;
            return;
        }

        _xSolver.SetTarget(targetX);
        _wSolver.SetTarget(targetW);
        _loop.Start();
    }

    private bool OnFrame(double dt, TimeSpan _)
    {
        bool movingX = _xSolver.Step(dt);
        bool movingW = _wSolver.Step(dt);

        PART_Slider.Width = Math.Max(24, _wSolver.Value);
        Canvas.SetLeft(PART_Slider, _xSolver.Value);
        return movingX || movingW;
    }
}
