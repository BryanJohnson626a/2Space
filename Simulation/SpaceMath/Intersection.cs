using System;
using System.Collections.Generic;

namespace Space.Simulation.SpaceMath;

using Shapes;

public static class Intersection
{
    // Returns the intersection points of a line and a circle.
    // Will return a list with 0, 1, or 2 points.
    // Based on: https://mathworld.wolfram.com/Circle-LineIntersection.html
    public static List<SVector2> IntersectionPoints(Circle circle, Line line)
    {
        // Two points on the line, A, and B, relative to the circle's center.
        SVector2 A = line.Center - circle.Center;
        SVector2 B = A + line.Direction - circle.Center;
        double r = circle.Radius;

        // D = A x B
        double D = SVector2.Cross(A, B);

        // Discriminant = r^2 * dr^2 - D^2
        // Since the direction vector is normalized, dr^2 is always 1.
        double discriminant = r * r - SVector2.Dot(B, B);

        List<SVector2> intersections = new();

        // If the discriminant is not negative, the line intersects the circle at least once.
        if (discriminant >= 0)
        {
            double dx = line.Direction.X;
            double dy = line.Direction.Y;


            double x = D * dy + Math.Sign(dy) * dx * Math.Sqrt(discriminant);
            double y = -D * dx + Math.Abs(dy) * Math.Sqrt(discriminant);

            intersections.Add(new SVector2(x, y));

            // If the discriminant is positive and not zero, the line intersects the circle twice.
            if (discriminant > 0)
            {
                double x2 = D * dy - Math.Sign(dy) * dx * Math.Sqrt(discriminant);
                double y2 = -D * dx - Math.Abs(dy) * Math.Sqrt(discriminant);
                intersections.Add(new SVector2(x2, y2));
            }
        }

        return intersections;
    }

    public static List<SVector2> IntersectionPoints(Circle circle, LineSegment lineSegment)
    {
        // Quit early if the line is too far from the circle to possibly intersect.
        double distance = (circle.Center - lineSegment.Center).Length();
        if (distance > circle.Radius + lineSegment.Length / 2)
        {
            return null;
        }

        var intersections = IntersectionPoints(circle, lineSegment.InfiniteLine());

        // TODO: Remove points outside of segment.
        throw new NotImplementedException();

        //return intersections;
    }

    public static List<SVector2> IntersectionPoints(Polygon polygon, Circle circle)
    {
        throw new NotImplementedException();
        // Need to refactor for polygon instead of rect.
        // Should just mean iterating through the segments instead of the static 4.
        
        //List<SVector2> intersectionPoints = new();
        //List<SVector2> intersectionAB = IntersectionPoints(circle, new LineSegment(polygon.Vertices[0], polygon.Vertices[1]));
        //List<SVector2> intersectionBC = IntersectionPoints(circle, new LineSegment(polygon.Vertices[1], polygon.Vertices[2]));
        //List<SVector2> intersectionCD = IntersectionPoints(circle, new LineSegment(polygon.Vertices[2], polygon.Vertices[3]));
        //List<SVector2> intersectionDA = IntersectionPoints(circle, new LineSegment(polygon.Vertices[3], polygon.Vertices[0]));
        //// No intersections.
        //if (intersectionAB == null && intersectionBC == null && intersectionCD == null && intersectionDA == null)
        //{
        //    return null;
        //}
        //intersectionPoints.AddRange(intersectionAB);
        //intersectionPoints.AddRange(intersectionBC);
        //intersectionPoints.AddRange(intersectionCD);
        //intersectionPoints.AddRange(intersectionDA);
        //return intersectionPoints;
    }
}