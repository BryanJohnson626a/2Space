using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public class BoundingBox : Shape
{
    public sealed override SVector2 Center
    {
        get => Position + Size / 2;
        set => Position = value - Size / 2;
    }

    // The top left point of the bounding box.
    public SVector2 Position;

    // The size (height/width) of the box.
    public SVector2 Size;

    public SVector2 TopLeft => Position;
    public SVector2 BottomRight => Position + Size;
    public SVector2 TopRight => new(Position.X + Size.X, Position.Y);
    public SVector2 BottomLeft => new(Position.X, Position.Y + Size.Y);

    protected override bool drawFill => false;

    protected override double drawRadius => Size.Length();

    protected override int drawResolution => 4;

    public BoundingBox(SVector2 position, SVector2 size)
    {
        Position = position;
        Size = size;
        if (size.X <= 0 || size.Y <= 0)
        {
            Valid = false;
            GD.PrintErr("Bounding box must have positive size.");
        }
    }

    public override bool Contains(SVector2 point)
    {
        return point.X >= Position.X &&
               point.X <= Position.X + Size.X &&
               point.Y >= Position.Y &&
               point.Y <= Position.Y + Size.Y;
    }

    public override bool Contains(SVector2 point, double radius)
    {
        return point.X >= Position.X - radius &&
               point.X <= Position.X + Size.X + radius &&
               point.Y >= Position.Y - radius &&
               point.Y <= Position.Y + Size.Y + radius;
    }

    // Returns true if the line from A to B can't intersect the bounding box.
    // If it returns false, there may or may not be an intersection.
    // Checks if both points are fully to one side of the bounding box in the X or Y axis.
    public bool CantIntersect(SVector2 A, SVector2 B)
    {
        return (A.X < Position.X && B.X < Position.X) ||
               (A.Y < Position.Y && B.Y < Position.Y) ||
               (A.X > Position.X + Size.X && B.X > Position.X + Size.X) ||
               (A.Y > Position.Y + Size.Y && B.Y > Position.Y + Size.Y);
    }

    // Returns true if the line from A to be could pass through the bounding box.
    public bool CanIntersect(SVector2 A, SVector2 B)
    {
        return !CantIntersect(A, B);
    }

    // Returns true if the line from A to B can't intersect the bounding box.
    // If it returns false, there may or may not be an intersection.
    // Checks if both points are fully to one side of the bounding box in the X or Y axis.
    public bool CantIntersect(SVector2 A, SVector2 B, double size)
    {
        return (A.X + size < Position.X && B.X + size < Position.X) ||
               (A.Y + size < Position.Y && B.Y + size < Position.Y) ||
               (A.X - size > Position.X + Size.X && B.X - size > Position.X + Size.X) ||
               (A.Y - size > Position.Y + Size.Y && B.Y - size > Position.Y + Size.Y);
    }

    // Returns true if the line from A to be could pass through the bounding box.
    public bool CanIntersect(SVector2 A, SVector2 B, double size)
    {
        return !CantIntersect(A, B, size);
    }

public override SVector2[] GetPoints(int resolution)
    {
        throw new NotImplementedException();
    }

    protected override Vector2[] GetDrawPoints(Camera camera, int resolution)
    {
        return
        [
            camera.SpacePositionToCamera(TopLeft),
            camera.SpacePositionToCamera(TopRight),
            camera.SpacePositionToCamera(BottomRight),
            camera.SpacePositionToCamera(BottomLeft),
            camera.SpacePositionToCamera(TopLeft)
        ];
    }

    public void Scale(double factor)
    {
        Position += Size * (1 - factor) / 2;
        Size *= factor;
    }
}
