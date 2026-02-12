using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Godot;

namespace Space.Game;

using Simulation.SpaceMath;

public partial class Camera : Node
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
    public SVector2 AbsolutePosition => ReferencePosition + RelativePosition;

    // The offset from the reference frame.
    public SVector2 RelativePosition;

    // Distance to the edge of the screen in pixels.
    private Rect2 screenBounds => GetViewport().GetVisibleRect();
    
    private Vector2 screenCenter => screenBounds.Size / 2;

    // Distance to the edge of the screen in meters.
    private BoundingBox spaceBounds;

    public Vector2 panScreenDelta;
    public SVector2 panSpaceDelta;
    private float panSpeed = 10f;

    private double zoomSpeed = 1.1;

    public override void _Ready()
    {
        Update();
    }

    public override void _Process(double delta)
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

        Update();
    }

    private void ZoomToMouse(double delta)
    {
        if (RelativePosition != SVector2.Zero)
        {
            var screenPos = SpacePositionToCamera(AbsolutePosition);
            var mousePos = Input.Instance.CurrentState.MousePosition;
            var newScreenPos = mousePos - (mousePos - screenPos) / (float)delta;
            RelativePosition = CameraPointToSpace(newScreenPos) - ReferencePosition;
        }

        Zoom *= delta;
    }

    private void Update()
    {
        panSpaceDelta = CameraVectorToSpace(panScreenDelta);
        RelativePosition += panSpaceDelta;
        spaceBounds = CameraRectToSpace(screenBounds);
    }

    public bool IsInCamera(SVector2 position)
    {
        return spaceBounds.Contains(position);
    }

    public bool IsInCamera(SVector2 position, double radius)
    {
        return spaceBounds.Contains(position, radius);
    }

    public float SpaceDistanceToCamera(double spaceDistance)
    {
        return (float)(spaceDistance * Zoom);
    }

    public Vector2 SpacePositionToCamera(SVector2 spacePosition)
    {
        return (Vector2)((spacePosition - AbsolutePosition) * Zoom) + screenCenter;
    }

    public Vector2 SpaceVectorToCamera(SVector2 spaceVector)
    {
        return (Vector2)(spaceVector * Zoom);
    }

    public Vector2[] SpaceVectorsToCamera(SVector2[] spacePoints)
    {
        Vector2[] screenPoints = new Vector2[spacePoints.Length];
        for (int i = 0; i < spacePoints.Length; i++)
        {
            screenPoints[i] = SpaceVectorToCamera(spacePoints[i]);
        }

        return screenPoints;
    }

    public Rect2 SpaceRectToCamera(BoundingBox spaceRect)
    {
        return new Rect2(SpacePositionToCamera(spaceRect.Center), SpacePositionToCamera(spaceRect.Size));
    }

    public double CameraDistanceToSpace(float screenDistance)
    {
        return screenDistance / Zoom;
    }

    public SVector2 CameraPointToSpace(Vector2 screenPoint)
    {
        return (SVector2)(screenPoint - screenCenter) / Zoom + AbsolutePosition;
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

    public BoundingBox CameraRectToSpace(Rect2 screenRect)
    {
        return new BoundingBox(CameraPointToSpace(screenRect.Position), CameraPointToSpace(screenRect.Size));
    }
}