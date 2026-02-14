using System;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public class Dot : Shape
{
    public override SVector2 Center { get; set; }
    public float ScreenSize;
    protected override double drawRadius => 0;
    protected override int drawResolution => 8;
    protected override bool drawFill => true;

    public Dot(float size, Color color = default, SVector2 center = default)
    {
        ScreenSize = size;
        Center = center;
        Color = color;
    }

    public override bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public override bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    public override SVector2[] GetPoints(int resolution)
    {
        throw new NotImplementedException();
    }

    protected override Vector2[] GetDrawPoints(Camera camera, int resolution)
    {
        if (resolution <= 0)
        {
            throw new ArgumentException("Number of segments must be positive.");
        }

        if (resolution > 1000)
        {
            throw new ArgumentException("Too many segments.");
        }

        Vector2 worldCenter = camera.SpacePositionToCamera(Center);
        float worldRadius = ScreenSize;
        Vector2 upVector = Vector2.Up * worldRadius;
        Vector2[] circlePoints = new Vector2[resolution + 1];
        for (int i = 0; i < resolution; ++i)
        {
            circlePoints[i] = worldCenter + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        circlePoints[resolution] = circlePoints[0];

        return circlePoints;
    }
}