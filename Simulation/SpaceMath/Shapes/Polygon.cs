using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;


public readonly struct Polygon : IShape
{
    // An arbitrary point along the line.
    public SVector2 Center => Centroid();
    public double Radius => GetRadius();
    public bool Valid { get; init; }
    
    public List<SVector2> Vertices { get; init; }

    public double GetRadius()
    {
        double furthestPoint = 0;
        foreach (SVector2 vertex in Vertices)
        {
            double distanceFromCenter = (vertex - Center).Length();
            if (distanceFromCenter > furthestPoint)
            {
                furthestPoint = distanceFromCenter;
            }
        }
        return furthestPoint;
    }

    public Polygon(List<SVector2> vertices)
    {
        Vertices = vertices;
        
        if (vertices.Count < 3)
        {
            Valid = false;
        }

        Valid = true;
    }

    public SVector2 Centroid()
    {
        throw new NotImplementedException();
    }

    public List<SVector2> GetPoints(double epsilon) => [..Vertices, Vertices[0]];

    public bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }
}
