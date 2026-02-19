using System;
using System.Collections.Generic;

namespace Space.Simulation;

using SpaceMath;
using SpaceMath.Shapes;

public readonly struct SimulatedOrbit
{
    // The Ellipse that traces the path of the orbit.
    // Calculated using Kepler's equations.
    // Coordinates are relative
    public required Ellipse Ellipse { get; init; }
    public required double Period { get; init; }
    public required double InitialTime { get; init; }
    public required double InitialTimeToPeriapsis { get; init; }
    public required double InitialTimeToApoapsis { get; init; }
    public required double InitialMeanAnomaly { get; init; }
    public required double MeanAngularMotion { get; init; }
    
    public SVector2 Apoapsis => Ellipse.RightTip;
    public SVector2 Periapsis => Ellipse.LeftTip;
    public double ApoapsisDistance => Ellipse.SemiMajorAxis + Ellipse.LinearEccentricity;
    public double PeriapsisDistance => Ellipse.SemiMajorAxis - Ellipse.LinearEccentricity;

    // Predict the orbit of a given object around a given body at a given time.
    public static SimulatedOrbit BuildOrbit(DynamicStellarObject orbitingObject, StellarBody orbitedBody, double time)
    {
        Ellipse ellipse = BuildEllipse(
            orbitingObject.RelativePosition,
            orbitingObject.RelativeVelocity,
            orbitedBody.GravitationalParameter
        );

        double period = Math.Tau * Math.Sqrt(ellipse.SemiMajorAxis * ellipse.SemiMajorAxis * ellipse.SemiMajorAxis / orbitedBody.GravitationalParameter);
        double meanAngularMotion = Math.Tau / period;

        SVector2 centerToCraftRelative = orbitingObject.RelativePosition.Rotated(ellipse.Rotation);
        bool beforePeriapsis = centerToCraftRelative.Y < 0;
        double eccentricAnomaly = Math.Acos(centerToCraftRelative.X / ellipse.SemiMajorAxis);

        double initialMeanAnomaly = eccentricAnomaly - ellipse.Eccentricity * Math.Sin(eccentricAnomaly);
        double initialTimeFromPeriapsis = initialMeanAnomaly / meanAngularMotion;

        double initialTimeToPeriapsis = beforePeriapsis ? initialTimeFromPeriapsis : period - initialTimeFromPeriapsis;
        double initialTimeToApoapsis = initialTimeToPeriapsis + period / 2;

        return new SimulatedOrbit
        {
            Ellipse = ellipse,
            Period = period,
            InitialTime = time,
            InitialTimeToPeriapsis = initialTimeToPeriapsis,
            InitialTimeToApoapsis = initialTimeToApoapsis,
            InitialMeanAnomaly = initialMeanAnomaly,
            MeanAngularMotion = meanAngularMotion
        };
    }

    // Build the orbital Ellipse using Kepler's equations.
    // https://en.wikipedia.org/wiki/Elliptic_orbit#From_Initial_Position_and_Velocity
    // r = Initial position relative to the center of mass.
    // v = Initial velocity relative to the center of mass.
    // u = Standard gravitational parameter (mass * gravitational constant).
    private static Ellipse BuildEllipse(SVector2 r, SVector2 v, double u)
    {
        // R = |r| = Initial distance from the center of mass.
        double R = r.Length();

        // a = Length of the semi-major axis.
        double a = u * R / (2 * u - R * v.Squared());

        // h = Specific angular momentum.
        double h = r.X * v.Y - r.Y * v.X; //SVector2.Cross(r, v);

        // e = Eccentricity vector.
        SVector2 e = new(
            r.X / R - h * v.Y / u,
            r.Y / R + h * v.X / u
        );

        // F2 = Empty focus.
        var F2 = e * 2 * a;
        // By the regular formulas this should be -2ae, not 2ae, but that gives the wrong result for some reason.
        // My best guess is that somehow I'm getting a negative eccentricity vector, but I can't see how.

        // Raw dump for debugging.
        //GD.Print($"\nOrbit Ellipse Parameters:");
        //GD.Print($"r {r}");
        //GD.Print($"v {v}");
        //GD.Print($"u {u}");
        //GD.Print($"R {R}");
        //GD.Print($"a {a}");
        //GD.Print($"h {h}");
        //GD.Print($"e {e}");
        //GD.Print($"F2 {F2}");

        return Ellipse.Build(SVector2.Zero, F2, a);
    }

    public List<List<SVector2>> GetPoints(double epsilon, BoundingBox bounds)
    {
        return Ellipse.GetPointsInBounds(epsilon, bounds);
    }

    public bool IsBeforePeriapsis(double time)
    {
        return TimeToPeriapsisAt(time) < Period / 2;
    }

    public bool IsBeforeApoapsis(double time)
    {
        return TimeToApoapsisAt(time) < Period / 2;
    }

    public double TimeToApoapsisAt(double time)
    {
        double elapsedTime = time - InitialTime;
        return Utilities.Modulus(InitialTimeToApoapsis - elapsedTime, Period);
    }

    public double TimeToPeriapsisAt(double time)
    {
        double elapsedTime = time - InitialTime;
        return Utilities.Modulus(InitialTimeToPeriapsis - elapsedTime, Period);
    }

    // Gives the position of the orbiting object at a given time.
    public SVector2 RelativePositionAtTime(double time)
    {
        return PositionFromEccentricAnomaly(EccentricAnomalyAtTime(time));
    }

    public Angle MeanAnomalyAtTime(double time)
    {
        double elapsedTime = time - InitialTime;
        return InitialMeanAnomaly + elapsedTime * MeanAngularMotion;
    }

    public Angle EccentricAnomalyAtTime(double time)
    {
        double meanAnomaly = MeanAnomalyAtTime(time);
        return NewtonSolve(meanAnomaly, meanAnomaly, EccentricFromMeanFunction, EccentricFromMeanDerivative);
    }

    private double EccentricFromMeanFunction(double eccentricAnomaly, double meanAnomaly)
    {
        return eccentricAnomaly - Ellipse.Eccentricity * Math.Sin(eccentricAnomaly) - meanAnomaly;
    }

    private double EccentricFromMeanDerivative(double eccentricAnomaly)
    {
        return 1 - Ellipse.Eccentricity * Math.Cos(eccentricAnomaly);
    }

    private double NewtonSolve(double estimate, double meanAnomaly, Func<double, double, double> function,
        Func<double, double> derivative)
    {
        for (int i = 0; i < 10; i++)
        {
            estimate = NewtonStep(estimate, meanAnomaly, function, derivative);
        }

        return estimate;
    }

    private double NewtonStep(double value, double meanAnomaly, Func<double, double, double> f, Func<double, double> df)
    {
        return value - f(value, meanAnomaly) / df(value);
    }

    public SVector2 PositionFromEccentricAnomaly(double eccentricAnomaly)
    {
        // https://en.wikipedia.org/wiki/Eccentric_anomaly
        SVector2 relativePosition = new(
            Ellipse.SemiMajorAxis * Math.Cos(eccentricAnomaly) - Ellipse.LinearEccentricity,
            Ellipse.SemiMinorAxis * Math.Sin(eccentricAnomaly)
        );

        return relativePosition.Rotated(Ellipse.Rotation + Math.PI);
    }

    public double TrueAnomalyAtTime(double time)
    {
        double M = MeanAnomalyAtTime(time);
        double e = Ellipse.Eccentricity;
        double e2 = e * e;
        double e3 = e2 * e;

        // Get the true anomaly from the mean anomaly using the series expansion.
        // All terms of order e^4 or higher are omitted. This may cause errors for orbits with high eccentricity.
        // https://en.wikipedia.org/wiki/True_anomaly#From_the_mean_anomaly
        double term1 = (2 * e - e3 / 4.0) * Math.Sin(M);
        double term2 = (5 * e2 / 4.0) * Math.Sin(2 * M);
        double term3 = (13 * e3 / 12) * Math.Sin(3 * M);

        return M + term1 - term2 + term3;
    }

    public SVector2 PositionFromTrueAnomaly(Angle trueAnomaly)
    {
        // Get the distance from the orbited body using the radius formula.
        // https://en.wikipedia.org/wiki/True_anomaly#Radius_from_true_anomaly
        double distance = Ellipse.SemiMajorAxis * (1 - Ellipse.Eccentricity * Ellipse.Eccentricity) /
                          (1 + Ellipse.Eccentricity * Math.Cos(trueAnomaly));

        SVector2 relativePosition = new(distance * Math.Cos(trueAnomaly), distance * Math.Sin(trueAnomaly));

        return relativePosition.Rotated(-Ellipse.Rotation);
    }

    public SVector2 PositionFromMeanAnomaly(Angle meanAnomaly)
    {
        double e = Ellipse.Eccentricity;
        double e2 = e * e;

        double distance = Ellipse.SemiMajorAxis * (1 - e2) / (1 + e * Math.Cos(meanAnomaly));

        SVector2 relativePosition = new(distance * Math.Cos(meanAnomaly), distance * Math.Sin(meanAnomaly));
        //if (meanAnomaly < 0)
        //{
        //    relativePosition.Y *= -1;
        //}

        return relativePosition.Rotated(-Ellipse.Rotation);
    }
}