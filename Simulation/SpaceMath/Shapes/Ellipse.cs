using System;
using System.Collections.Generic;

namespace Space.Simulation.SpaceMath.Shapes;

public readonly struct Ellipse : IShape
{
    public required SVector2 Center { get; init; }
    public double Radius => MajorAxis;
    public required bool Valid { get; init; }

    public required double SemiMajorAxis { get; init; }
    public required double SemiMinorAxis { get; init; }
    public required Angle Rotation { get; init; }

    // The distance from the center to the furthest point on the Ellipse.
    public double MajorAxis => SemiMajorAxis * 2;
    
    // The distance from the center to the closest point on the Ellipse.
    public double MinorAxis => SemiMinorAxis * 2;
    
    // Describes how elongated the Ellipse is.
    // Value is between 0 (circle) and 1 (parabola).
    public double Eccentricity => Math.Sqrt(1 - (SemiMinorAxis / SemiMajorAxis) * (SemiMinorAxis / SemiMajorAxis));
    // Linear eccentricity is the distance from the center of the Ellipse to either focus point.
    public double LinearEccentricity => double.Sqrt(SemiMajorAxis * SemiMajorAxis - SemiMinorAxis * SemiMinorAxis);
    public SVector2 LeftTip => Center + new SVector2(-SemiMajorAxis, 0).Rotated(Rotation - Math.PI / 2);
    public SVector2 RightTip => Center + new SVector2(SemiMajorAxis, 0).Rotated(Rotation - Math.PI / 2);
    public SVector2 LeftFocus => Center + new SVector2(-LinearEccentricity, 0).Rotated(Rotation - Math.PI / 2);
    public SVector2 RightFocus => Center + new SVector2(LinearEccentricity, 0).Rotated(Rotation - Math.PI / 2);
    
    


    public static Ellipse Build(SVector2 focus1, SVector2 focus2, double semiMajorAxis)
    {
        var a = semiMajorAxis;
        var b = Math.Sqrt(a * a * 4 - (focus1 - focus2).Squared()) / 2;
        var t = Math.Atan2(focus2.Y - focus1.Y, focus2.X - focus1.X);
        
        Ellipse e = new()
        {
            Center = (focus1 + focus2) * 0.5,
            SemiMajorAxis = semiMajorAxis,
            SemiMinorAxis = b,
            Rotation = t,
            Valid = Double.IsFinite(b)
        };

        if (e is { Valid: true, Eccentricity: >= 1 or < 0 })
        {
            throw new Exception("Unexpected invalid Ellipse.");
        }

        // Raw dump for debugging.
        //GD.Print($"\nEllipse Parameters:");
        //GD.Print($"focus1 {focus1}");
        //GD.Print($"focus2 {focus2}");
        //GD.Print($"Center {Center}");
        //GD.Print($"SemiMajorAxis {SemiMajorAxis}");
        //GD.Print($"SemiMinorAxis {SemiMinorAxis}");
        //GD.Print($"LinearEccentricity {LinearEccentricity}");
        //GD.Print($"Rotation {Rotation}");
        
        return e;
    }

    public List<SVector2> GetPoints(double epsilon)
    {
        if (!Valid)
        {
            return null;
        }

        // Square the epsilon so it can be compared to distance squared instead of length.
        double epsilon2 = epsilon * epsilon;

        // Add coarse points.
        const int coarsePointCount = 4;
        double startTheta = 0;
        double endTheta = Math.Tau / coarsePointCount;

        SVector2 startPoint = PointAtTheta(startTheta);
        SVector2 endPoint = PointAtTheta(endTheta);

        List<SVector2> points = new();
        points.Add(startPoint);

        for (int i = 0; i <= coarsePointCount; i++)
        {
            SplitArc(ref points, startTheta, endTheta, startPoint, endPoint, epsilon2);

            // Move to the next arc.
            startTheta = endTheta;
            endTheta += Math.Tau / coarsePointCount;
            startPoint = endPoint;
            endPoint = PointAtTheta(endTheta);
        }

        return points;
    }

    public bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    private void SplitArc(ref List<SVector2> points, double startTheta, double endTheta, SVector2 startPoint,
        SVector2 endPoint, double epsilon2)
    {
        // Get the midpoint on the Ellipse curve.
        double midTheta = (startTheta + endTheta) / 2.0;
        SVector2 midPoint = PointAtTheta(midTheta);

        // Get the error between the midpoint on the curve and the midpoint on a straight chord.
        // This effectively measures how much curve would be lost without this point.
        SVector2 midChord = (startPoint + endPoint) / 2.0;
        double error2 = (midPoint - midChord).Squared();

        // If the error is too high, split the arcs before and after adding this point.
        if (error2 > epsilon2)
        {
            SplitArc(ref points, startTheta, midTheta, startPoint, midPoint, epsilon2);
            SplitArc(ref points, midTheta, endTheta, midPoint, endPoint, epsilon2);
        }
        else
        {
            points.Add(midPoint);
            points.Add(endPoint);
        }
    }

    public List<List<SVector2>> GetPointsInBounds(double epsilon, BoundingBox bounds)
    {
        if (!Valid)
        {
            return null;
        }

        // Square the epsilon so it can be compared to distance squared instead of length.
        double epsilon2 = epsilon * epsilon;

        // Add coarse points.
        const int coarsePointCount = 4;
        List<SVector2> coarsePoints = new();
        for (int i = 0; i <= coarsePointCount; i++)
        {
            double theta = i * Math.Tau / coarsePointCount;
            coarsePoints.Add(PointAtTheta(theta));
        }

        List<List<SVector2>> arcs = new();
        double endTheta = 0;

        for (int i = 1; i <= coarsePointCount; i++)
        {
            double startTheta = endTheta;
            endTheta = i * Math.Tau / coarsePointCount;

            List<SVector2> arcPoints = new();
            SplitArc(ref arcPoints, startTheta, endTheta, coarsePoints[i - 1], coarsePoints[i], epsilon2, bounds);

            arcs.Add(arcPoints);
        }

        return arcs;
    }

    private void SplitArc(ref List<SVector2> points, double startTheta, double endTheta, SVector2 startPoint,
        SVector2 endPoint, double epsilon2, BoundingBox bounds)
    {
        // If this part of the line is fully outside of the bounding box, there's no need to continue.
        //if (bounds.CantIntersect(startPoint, endPoint))
        //{
        //    return;
        //}

        // Get the midpoint on the Ellipse curve.
        double midTheta = (startTheta + endTheta) / 2.0;
        SVector2 midPoint = PointAtTheta(midTheta);

        // Get the error between the midpoint on the curve and the midpoint on a straight chord.
        // This effectively measures how much curve would be lost without this point.
        SVector2 midChord = (startPoint + endPoint) / 2.0;
        double error2 = (midPoint - midChord).Squared();

        // If the error is too high, split the arcs before and after adding this point.
        if (error2 > epsilon2)
        {
            if (bounds.CanIntersect(startPoint, midPoint, error2))
            {
                SplitArc(ref points, startTheta, midTheta, startPoint, midPoint, epsilon2, bounds);
            }

            if (bounds.CanIntersect(midPoint, endPoint, error2))
            {
                SplitArc(ref points, midTheta, endTheta, midPoint, endPoint, epsilon2, bounds);
            }
        }
        else
        {
            if (points.Count == 0)
            {
                points.Add(startPoint);
            }

            points.Add(midPoint);
            points.Add(endPoint);
        }
    }

    private SVector2 PointAtTheta(double theta)
    {
        SVector2 point = new(SemiMajorAxis * Math.Cos(theta), SemiMinorAxis * Math.Sin(theta));
        return point.Rotated(Rotation) + Center;
    }
}