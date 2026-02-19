using System;

namespace Space.Simulation.SpaceMath;

// High precision 2d vector for space simulation.
public record struct SVector2
{
    public static readonly SVector2 Zero = new(0, 0);
    public static readonly SVector2 Up = new(0, -1);
    public static readonly SVector2 Down = new(0, 1);
    public static readonly SVector2 Left = new(-1, 0);
    public static readonly SVector2 Right = new(1, 0);
    public static readonly SVector2 Unit = new(1, 1);


    public double X = 0;
    public double Y = 0;

    public SVector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public static explicit operator Godot.Vector2(SVector2 vector) => new((float)vector.X, (float)vector.Y);
    public static explicit operator SVector2(Godot.Vector2 vector) => new(vector.X, vector.Y);


    public static SVector2 operator -(SVector2 left, SVector2 right)
    {
        return new SVector2(left.X - right.X, left.Y - right.Y);
    }

    public static SVector2 operator +(SVector2 left, SVector2 right)
    {
        return new SVector2(left.X + right.X, left.Y + right.Y);
    }

    public static SVector2 operator *(SVector2 left, double right)
    {
        return new SVector2(left.X * right, left.Y * right);
    }

    public static SVector2 operator /(SVector2 left, double right)
    {
        return new SVector2(left.X / right, left.Y / right);
    }

    // Returns the length of the line squared.
    public double Squared()
    {
        return X * X + Y * Y;
    }

    public double Length()
    {
        return Math.Sqrt(Squared());
    }

    // Returns a unit vector with the same direction as this vector.
    public SVector2 Normalized()
    {
        double length = Math.Sqrt(Squared());
        return new SVector2(X / length, Y / length);
    }

    // Returns the clockwise, unit normal vector of this vector.
    public SVector2 Normal()
    {
        SVector2 normal = Normalized();
        normal.X = -normal.X;
        return normal;
    }

    // Rotates the vector counter-clockwise around the origin.
    public readonly SVector2 Rotated(Angle rotation)
    {
        return new SVector2(X * Math.Cos(rotation) - Y * Math.Sin(rotation),
            X * Math.Sin(rotation) + Y * Math.Cos(rotation));
    }

    // Rotates the vector counter-clockwise around a given center point.
    public SVector2 RotatedAround(SVector2 center, Angle rotation)
    {
        return (this - center).Rotated(rotation) + center;
    }

    // Calculates the cross-product of two vectors.
    public static double Cross(SVector2 left, SVector2 right)
    {
        return left.X * right.Y - left.Y * right.X;
    }

    public static double Dot(SVector2 left, SVector2 right)
    {
        return left.X * right.X + left.Y * right.Y;
    }

    public static double Angle(SVector2 from, SVector2 to)
    {
        double A = Cross(from, to);
        double B = Dot(from, to);
        return Math.Atan2(A, B);
    }

    public static double UnsignedAngle(SVector2 from, SVector2 to)
    {
        return Math.Acos(Dot(from, to) / (from.Length() * to.Length()));
    }

    public static implicit operator string(SVector2 vector)
    {
        return $"({vector.X}, {vector.Y})";
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    public Godot.Vector2[] GetDrawPoints(SVector2 origin, Game.Camera camera)
    {
        Godot.Vector2 start = camera.SpacePositionToCamera(origin);
        Godot.Vector2 end = camera.SpacePositionToCamera(origin + this);
        Godot.Vector2 back = (start - end).Normalized() * 10;
        Godot.Vector2 arrowLeft = back.Rotated(0.5f);
        Godot.Vector2 arrowRight = back.Rotated(-0.5f);
        return
        [
            start,
            end + back,
            end,
            end + arrowLeft,
            end + arrowRight,
            end
        ];
    }

    // Returns a unit vector pointing to the right.
    // If an angle is given, it will be rotated counter-clockwise by that amount.
    public static SVector2 UnitVector(Angle angle = default)
    {
        return new(Math.Cos(angle), Math.Sin(angle));
    }
}