using Godot;
using System;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;

public partial class Planet : Node2D
{
    public StellarBody StellarObject { get; private set; }
    public Line2D PlanetSurface { get; private set; }
    public Line2D SphereOfInfluence { get; private set; }

    private Circle surfaceCircle;
    private Circle influenceCircle;

    private Color color = Colors.White;

    public void Initialize(StellarBody stellarObject)
    {
        if (StellarObject != null)
        {
            throw new Exception("Planet already initialized!");
        }

        StellarObject = stellarObject;
        Name = stellarObject.Name;

        PlanetSurface = GetNode<Line2D>("PlanetSurface");
        ArgumentNullException.ThrowIfNull(PlanetSurface);
        SphereOfInfluence = GetNode<Line2D>("SphereOfInfluence");
        ArgumentNullException.ThrowIfNull(SphereOfInfluence);

        surfaceCircle = new Circle(SVector2.Zero, StellarObject.SurfaceRadius);

        surfaceCircle.Color = color;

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
        var spacePoints = surfaceCircle.GetPoints(100);
        var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
        PlanetSurface.Points = screenPoints;
        PlanetSurface.QueueRedraw();
    }

    private void UpdateSphereOfInfluence(Camera camera)
    {
        if (influenceCircle != null)
        {
            var spacePoints = influenceCircle.GetPoints(100);
            var screenPoints = camera.SpaceVectorsToCamera(spacePoints);
            SphereOfInfluence.Points = screenPoints;
            PlanetSurface.QueueRedraw();
        }
    }
}