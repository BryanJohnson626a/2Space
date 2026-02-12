using System;

namespace Space.Simulation;

using SpaceMath;

public class StellarObject
{
    public double Mass = 1;
    public SVector2 AbsoluteVelocity { get; protected set; }
    public SVector2 AbsolutePosition { get; protected set; }
    public Angle AbsoluteRotationVelocity { get; protected set; }
    public Angle AbsoluteRotation { get; protected set; }

    public SVector2 AbsoluteForward => SVector2.Up.Rotated(AbsoluteRotation);

    public StellarObject()
    {
    }

    public StellarObject(StellarObject other)
    {
        ArgumentNullException.ThrowIfNull(other);
        Mass = other.Mass;
        AbsoluteVelocity = other.AbsoluteVelocity;
        AbsolutePosition = other.AbsolutePosition;
        AbsoluteRotationVelocity = other.AbsoluteRotationVelocity;
        AbsoluteRotation = other.AbsoluteRotation;
    }
}