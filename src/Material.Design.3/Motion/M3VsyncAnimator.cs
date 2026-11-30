using System;
using Avalonia;
using Avalonia.Controls;
using MaterialDesign3.Theming;

namespace MaterialDesign3.Motion;

/// <summary>
/// Continuous 2nd-order damped spring physics solver that preserves velocity across mid-flight retargeting.
/// </summary>
public sealed class M3SpringSolver
{
    public double Value { get; private set; }
    public double Velocity { get; private set; }
    public double Target { get; private set; }
    public double Stiffness { get; set; }
    public double DampingRatio { get; set; }

    public M3SpringSolver(double initialValue = 0, double dampingRatio = 0.72, double stiffness = 520)
    {
        Value = initialValue;
        Target = initialValue;
        DampingRatio = dampingRatio;
        Stiffness = stiffness;
    }

    public void ConfigureForCurrentScheme(double expressiveDamping, double expressiveStiffness, double standardDamping, double standardStiffness)
    {
        if (M3ThemeManager.Instance.MotionScheme == M3MotionScheme.Expressive)
        {
            DampingRatio = expressiveDamping;
            Stiffness = expressiveStiffness;
        }
        else
        {
            DampingRatio = standardDamping;
            Stiffness = standardStiffness;
        }
    }

    public void Snap(double value)
    {
        Value = value;
        Target = value;
        Velocity = 0;
    }

    public void SetTarget(double target) => Target = target;

    public bool IsSettled =>
        Math.Abs(Value - Target) < 0.002 && Math.Abs(Velocity) < 0.01;

    /// <summary>
    /// Advances physics with sub-stepping for unconditional numerical stability at any refresh rate.
    /// Returns true while still moving.
    /// </summary>
    public bool Step(double dtSeconds)
    {
        double clampedDt = Math.Clamp(dtSeconds, 0.001, 0.033);
        const int subSteps = 2;
        double subDt = clampedDt / subSteps;
        double k = Stiffness;
        double c = 2.0 * DampingRatio * Math.Sqrt(k);

        for (int i = 0; i < subSteps; i++)
        {
            double disp = Value - Target;
            double accel = -k * disp - c * Velocity;
            Velocity += accel * subDt;
            Value += Velocity * subDt;
        }

        if (IsSettled)
        {
            Value = Target;
            Velocity = 0;
            return false;
        }

        return true;
    }
}

/// <summary>
/// Vsync-synchronized animation loop backed by TopLevel.RequestAnimationFrame (60/120/144Hz adaptive).
/// Automatically halts when the owner becomes invisible or detaches from the visual tree.
/// </summary>
public sealed class M3VsyncLoop
{
    private readonly Visual _owner;
    private readonly Func<double, TimeSpan, bool> _onFrame;
    private readonly Action? _onStopped;
    private int _generation;
    private bool _running;
    private TimeSpan? _lastTime;

    public bool IsRunning => _running;

    public M3VsyncLoop(Visual owner, Func<double, TimeSpan, bool> onFrame, Action? onStopped = null)
    {
        _owner = owner;
        _onFrame = onFrame;
        _onStopped = onStopped;
    }

    public void Start()
    {
        if (_running) return;
        var topLevel = TopLevel.GetTopLevel(_owner);
        if (topLevel is null || !_owner.IsEffectivelyVisible)
            return;

        _running = true;
        _lastTime = null;
        int gen = ++_generation;
        ScheduleNext(topLevel, gen);
    }

    public void Stop()
    {
        _generation++;
        _running = false;
        _lastTime = null;
    }

    private void ScheduleNext(TopLevel topLevel, int gen)
    {
        topLevel.RequestAnimationFrame(timestamp =>
        {
            if (gen != _generation || !_running)
                return;

            if (!_owner.IsEffectivelyVisible)
            {
                _running = false;
                _onStopped?.Invoke();
                return;
            }

            var currentTop = TopLevel.GetTopLevel(_owner);
            if (currentTop is null)
            {
                _running = false;
                _onStopped?.Invoke();
                return;
            }

            double dt = _lastTime.HasValue
                ? Math.Clamp((timestamp - _lastTime.Value).TotalSeconds, 0.001, 0.033)
                : 1.0 / 60.0;
            _lastTime = timestamp;

            bool keepGoing = _onFrame(dt, timestamp);
            if (keepGoing && _running && gen == _generation)
                ScheduleNext(currentTop, gen);
            else
                _running = false;
        });
    }
}
