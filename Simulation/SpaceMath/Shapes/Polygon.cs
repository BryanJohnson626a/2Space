using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;


public class Polygon : Shape
{
    public SVector2[] Vertices;
    protected override double drawRadius => furthestPoint;
    protected override int drawResolution => Vertices.Length;
    protected override bool drawFill => false;

    private double furthestPoint;

    public override SVector2 Center
    {
        get => Centroid();
        set => Shift(value - Center);
    }

    public Polygon(SVector2[] vertices)
    {
        if (vertices.Length < 3)
        {
            throw new ArgumentException("A polygon must have at least 3 vertices.");
        }

        Vertices = vertices;

        furthestPoint = 0;
        foreach (SVector2 vertex in Vertices)
        {
            double distanceFromCenter = (vertex - Center).Length();
            if (distanceFromCenter > furthestPoint)
            {
                furthestPoint = distanceFromCenter;
            }
        }
    }

    public SVector2 Centroid()
    {
        throw new NotImplementedException();
    }

    public void Shift(SVector2 shift)
    {
        for (int i = 0; i < Vertices.Length; i++)
        {
            Vertices[i] += shift;
        }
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
        Vector2[] points = new Vector2[Vertices.Length + 1];
        for (int i = 0; i < Vertices.Length; i++)
        {
            points[i] = camera.SpacePositionToCamera(Vertices[i]);
        }

        points[^1] = camera.SpacePositionToCamera(Vertices[0]);
        return points;
    }
}
