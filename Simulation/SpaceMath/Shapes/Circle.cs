using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public class Circle : Shape
{
    public sealed override SVector2 Center { get; set; }
    public double Radius;
    protected override double drawRadius => Radius;
    protected override int drawResolution => 100;
    protected override bool drawFill => false;

    public Circle(SVector2 center, double radius)
    {
        Center = center;
        Radius = radius;
    }

    public override bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public override bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    // Get the points for a circle based on a desired epsilon.
    // epsilon measures how far (in space units) the circle can be from a perfect circle.
    // Usually epsilon should be equivalent to ~1 pixel in screen space.
    public SVector2[] GetPointsEpsilon(double epsilon)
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

        return circlePoints.ToArray();
    }

    public override SVector2[] GetPoints(int resolution)
    {
        SVector2 upVector = SVector2.Up * Radius;
        SVector2[] circlePoints = new SVector2[resolution + 1];
        for (int i = 0; i <= resolution; ++i)
        {
            circlePoints[i] = Center + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        return circlePoints;
    }

    protected override Vector2[] GetDrawPoints(Camera camera, int resolution = 0)
    {
        Vector2 worldCenter = camera.SpacePositionToCamera(Center);
        float worldRadius = camera.SpaceDistanceToCamera(Radius);
        Vector2 upVector = Vector2.Up * worldRadius;
        Vector2[] circlePoints = new Vector2[resolution + 1];
        for (int i = 0; i <= resolution; ++i)
        {
            circlePoints[i] = worldCenter + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        return circlePoints;
    }
}