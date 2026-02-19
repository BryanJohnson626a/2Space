using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Space.Debug;

using Game;
using Simulation.SpaceMath.Shapes;

// A simple debug canvas that draws shapes and points.
public partial class Draw : Node2D
{
    // Used to control how precisely shapes with curves are approximated for GetScreenPoints.
    // Shapes will be at most this many pixels off from their true shape.
    const float ScreenEpsilon = 1;

    public readonly struct DrawInfo(Vector2[] points, Color color, bool fill)
    {
        public readonly Vector2[] Points = points;
        public readonly Color Color = color;
        public readonly bool Fill = fill;
    }

    private readonly List<DrawInfo> drawQueue = new();

    public override void _Process(double delta)
    {
        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach (var draw in drawQueue)
        {
            if (draw.Fill)
            {
                DrawColoredPolygon(draw.Points, draw.Color);
            }
            else
            {
                DrawPolyline(draw.Points, draw.Color, 3, true);
            }
        }

        drawQueue.Clear();
    }

    public void AddDraw(DrawInfo info)
    {
        drawQueue.Add(info);
    }

    public void AddShape(IShape shape, Camera camera, Color color, bool fill)
    {
        if (shape.Valid && camera.IsInCamera(shape.Center, shape.Radius))
        {
            var spaceEpsilon = camera.CameraDistanceToSpace(ScreenEpsilon);
            var points = shape.GetPoints(spaceEpsilon);
            var screenPoints = camera.SpacePositionsToCamera(points);
            AddDraw(new DrawInfo(screenPoints, color, fill));
        }
    }
}