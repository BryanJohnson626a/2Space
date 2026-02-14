using Godot;
using System;
using System.Collections.Generic;

namespace Space.Debug;

public partial class Draw : Node2D
{
    public readonly struct DrawInfo(Vector2[] points, Color color, bool fill)
    {
        public readonly Vector2[] Points = points;
        public readonly Color Color = color;
        public readonly bool Fill = fill;
    }
    
    public static Draw Instance;

    private List<DrawInfo> drawQueue = new();

    public Draw() : base()
    {
        if (Instance != null)
        {
            throw new Exception("DebugDrawCanvas already created!");
        }

        Instance = this;
    }

    public override void _Process(double delta)
    {
        // Place the debug draw at the top-left of the screen (screen coordinates 0,0).
        Position = GetViewport().GetVisibleRect().Size * -0.5f;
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
                DrawPolyline(draw.Points, draw.Color, 5, true);
            }
        }
        drawQueue.Clear();
    }

    public static void AddDraw(DrawInfo info)
    {
        Instance.drawQueue.Add(info);
        Instance.QueueRedraw();
    }

    public static void AddDraw(Vector2[] points, Color color, bool fill = false)
    {
        AddDraw(new DrawInfo(points, color, fill));
    }
}
