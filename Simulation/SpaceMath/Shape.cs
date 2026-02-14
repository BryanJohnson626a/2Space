using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath;

using Game;
using Shapes;

public abstract class Shape
{
    public abstract SVector2 Center { get; set; }

    public abstract SVector2[] GetPoints(int resolution);

    // False when the shape is somehow invalid and can't be drawn.
    public bool Valid = true;

    // Used for debug draw.
    protected abstract Vector2[] GetDrawPoints(Camera camera, int resolution);
    public Color Color = Colors.White;
    protected abstract double drawRadius { get; }
    protected abstract int drawResolution { get; }
    protected abstract bool drawFill { get; }

    public void Draw(Camera camera)
    {
        if (Valid && camera.IsInCamera(Center, drawRadius))
        {
            var p = GetDrawPoints(camera, drawResolution);
            Debug.Draw.AddDraw(p, Color, drawFill);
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