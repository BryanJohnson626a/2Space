using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public readonly struct LineSegment : IShape
{
    // An arbitrary point along the line.
    public SVector2 Center => (Start + End) / 2;
    public double Radius => Length / 2;
    public bool Valid { get; init; }


    public SVector2 Start { get; init; }
    public SVector2 End { get; init; }


    // The length of the segment.
    public double Length => (End - Start).Length();

    // A unit vector pointing in the direction of the segment.
    public SVector2 Direction => (End - Start).Normalized();

    // A unit normal vector pointing out of the segment.
    public SVector2 Normal => (End - Start).Normal();

    public LineSegment(SVector2 start, SVector2 end)
    {
        Start = start;
        End = end;
        Valid = true;
    }

    public bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    public List<SVector2> GetPoints(double epsilon) => [Start, End];


    // Returns the infinite line that passes through this segment.
    public Line InfiniteLine()
    {
        return new Line(Start, Direction);
    }
}