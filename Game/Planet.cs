using Godot;
using System;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;
using Simulation.SpaceMath.Shapes;

public partial class Planet : Node2D
{
    public StellarBody StellarObject { get; private set; }
    public Polygon2D PlanetSurfaceLine { get; private set; }
    public Line2D SphereOfInfluenceLine { get; private set; }

    private Circle surfaceCircle;
    private Circle influenceCircle;

    public void Initialize(StellarBody stellarObject)
    {
        if (StellarObject != null)
        {
            throw new Exception("Planet already initialized!");
        }

        StellarObject = stellarObject;
        Name = stellarObject.Name;

        PlanetSurfaceLine = GetNode<Polygon2D>("PlanetSurface");
        ArgumentNullException.ThrowIfNull(PlanetSurfaceLine);
        SphereOfInfluenceLine = GetNode<Line2D>("SphereOfInfluence");
        ArgumentNullException.ThrowIfNull(SphereOfInfluenceLine);

        surfaceCircle = Circle.Build(StellarObject.SurfaceRadius);

        influenceCircle = Circle.Build(StellarObject.InfluenceRadius);
    }

    public void Update(Camera camera)
    {
        UpdateTransform(camera);
        UpdateSurface(camera);
        UpdateSphereOfInfluence(camera);
        QueueRedraw();
    }

    private void UpdateTransform(Camera camera)
    {
        Position = camera.SpacePositionToCamera(StellarObject.AbsolutePosition);
        //Rotation = (float)StellarObject.AbsoluteRotation;
        //Scale = Vector2.One * (float)camera.Zoom;
    }

    private void UpdateSurface(Camera camera)
    {
        if (camera.IsInCamera(StellarObject.AbsolutePosition, StellarObject.SurfaceRadius))
        {
            var spacePoints = surfaceCircle.GetPoints(camera.CameraDistanceToSpace(1));
            var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
            PlanetSurfaceLine.SetPolygon(screenPoints);
            PlanetSurfaceLine.Show();
        }
        else
        {
            PlanetSurfaceLine.Hide();
        }
    }

    private void UpdateSphereOfInfluence(Camera camera)
    {
        if (influenceCircle.Valid)
        {
            var screenPixel = camera.CameraDistanceToSpace(1);
            var spacePoints = influenceCircle.GetPoints(screenPixel);
            var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
            SphereOfInfluenceLine.SetPoints(screenPoints);
        }
    }
}