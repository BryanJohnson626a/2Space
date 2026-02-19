using System;
using System.Collections.Generic;
using System.Linq;

namespace Space.Simulation.SpaceMath.Shapes;


public readonly struct Circle : IShape
{
    public required SVector2 Center { get; init; }
    public required double Radius { get; init; }
    public required bool Valid { get; init; }

    public static Circle Build(SVector2 center, double radius)
    {
        return new Circle
        {
            Center = center,
            Radius = radius,
            Valid = radius > 0 && double.IsFinite(radius)
        };
    }
    public static Circle Build(double radius)
    {
        return new Circle
        {
            Center = SVector2.Zero,
            Radius = radius,
            Valid = radius > 0 && double.IsFinite(radius)
        };
    }

    public bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    // Get the points for a circle based on a desired epsilon.
    // epsilon measures how far (in space units) the circle can be from a perfect circle.
    // Usually epsilon should be equivalent to ~1 pixel in screen space.
    public List<SVector2> GetPoints(double epsilon)
    {
        // Calculate the necessary arc length needed to make the real epsilon equal to the desired epsilon.
        // Calculated from the distance between the true midpoint and the average of the two surrounding points.
        // E^2 = (r * cos(T) - (r + r * cos(2T)) / 2)^2 + (r * sin(T) - (0 + r * sin(2T)) / 2)^2
        Angle arcStep = 2 * Math.Asin(Math.Sqrt(epsilon) / (Math.Sqrt(2) * Math.Sqrt(Radius)));

        SVector2 upVector = SVector2.Up * Radius;
        List<SVector2> circlePoints = new();

        double arcAngle = 0;
        while (arcAngle < Math.Tau)
        {
            circlePoints.Add(Center + upVector.Rotated(arcAngle));
            arcAngle += arcStep;
        }
        circlePoints.Add(circlePoints.First());

        return circlePoints;
    }
}