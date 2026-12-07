namespace EGGtCSPlatform.ViewModels.Pages;

public sealed record ElectrodePositionDefinition(
    string Id,
    string Position,
    double ReferenceX,
    double ReferenceY,
    ElectrodeRole DefaultRole = ElectrodeRole.None,
    ElectrodeVector3? Position3D = null,
    ElectrodeVector3? Normal3D = null
);

// The single mapping from reference-image coordinates to head-map canvas coordinates.
// Every page that draws electrode points must use it so the points never move between pages.
public static class ElectrodeHeadMapLayout
{
    private const double ReferenceCenterX = 286d;
    private const double ReferenceCenterY = 287d;
    private const double MapCenterX = 426d;
    private const double MapCenterY = 450d;
    private const double HorizontalScale = 1.124d;
    private const double VerticalScale = 1.35d;
    private const double PointRadius = 22d;

    // Top-left corner of the point on the head-map canvas.
    public static (double X, double Y) GetPointOrigin(ElectrodePositionDefinition position) =>
        (
            MapCenterX + (position.ReferenceX - ReferenceCenterX) * HorizontalScale - PointRadius,
            MapCenterY + (position.ReferenceY - ReferenceCenterY) * VerticalScale - PointRadius
        );
}

// Anatomical coordinates: millimetres, +X wearer right, +Y anterior, +Z superior.
public sealed record ElectrodeVector3(double X = double.NaN, double Y = double.NaN, double Z = double.NaN)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
    public double Length => System.Math.Sqrt(X * X + Y * Y + Z * Z);
    public bool IsDirection => IsFinite && double.IsFinite(Length) && Length > 1e-9;
}
