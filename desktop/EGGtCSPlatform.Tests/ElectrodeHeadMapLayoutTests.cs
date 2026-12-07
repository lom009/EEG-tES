using EGGtCSPlatform.ViewModels.Pages;
using Xunit;

namespace EGGtCSPlatform.Tests;

public sealed class ElectrodeHeadMapLayoutTests
{
    private const double Tolerance = 1e-9;

    private static ElectrodePositionDefinition At(double x, double y) =>
        new("p", "测试点", x, y);

    [Fact]
    public void ReferenceCenterMapsToMapCenterMinusPointRadius()
    {
        var (x, y) = ElectrodeHeadMapLayout.GetPointOrigin(At(286, 287));

        Assert.Equal(404d, x, Tolerance);
        Assert.Equal(428d, y, Tolerance);
    }

    [Theory]
    [InlineData(150, 123, 251.136, 206.6)]
    [InlineData(350, 123, 475.936, 206.6)]
    [InlineData(12, 20, 96.024, 67.55)]
    public void KnownReferencePointsMapToExpectedCanvasOrigins(
        double referenceX,
        double referenceY,
        double expectedX,
        double expectedY
    )
    {
        var (x, y) = ElectrodeHeadMapLayout.GetPointOrigin(At(referenceX, referenceY));

        Assert.Equal(expectedX, x, 6);
        Assert.Equal(expectedY, y, 6);
    }

    [Fact]
    public void HorizontalAndVerticalMovesScaleIndependently()
    {
        var (x0, y0) = ElectrodeHeadMapLayout.GetPointOrigin(At(200, 200));
        var (x1, y1) = ElectrodeHeadMapLayout.GetPointOrigin(At(300, 200));
        var (x2, y2) = ElectrodeHeadMapLayout.GetPointOrigin(At(200, 300));

        Assert.Equal(100 * 1.124d, x1 - x0, Tolerance);
        Assert.Equal(y0, y1, Tolerance);
        Assert.Equal(x0, x2, Tolerance);
        Assert.Equal(100 * 1.35d, y2 - y0, Tolerance);
    }

    [Fact]
    public void MirroredReferencePointsStayMirroredAroundTheMapCenter()
    {
        var (left, _) = ElectrodeHeadMapLayout.GetPointOrigin(At(286 - 90, 150));
        var (right, _) = ElectrodeHeadMapLayout.GetPointOrigin(At(286 + 90, 150));

        Assert.Equal(2 * 404d, left + right, Tolerance);
    }

    [Fact]
    public void OnlyReferenceCoordinatesDecidePosition()
    {
        var plain = At(180, 140);
        var detailed = plain with
        {
            Id = "other",
            Position = "另一个名称",
            Position3D = new ElectrodeVector3(10, 20, 30),
            Normal3D = new ElectrodeVector3(0, 0, 1),
        };

        Assert.Equal(
            ElectrodeHeadMapLayout.GetPointOrigin(plain),
            ElectrodeHeadMapLayout.GetPointOrigin(detailed)
        );
    }
}
