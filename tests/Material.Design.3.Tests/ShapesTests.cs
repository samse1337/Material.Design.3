using System;
using MaterialDesign3.Shapes;
using Xunit;

namespace MaterialDesign3.Tests;

public sealed class ShapesTests
{
    [Fact]
    public void All36Shapes_HaveUniform96PointNormalizedContours()
    {
        var kinds = Enum.GetValues<M3ShapeKind>();
        Assert.Equal(36, kinds.Length);

        foreach (var kind in kinds)
        {
            var pts = M3ExpressiveShapes.GetContour(kind);
            Assert.Equal(M3ExpressiveShapes.SampleCount, pts.Length);

            foreach (var (x, y) in pts)
            {
                Assert.True(double.IsFinite(x) && double.IsFinite(y), $"Non-finite vertex in {kind}");
                Assert.InRange(x, -1.05, 1.05);
                Assert.InRange(y, -1.05, 1.05);
            }
        }
    }

    [Fact]
    public void DefaultLoadingSequence_Contains7ValidShapes()
    {
        Assert.Equal(7, M3ExpressiveShapes.DefaultLoadingSequence.Length);
        foreach (var kind in M3ExpressiveShapes.DefaultLoadingSequence)
            Assert.Equal(96, M3ExpressiveShapes.GetContour(kind).Length);
    }
}
