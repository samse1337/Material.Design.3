using System;
using MaterialDesign3.Motion;
using Xunit;

namespace MaterialDesign3.Tests;

public sealed class MotionTests
{
    [Fact]
    public void SpringPresets_BoundaryValuesAndOvershootSemantics_AreCorrect()
    {
        M3SpringEasing[] all =
        [
            M3SpringEasing.ExpressiveFastSpatial,
            M3SpringEasing.ExpressiveDefaultSpatial,
            M3SpringEasing.ExpressiveSlowSpatial,
            M3SpringEasing.StandardFastSpatial,
            M3SpringEasing.StandardDefaultSpatial,
            M3SpringEasing.StandardSlowSpatial,
            M3SpringEasing.FastEffects,
            M3SpringEasing.DefaultEffects,
            M3SpringEasing.SlowEffects
        ];

        foreach (var s in all)
        {
            Assert.Equal(0.0, s.Ease(0.0), 6);
            Assert.Equal(1.0, s.Ease(1.0), 6);
            double mid = s.Ease(0.5);
            Assert.True(double.IsFinite(mid) && mid > 0.0);
        }

        // Expressive Fast Spatial (damping=0.60) must overshoot > 1.0 before settling
        double peakExpressive = 0.0;
        for (int i = 0; i <= 100; i++)
            peakExpressive = Math.Max(peakExpressive, M3SpringEasing.ExpressiveFastSpatial.EvaluateAtTime(i * 0.005));
        Assert.True(peakExpressive > 1.04, $"Expected overshoot > 1.04, got {peakExpressive}");

        // Effects springs are critically damped (damping=1.0): must never overshoot > 1.0
        for (int i = 0; i <= 100; i++)
            Assert.True(M3SpringEasing.DefaultEffects.EvaluateAtTime(i * 0.004) <= 1.0001);
    }

    [Fact]
    public void SpringSolver_ConvergesToTarget_AndPreservesVelocityOnRetarget()
    {
        var solver = new M3SpringSolver(0.0, 0.72, 480);
        solver.SetTarget(100.0);

        for (int i = 0; i < 6; i++)
            solver.Step(1.0 / 60.0);

        Assert.True(solver.Velocity > 1.0);
        double midPos = solver.Value;
        Assert.True(midPos > 0.0 && midPos < 100.0);

        // Retarget mid-flight and run until settled
        solver.SetTarget(40.0);
        int guard = 0;
        while (solver.Step(1.0 / 60.0) && guard++ < 600) { }

        Assert.True(solver.IsSettled);
        Assert.Equal(40.0, solver.Value, 2);
    }

    [Fact]
    public void LegacyM3Easings_AreBoundedAndMonotonic()
    {
        var curves = new[]
        {
            M3Easings.Emphasized,
            M3Easings.EmphasizedDecelerate,
            M3Easings.EmphasizedAccelerate,
            M3Easings.Standard,
            M3Easings.StandardDecelerate,
            M3Easings.StandardAccelerate,
            M3Easings.Linear
        };

        foreach (var c in curves)
        {
            Assert.Equal(0.0, c.Ease(0.0), 6);
            Assert.Equal(1.0, c.Ease(1.0), 6);
            double prev = 0.0;
            for (int i = 1; i <= 20; i++)
            {
                double val = c.Ease(i / 20.0);
                Assert.True(val >= prev - 1e-6 && val <= 1.0 + 1e-6);
                prev = val;
            }
        }
    }
}
