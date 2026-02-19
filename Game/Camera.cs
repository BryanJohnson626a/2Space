using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Godot;

namespace Space.Game;

using Simulation.SpaceMath;
using Simulation.SpaceMath.Shapes;

public partial class Camera : Node2D
{
    // The object that defines the camera's current reference frame.
    // It will move with this object as it travels through space.
    public Simulation.StellarObject ReferenceFrame;

    // The current absolute position in space of the camera's reference frame.
    // This won't necessarily be where the camera is looking.
    public SVector2 ReferencePosition => ReferenceFrame?.AbsolutePosition ?? SVector2.Zero;

    // The current level of zoom.
    public double Zoom = 1;

    // The point in space that the camera is currently centered on.
    public SVector2 SpacePosition => ReferencePosition + RelativePosition;

    // The offset from the reference frame.
    public SVector2 RelativePosition;

    // Distance to the edge of the screen in pixels.
    public Rect2 ScreenBounds => GetViewport().GetVisibleRect();

    private Vector2 ScreenPosition => ScreenBounds.Size * 0.5f;

    // Distance to the edge of the screen in meters.
    public BoundingBox SpaceBounds => CameraRectToSpace(ScreenBounds);

    public Vector2 panScreenDelta;
    public SVector2 panSpaceDelta;
    private float panSpeed = 10f;

    private double zoomSpeed = 1.1;

    public Camera()
    {
        GD.Print("Camera constructor");
    }

    public override void _Ready()
    {
        UpdateTransform();
    }

    public override void _Process(double delta)
    {
        UpdateInput();
        UpdateTransform();
    }

    private void UpdateInput()
    {
        panScreenDelta = Vector2.Zero;

        if (Input.Instance.CurrentState.PanCamera)
        {
            panScreenDelta -= Input.Instance.CurrentState.MouseDelta;
        }

        if (Input.Instance.CurrentState.ZoomIn)
        {
            ZoomToMouse(zoomSpeed);
            //GD.Print(zoom);
        }

        if (Input.Instance.CurrentState.ZoomOut)
        {
            ZoomToMouse(1 / zoomSpeed);
            //GD.Print(zoom);
        }
    }

    private void UpdateTransform()
    {
        panSpaceDelta = CameraVectorToSpace(panScreenDelta);
        RelativePosition += panSpaceDelta;
    }

    private void ZoomToMouse(double delta)
    {
        if (RelativePosition != SVector2.Zero)
        {
            var screenPos = SpacePositionToCamera(SpacePosition);
            var mousePos = Input.Instance.CurrentState.MousePosition;
            var newScreenPos = mousePos - (mousePos - screenPos) / (float)delta;
            RelativePosition = CameraPositionToSpace(newScreenPos) - ReferencePosition;
        }

        Zoom *= delta;
    }

    public bool IsInCamera(Simulation.StellarBody body)
    {
        return IsInCamera(body.AbsolutePosition, body.InfluenceRadius);
    }

    public bool IsInCamera(SVector2 position)
    {
        return SpaceBounds.Contains(position);
    }

    public bool IsInCamera(SVector2 position, double radius)
    {
        return SpaceBounds.Contains(position, radius);
    }

    public float SpaceDistanceToCamera(double spaceDistance)
    {
        return (float)(spaceDistance * Zoom);
    }

    public Vector2 SpacePositionToCamera(SVector2 spacePosition)
    {
        var a = (SVector2)(spacePosition - SpacePosition);
        var b = a * Zoom;
        var c = (Vector2)b + ScreenPosition;
        return c;
        //return (Vector2)((spacePosition - SpacePosition) * Zoom) + ScreenPosition;
    }

    public Vector2 SpaceVectorToCamera(SVector2 spaceVector)
    {
        return (Vector2)(spaceVector * Zoom);
    }

    public Vector2[] SpaceVectorsToCamera(List<SVector2> spacePoints)
    {
        Vector2[] screenPoints = new Vector2[spacePoints.Count];
        for (int i = 0; i < spacePoints.Count; i++)
        {
            screenPoints[i] = SpaceVectorToCamera(spacePoints[i]);
        }

        return screenPoints;
    }

    public Rect2 SpaceRectToCamera(BoundingBox spaceRect)
    {
        return new Rect2(SpacePositionToCamera(spaceRect.Position), SpaceVectorToCamera(spaceRect.Size));
    }

    public double CameraDistanceToSpace(float screenDistance)
    {
        return screenDistance / Zoom;
    }

    public SVector2 CameraPositionToSpace(Vector2 screenPoint)
    {
        var a = (SVector2)(screenPoint - ScreenPosition);
        var b = a / Zoom;
        var c = b + SpacePosition;
        return c;
        //return (SVector2)(screenPoint - screenCenter) / Zoom + AbsolutePosition;
    }

    public SVector2 CameraVectorToSpace(Vector2 screenVector)
    {
        return (SVector2)screenVector / Zoom;
    }

    public List<SVector2> CameraVectorToSpace(Vector2[] points)
    {
        List<SVector2> spacePoints = new();
        foreach (Vector2 point in points)
        {
            spacePoints.Add(CameraVectorToSpace(point));
        }

        return spacePoints;
    }

    public Vector2[] SpacePositionsToCamera(List<SVector2> points)
    {
        Vector2[] screenPoints = new Vector2[points.Count];
        for (int i = 0; i < points.Count; i++)
        {
            screenPoints[i] = SpacePositionToCamera(points[i]);
        }

        return screenPoints;
    }

    public BoundingBox CameraRectToSpace(Rect2 screenRect)
    {
        return new BoundingBox(CameraPositionToSpace(screenRect.Position), CameraVectorToSpace(screenRect.Size));
    }
}