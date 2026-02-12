using Godot;

namespace Space.Debug;

using Simulation;

public class CraftVisualizer
{
    public DynamicStellarObject craft { get; private set; }
    public Color CraftColor;
    public bool ShowVelocity = false;

    private int lineWidth = 1;


    public CraftVisualizer(DynamicStellarObject craft, Color color)
    {
        this.craft = craft;
        CraftColor = color;
    }

    public void Draw(CanvasItem canvas, Game.Camera camera)
    {
        if (camera.IsInCamera(craft.AbsolutePosition))
        {
            if (ShowVelocity)
            {
                var velocityLine = craft.AbsoluteVelocity * 100;
                var velocityPoints = velocityLine.GetDrawPoints(craft.AbsolutePosition, camera);
                canvas.DrawPolyline(velocityPoints, Colors.White, lineWidth, true);
            }
        }
    }
}