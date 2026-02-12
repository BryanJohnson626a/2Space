using System;

namespace Space.Simulation.SpaceMath;

// High precision angle, locked between 0 and 2pi.
public struct Angle
{
    public double Radians
    {
        set => radians = Normalize(value);
        get => radians;
    }

    private double radians;

    public static implicit operator double(Angle r) => r.Radians;

    public static implicit operator Angle(double d) => new Angle { Radians = d };

    private static double Normalize(double radians)
    {
        double n = radians % Math.Tau;
        if (n < -Math.PI) n += Math.Tau;
        if (n > Math.PI) n -= Math.Tau;
        return n;
    }

    public override string ToString()
    {
        return $"{radians} rad";
    }
}