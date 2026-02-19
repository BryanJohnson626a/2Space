/*
using System;
using System.Collections.Generic;

namespace Space.Simulation.SpaceMath.Shapes;

public readonly struct Dot : IShape
{
    // An arbitrary point along the line.
    public required SVector2 Center { get; init; }
    public double Radius => 0;
    public required bool Valid { get; init; }

    public static Dot Build(SVector2 center)
    {
        return new Dot
        {
            Center = center,
            Valid = double.IsFinite(center.X) && double.IsFinite(center.Y)
        };
    }

    public List<SVector2> GetPoints(double epsilon)
    {
        Circle dot = Circle.Build(Center, epsilon * 10);
        return dot.GetPoints(epsilon);
    }

    public bool Contains(SVector2 point)
    {
        throw new InvalidOperationException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new InvalidOperationException();
    }
}
*/