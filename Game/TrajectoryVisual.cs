using System;
using System.Collections.Generic;
using Godot;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;

public partial class TrajectoryVisual : Node2D
{
    public SimulatedOrbit Orbit;
    //private SimulatedTrajectory trajectory;
    //private DynamicStellarObject simulatedObject;

    private StellarObject referenceFrame;
    private Line2D orbitPath;
    private Sprite2D periapsis;
    private Sprite2D apoapsis;

    public override void _Ready()
    {
        orbitPath = GetNode<Line2D>("OrbitPath");
        ArgumentNullException.ThrowIfNull(orbitPath);
    }

    public void Initialize(DynamicStellarObject state, double time)
    {
        Orbit = new SimulatedOrbit();
        //trajectory = new SimulatedTrajectory();
        UpdateConditions(state, time);
    }

    // Call when the initial state of the dynamic object changes, such as when thrust forces are applied.
    public void UpdateConditions(DynamicStellarObject newState, double time)
    {
        referenceFrame = newState.NearestBody;
        Orbit.Initialize(newState, newState.NearestBody, time);
        //trajectory.Initialize(newState);
    }
    
    // Update the object for drawing on the next frame.
    public void Update(Camera camera)
    {
        //periapsis.Position = camera.SpaceToCamera(orbit.Periapsis);
        //apoapsis.Position = camera.SpaceToCamera(orbit.Apoapsis);
        SVector2[] points = Orbit.GetPoints();
        Vector2[] screenPoints = camera.SpaceVectorsToCamera(points);
        orbitPath.SetPoints(screenPoints);
        orbitPath.QueueRedraw();

        QueueRedraw();
    }
}
