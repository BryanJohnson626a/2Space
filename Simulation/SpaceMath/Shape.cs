using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath;

using Game;

public abstract class Shape
{
    public abstract SVector2 Center { get; set; }

    public abstract SVector2[] GetPoints(int resolution);

    // Used for debug draw.
    protected abstract Vector2[] GetDrawPoints(Camera camera, int resolution);
    public Color Color = Colors.White;
    protected abstract double drawRadius { get; }
    protected abstract int drawResolution { get; }
    protected abstract bool drawFill { get; }

    public void Draw(CanvasItem canvas, Camera camera)
    {
        if (camera.IsInCamera(Center, drawRadius))
        {
            var points = GetDrawPoints(camera, drawResolution);
            if (drawFill)
            {
                if (points.Length < 3)
                {
                    throw new ArgumentException("A polygon must have at least 3 vertices.");
                }

                canvas.DrawColoredPolygon(points, Color);
            }
            else
            {
                canvas.DrawPolyline(points, Color, 2, true);
            }
        }
    }

    public abstract bool Contains(SVector2 point);

    public abstract bool Contains(SVector2 point, double radius);

    public static List<SVector2> Intersection(Polygon polygon, Circle circle)
    {
        throw new NotImplementedException();
        // Need to refactor for polygon instead of rect.

        List<SVector2> intersectionPoints = new();

        List<SVector2> intersectionAB =
            Intersection(new LineSegment(polygon.Vertices[0], polygon.Vertices[1]), circle);
        List<SVector2> intersectionBC =
            Intersection(new LineSegment(polygon.Vertices[1], polygon.Vertices[2]), circle);
        List<SVector2> intersectionCD =
            Intersection(new LineSegment(polygon.Vertices[2], polygon.Vertices[3]), circle);
        List<SVector2> intersectionDA =
            Intersection(new LineSegment(polygon.Vertices[3], polygon.Vertices[0]), circle);

        // No intersections.
        if (intersectionAB == null && intersectionBC == null && intersectionCD == null && intersectionDA == null)
        {
            return null;
        }

        intersectionPoints.AddRange(intersectionAB);
        intersectionPoints.AddRange(intersectionBC);
        intersectionPoints.AddRange(intersectionCD);
        intersectionPoints.AddRange(intersectionDA);

        return intersectionPoints;
    }

    // Returns the intersection points of a line segment and a circle.
    // If there is no intersection, returns null.
    // Tangent is treated as no intersection.
    // Based on: https://mathworld.wolfram.com/Circle-LineIntersection.html
    public static List<SVector2> Intersection(LineSegment line, Circle circle)
    {
        // Shift so that the circle is at the origin.
        SVector2 point1 = line.End - circle.Center;
        SVector2 point2 = line.Start - circle.Center;
        double radius = circle.Radius;

        SVector2 lineRay = point2 - point1;
        double lineLengthSquare = lineRay.Squared();
        double lineLength = Math.Sqrt(lineLengthSquare);

        // Quit early if the line is too far from the circle to possibly intersect.
        double distance = (circle.Center - line.Center).Length();
        if (distance > radius + lineLength / 2)
        {
            return null;
        }

        double lineCrossProduct = SVector2.Cross(point1, point2);

        double discriminant = radius * radius * lineLengthSquare - lineCrossProduct * lineCrossProduct;

        // No intersection.
        if (discriminant <= 0)
        {
            return null;
        }

        // Tangent treated as no intersection.
        if (discriminant == 0)
        {
            return null;
        }

        double discriminantSqrt = Math.Sqrt(discriminant);
        double signY = lineRay.Y < 0 ? -1 : 1;

        // Intersection.
        double xPart1 = lineCrossProduct * lineRay.Y;
        double xPart2 = signY * lineRay.X * discriminantSqrt;
        double yPart1 = -lineCrossProduct * lineRay.X;
        double yPart2 = Math.Abs(lineRay.Y) * discriminantSqrt;

        double x1 = (xPart1 + xPart2) / lineLengthSquare;
        double y1 = (yPart1 + yPart2) / lineLengthSquare;

        double x2 = (xPart1 - xPart2) / lineLengthSquare;
        double y2 = (yPart1 - yPart2) / lineLengthSquare;


        double xLeft = Math.Min(point1.X, point2.X);
        double xRight = Math.Max(point1.X, point2.X);
        double yBottom = Math.Min(point1.Y, point2.Y);
        double yTop = Math.Max(point1.Y, point2.Y);

        List<SVector2> intersectionPoints = new();

        if (x1 >= xLeft && x1 <= xRight && y1 >= yBottom && y1 <= yTop)
        {
            // Shift back to original position.
            intersectionPoints.Add(new SVector2(x1, y1) + circle.Center);
        }

        if (x2 >= xLeft && x2 <= xRight && y2 >= yBottom && y2 <= yTop)
        {
            // Shift back to original position.
            intersectionPoints.Add(new SVector2(x2, y2) + circle.Center);
        }

        // Intersection points are not on the line segment.
        if (intersectionPoints.Count == 0)
        {
            return null;
        }

        return intersectionPoints;
    }
}

public class Dot : Shape
{
    public override SVector2 Center { get; set; }
    public float ScreenSize;
    protected override double drawRadius => 0;
    protected override int drawResolution => 8;
    protected override bool drawFill => true;

    public Dot(float size, Color color = default, SVector2 center = default)
    {
        ScreenSize = size;
        Center = center;
        Color = color;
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
        if (resolution <= 0)
        {
            throw new ArgumentException("Number of segments must be positive.");
        }

        if (resolution > 1000)
        {
            throw new ArgumentException("Too many segments.");
        }

        Vector2 worldCenter = camera.SpacePositionToCamera(Center);
        float worldRadius = ScreenSize;
        Vector2 upVector = Vector2.Up * worldRadius;
        Vector2[] circlePoints = new Vector2[resolution + 1];
        for (int i = 0; i < resolution; ++i)
        {
            circlePoints[i] = worldCenter + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        circlePoints[resolution] = circlePoints[0];

        return circlePoints;
    }
}

public class Circle : Shape
{
    public sealed override SVector2 Center { get; set; }
    public double Radius;
    protected override double drawRadius => Radius;
    protected override int drawResolution => 100;
    protected override bool drawFill => false;

    public Circle(SVector2 center, double radius)
    {
        Center = center;
        Radius = radius;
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
        SVector2 upVector = SVector2.Up * Radius;
        SVector2[] circlePoints = new SVector2[resolution + 1];
        for (int i = 0; i <= resolution; ++i)
        {
            circlePoints[i] = Center + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        return circlePoints;
    }

    protected override Vector2[] GetDrawPoints(Camera camera, int resolution = 0)
    {
        Vector2 worldCenter = camera.SpacePositionToCamera(Center);
        float worldRadius = camera.SpaceDistanceToCamera(Radius);
        Vector2 upVector = Vector2.Up * worldRadius;
        Vector2[] circlePoints = new Vector2[resolution + 1];
        for (int i = 0; i <= resolution; ++i)
        {
            circlePoints[i] = worldCenter + upVector.Rotated((float)i * 2 * Single.Pi / resolution);
        }

        return circlePoints;
    }
}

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
    public SVector2 TopRight => new (Position.X + Size.X, Position.Y);
    public SVector2 BottomLeft => new (Position.X , Position.Y + Size.Y);

    protected override bool drawFill => false;

    protected override double drawRadius => Size.Length();

    protected override int drawResolution => 4;

    public BoundingBox(SVector2 position, SVector2 size)
    {
        Position = position;
        Size = size;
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
}

public class Polygon : Shape
{
    public SVector2[] Vertices;
    protected override double drawRadius => furthestPoint;
    protected override int drawResolution => Vertices.Length;
    protected override bool drawFill => false;

    private double furthestPoint;

    public override SVector2 Center
    {
        get => Centroid();
        set => Shift(value - Center);
    }

    public Polygon(SVector2[] vertices)
    {
        if (vertices.Length < 3)
        {
            throw new ArgumentException("A polygon must have at least 3 vertices.");
        }

        Vertices = vertices;

        furthestPoint = 0;
        foreach (SVector2 vertex in Vertices)
        {
            double distanceFromCenter = (vertex - Center).Length();
            if (distanceFromCenter > furthestPoint)
            {
                furthestPoint = distanceFromCenter;
            }
        }
    }

    public SVector2 Centroid()
    {
        throw new NotImplementedException();
    }

    public void Shift(SVector2 shift)
    {
        for (int i = 0; i < Vertices.Length; i++)
        {
            Vertices[i] += shift;
        }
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
        Vector2[] points = new Vector2[Vertices.Length + 1];
        for (int i = 0; i < Vertices.Length; i++)
        {
            points[i] = camera.SpacePositionToCamera(Vertices[i]);
        }

        points[^1] = camera.SpacePositionToCamera(Vertices[0]);
        return points;
    }
}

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
        SVector2[] points = new SVector2[resolution + 1];
        for (int i = 0; i <= resolution; i++)
        {
            double t = i * Math.Tau / resolution;

            SVector2 point = new(SemiMajorAxis * Math.Cos(t), SemiMinorAxis * Math.Sin(t));

            points[i] = point.Rotated(Rotation) + Center;
        }

        return points;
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