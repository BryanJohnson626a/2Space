using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;


public class Ellipse : Shape
{
    public sealed override SVector2 Center { get; set; }
    public double SemiMajorAxis;
    public double SemiMinorAxis;
    public double MajorAxis => SemiMajorAxis * 2;
    public double MinorAxis => SemiMinorAxis * 2;
    public SVector2 LeftTip => Center + new SVector2(-SemiMajorAxis, 0).Rotated(Rotation - Math.PI / 2);
    public SVector2 RightTip => Center + new SVector2(SemiMajorAxis, 0).Rotated(Rotation - Math.PI / 2);
    public Angle Rotation;
    public double FocusDistance { get; private set; }

    protected override double drawRadius => MajorAxis;
    protected override int drawResolution => 100;
    protected override bool drawFill => false;

    public Ellipse(SVector2 focus1, SVector2 focus2, double semiMajorAxis)
    {
        Center = (focus1 + focus2) * 0.5;
        SemiMajorAxis = semiMajorAxis;

        SemiMinorAxis = Math.Sqrt(MajorAxis * MajorAxis - (focus1 - focus2).Squared()) / 2;
        FocusDistance = Math.Sqrt(MajorAxis * MajorAxis);

        Rotation = Math.Atan2(focus2.Y - focus1.Y, focus2.X - focus1.X);

        if (double.IsNaN(SemiMinorAxis))
        {
            GD.PrintErr("Ellipse could not be calculated.");
            Valid = false;
        }

        // Raw dump for debugging.
        //GD.Print($"\nEllipse Parameters:");
        //GD.Print($"focus1 {focus1}");
        //GD.Print($"focus2 {focus2}");
        //GD.Print($"Center {Center}");
        //GD.Print($"SemiMajorAxis {SemiMajorAxis}");
        //GD.Print($"SemiMinorAxis {SemiMinorAxis}");
        //GD.Print($"FocusDistance {FocusDistance}");
        //GD.Print($"Rotation {Rotation}");
    }

    public override SVector2[] GetPoints(int resolution)
    {
        if (!Valid)
        {
            return null;
        }

        SVector2[] points = new SVector2[resolution + 1];
        for (int i = 0; i <= resolution; i++)
        {
            double theta = i * Math.Tau / resolution;
            points[i] = PointAtTheta(theta);
        }

        return points;
    }

    public List<SVector2[]> GetPointsInBounds(double epsilon, BoundingBox bounds)
    {
        if (!Valid)
        {
            return null;
        }
        
        // Square the epsilon so it can be compared to distance squared instead of length.
        epsilon *= epsilon;

        // Add coarse points.
        const int coarsePointCount = 4;
        List<SVector2> coarsePoints = new();
        for (int i = 0; i <= coarsePointCount; i++)
        {
            double theta = i * Math.Tau / coarsePointCount;
            coarsePoints.Add(PointAtTheta(theta));
        }

        List<SVector2[]> arcs = new();
        double endTheta = 0;
        
        for (int i = 1; i <= coarsePointCount; i++)
        {
            double startTheta = endTheta;
            endTheta = i * Math.Tau / coarsePointCount;

            List<SVector2> arcPoints = new();
            SplitArc(ref arcPoints, startTheta, endTheta, coarsePoints[i - 1], coarsePoints[i], epsilon, bounds);
            
            arcs.Add(arcPoints.ToArray());
        }
        

        return arcs;
    }

    private void SplitArc(ref List<SVector2> points, double startTheta, double endTheta, SVector2 startPoint,
        SVector2 endPoint, double epsilon, BoundingBox bounds)
    {
        // If this part of the line is fully outside of the bounding box, there's no need to continue.
        //if (bounds.CantIntersect(startPoint, endPoint))
        //{
        //    return;
        //}
        
        // Get the midpoint on the ellipse curve.
        double midTheta = (startTheta + endTheta) / 2.0;
        SVector2 midPoint = PointAtTheta(midTheta);

        // Get the error between the midpoint on the curve and the midpoint on a straight chord.
        // This effectively measures how much curve would be lost without this point.
        SVector2 midChord = (startPoint + endPoint) / 2.0;
        double error = (midPoint - midChord).Squared();

        // If the error is too high, split the arcs before and after adding this point.
        if (error > epsilon)
        {
            if (bounds.CanIntersect(startPoint, midPoint, error))
            {
                SplitArc(ref points, startTheta, midTheta, startPoint, midPoint, epsilon, bounds);
            }
            if (bounds.CanIntersect(midPoint, endPoint, error))
            {
                SplitArc(ref points, midTheta, endTheta, midPoint, endPoint, epsilon, bounds);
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

    public override bool Contains(SVector2 point)
    {
        throw new NotImplementedException();
    }

    public override bool Contains(SVector2 point, double radius)
    {
        throw new NotImplementedException();
    }

    protected override Vector2[] GetDrawPoints(Camera camera, int resolution)
    {
        // TODO: Change to use GetPoints(), then just transform those to screen space.
        float worldSemiMajorAxis = camera.SpaceDistanceToCamera(SemiMajorAxis);
        float worldSemiMinorAxis = camera.SpaceDistanceToCamera(SemiMinorAxis);
        float rotationRadians = (float)Rotation;


        float ct = Mathf.Cos(rotationRadians);
        float st = Mathf.Sin(rotationRadians);

        Vector2[] points = new Vector2[resolution + 1];
        for (int i = 0; i <= resolution; i++)
        {
            float t = i * Mathf.Tau / resolution;
            float x = worldSemiMinorAxis * Mathf.Cos(t);
            float y = worldSemiMajorAxis * Mathf.Sin(t);

            // rotate (x, y) by rotationRadians
            float xr = x * ct - y * st;
            float yr = x * st + y * ct;

            points[i] = new Vector2(xr, yr);
        }

        return points;
    }
}