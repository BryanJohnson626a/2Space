using System;
using System.Collections.Generic;

namespace Space.Simulation;

using SpaceMath;
using SpaceMath.Shapes;

public class SimulatedOrbit
{
    // The ellipse that traces the path of the orbit.
    // Calculated using Kepler's equations.
    // Coordinates are relative
    private Ellipse OrbitEllipse;

    private double periodPart;
    public double Period { get; private set; }
    public double Eccentricity { get; private set; }
    public double PeriapsisAngle => OrbitEllipse.Rotation;

    // The position of the center of the orbital ellipse relative to the orbited body.
    //public SVector2 OrbitCenter;

    public SVector2 Apoapsis => OrbitEllipse.RightTip;
    public SVector2 Periapsis => OrbitEllipse.LeftTip;
    
    public int NumPoints { get; private set; }
    public int NumArcs  { get; private set; }

    private double initialTime;
    private double initialTimeToPeriapsis;
    private double initialTimeToApoapsis;
    private double initialMeanAnomaly;
    private double meanAngularMotion;

    public void Initialize(DynamicStellarObject orbitingObject, StellarBody orbitedBody, double time)
    {
        initialTime = time;

        OrbitEllipse = BuildEllipse(
            orbitingObject.RelativePosition,
            orbitingObject.RelativeVelocity,
            orbitedBody.GravitationalParameter
        );

        periodPart = Math.Sqrt(OrbitEllipse.SemiMajorAxis * OrbitEllipse.SemiMajorAxis * OrbitEllipse.SemiMajorAxis /
                               orbitedBody.GravitationalParameter);
        Period = Math.Tau * periodPart;
        meanAngularMotion = 1 / periodPart;

        double a = OrbitEllipse.SemiMinorAxis / OrbitEllipse.SemiMajorAxis;
        Eccentricity = Math.Sqrt(1 - a * a);

        SVector2 centerToCraftRelative = orbitingObject.RelativePosition.Rotated(PeriapsisAngle);
        bool beforePeriapsis = centerToCraftRelative.Y < 0;
        double eccentricAnomaly = Math.Acos(centerToCraftRelative.X / OrbitEllipse.SemiMajorAxis);

        initialMeanAnomaly = eccentricAnomaly - Eccentricity * Math.Sin(eccentricAnomaly);

        double initialTimeFromPeriapsis = initialMeanAnomaly / meanAngularMotion;

        initialTimeToPeriapsis = beforePeriapsis ? initialTimeFromPeriapsis : Period - initialTimeFromPeriapsis;
        initialTimeToApoapsis = initialTimeToPeriapsis + Period / 2;
    }

    // Build the orbital ellipse using Kepler's equations.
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

        return new(SVector2.Zero, F2, a);
    }

    public List<SVector2[]> GetPoints(double epsilon, BoundingBox bounds)
    {
        var arcs = OrbitEllipse.GetPointsInBounds(epsilon, bounds);

        NumArcs = arcs?.Count ?? 0;
        NumPoints = 0;
        foreach (var arc in arcs ?? [])
        {
            NumPoints += arc.Length;
        }
        
        return arcs;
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
        double elapsedTime = time - initialTime;
        return Utilities.Modulus(initialTimeToApoapsis - elapsedTime, Period);
    }

    public double TimeToPeriapsisAt(double time)
    {
        double elapsedTime = time - initialTime;
        return Utilities.Modulus(initialTimeToPeriapsis - elapsedTime, Period);
    }

    // Gives the position of the orbiting object at a given time.
    public SVector2 RelativePositionAtTime(double time)
    {
        return PositionFromEccentricAnomaly(EccentricAnomalyAtTime(time));
    }

    public Angle MeanAnomalyAtTime(double time)
    {
        double elapsedTime = time - initialTime;
        return initialMeanAnomaly + elapsedTime * meanAngularMotion;
    }

    public Angle EccentricAnomalyAtTime(double time)
    {
        double meanAnomaly = MeanAnomalyAtTime(time);
        return NewtonSolve(meanAnomaly, meanAnomaly, EccentricFromMeanFunction, EccentricFromMeanDerivative);
    }

    private double EccentricFromMeanFunction(double eccentricAnomaly, double meanAnomaly)
    {
        return eccentricAnomaly - Eccentricity * Math.Sin(eccentricAnomaly) - meanAnomaly;
    }

    private double EccentricFromMeanDerivative(double eccentricAnomaly)
    {
        return 1 - Eccentricity * Math.Cos(eccentricAnomaly);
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
            OrbitEllipse.SemiMajorAxis * Math.Cos(eccentricAnomaly) - OrbitEllipse.FocusDistance,
            OrbitEllipse.SemiMinorAxis * Math.Sin(eccentricAnomaly)
        );

        return relativePosition.Rotated(-PeriapsisAngle);
    }

    public double TrueAnomalyAtTime(double time)
    {
        double M = MeanAnomalyAtTime(time);
        double e = Eccentricity;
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
        double distance = OrbitEllipse.SemiMajorAxis * (1 - Eccentricity * Eccentricity) /
                          (1 + Eccentricity * Math.Cos(trueAnomaly));

        SVector2 relativePosition = new(distance * Math.Cos(trueAnomaly), distance * Math.Sin(trueAnomaly));

        return relativePosition.Rotated(-PeriapsisAngle);
    }

    public SVector2 PositionFromMeanAnomaly(Angle meanAnomaly)
    {
        double e = Eccentricity;
        double e2 = e * e;

        double distance = OrbitEllipse.SemiMajorAxis * (1 - e2) / (1 + e * Math.Cos(meanAnomaly));

        SVector2 relativePosition = new(distance * Math.Cos(meanAnomaly), distance * Math.Sin(meanAnomaly));
        //if (meanAnomaly < 0)
        //{
        //    relativePosition.Y *= -1;
        //}

        return relativePosition.Rotated(-PeriapsisAngle);
    }
}