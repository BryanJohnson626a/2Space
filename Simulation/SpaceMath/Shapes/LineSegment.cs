using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public class LineSegment : Shape
{
    public SVector2 Start;
    public SVector2 End;
    protected override double drawRadius => (Start - End).Length();
    protected override int drawResolution => 2;
    protected override bool drawFill => false;

    public override SVector2 Center
    {
        get => Midpoint();
        set => Shift(value - Center);
    }

    public double Length => (End - Start).Length();
    public SVector2 Normal => (End - Start).Normal();

    public LineSegment(SVector2 start, SVector2 end)
    {
        Start = start;
        End = end;
    }

    public SVector2 Midpoint()
    {
        return (Start + End) * 0.5;
    }

    public void Shift(SVector2 shift)
    {
        Start += shift;
        End += shift;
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
        return
        [
            camera.SpacePositionToCamera(Start),
            camera.SpacePositionToCamera(End)
        ];
    }
}