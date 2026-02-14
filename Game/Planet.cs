using Godot;
using System;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;
using Simulation.SpaceMath.Shapes;

public partial class Planet : Node2D
{
    public StellarBody StellarObject { get; private set; }
    public Polygon2D PlanetSurface { get; private set; }
    public Line2D SphereOfInfluence { get; private set; }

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

        PlanetSurface = GetNode<Polygon2D>("PlanetSurface");
        ArgumentNullException.ThrowIfNull(PlanetSurface);
        SphereOfInfluence = GetNode<Line2D>("SphereOfInfluence");
        ArgumentNullException.ThrowIfNull(SphereOfInfluence);

        surfaceCircle = new Circle(SVector2.Zero, StellarObject.SurfaceRadius);

        if (Double.IsFinite(StellarObject.InfluenceRadius))
        {
            influenceCircle = new Circle(SVector2.Zero, StellarObject.InfluenceRadius);

            influenceCircle.Color = surfaceCircle.Color * 0.7f;
        }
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
        var spacePoints = surfaceCircle.GetPointsEpsilon(camera.CameraDistanceToSpace(1));
        var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
        PlanetSurface.SetPolygon(screenPoints);
    }

    private void UpdateSphereOfInfluence(Camera camera)
    {
        if (influenceCircle != null)
        {
            var spacePoints = influenceCircle.GetPoints(100);
            var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
            SphereOfInfluence.SetPoints(screenPoints);
        }
    }
}