using System;
using System.Collections.Generic;
using Godot;
using Space.Game;

namespace Space.Simulation.SpaceMath.Shapes;

// Describes an infinite line in 2D space/
public readonly struct Line : IShape
{
    // An arbitrary point along the line.
    public SVector2 Center { get; init; }
    public double Radius => Double.PositiveInfinity;
    public bool Valid { get; init; }
    
    public List<SVector2> GetPoints(double epsilon)
    {
        throw new InvalidOperationException();
    }

    public bool Contains(SVector2 point)
    {
        throw new InvalidOperationException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new InvalidOperationException();
    }

    // A vector that defines the direction of the line.
    public SVector2 Direction { get; init; }
    

    public Line(SVector2 point, SVector2 direction)
    {
        Center = point;
        Direction = direction.Normalized();
        Valid = true;
    }

    public Line(SVector2 point, Angle angle)
    {
        Center = point;
        Direction = SVector2.UnitVector(angle);
        Valid = true;
    }
}