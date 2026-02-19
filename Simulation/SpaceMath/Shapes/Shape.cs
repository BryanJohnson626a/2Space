using System.Collections.Generic;
using Godot;

namespace Space.Simulation.SpaceMath.Shapes;

using Game;

public interface IShape
{
    // The center of the shape.
    public SVector2 Center { get; }
    
    // The radius of a circle that encloses the shape.
    public double Radius { get; }
    
    // False when the shape is somehow invalid and can't be drawn.
    public bool Valid  { get; init; }

    // Get the points that make up the shape.
    // epsilon is the maximum distance (in meters) that the polygonized shape can deviate from its true shape.
    // When the points are meant to be rendered, epsilon should usually be around 1 pixel in screen space.
    // For shapes without curves, this value is usually ignored.
    public List<SVector2> GetPoints(double epsilon);

    public bool Contains(SVector2 point);

    public bool Contains(SVector2 point, double radius);
}