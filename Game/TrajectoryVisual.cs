using System;
using System.Collections.Generic;
using Godot;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;
using Simulation.SpaceMath.Shapes;

public partial class TrajectoryVisual : Node2D
{
    [Export] public float OrbitLineWidth = 3;
    [Export] public Color OrbitLineColor = Colors.Aqua;

    public SimulatedOrbit Orbit;
    private PatchedConics testConic;
    //private SimulatedTrajectory trajectory;
    //private DynamicStellarObject simulatedObject;

    private StellarObject referenceFrame;
    private Sprite2D periapsis;
    private Sprite2D apoapsis;
    private List<Line2D> orbitArcs = new();

    public override void _Ready()
    {
    }

    public void Initialize(DynamicStellarObject state, double time)
    {
        UpdateConditions(state, time);
    }

    // Call when the initial state of the dynamic object changes, such as when thrust forces are applied.
    public void UpdateConditions(DynamicStellarObject newState, double time)
    {
        referenceFrame = newState.NearestBody;
        Orbit = SimulatedOrbit.BuildOrbit(newState, newState.NearestBody, time);
        testConic = new PatchedConics(newState, time);
    }

    // Update the object for drawing on the next frame.
    public void Update(Camera camera)
    {
        //periapsis.Position = camera.SpaceToCamera(orbit.Periapsis);
        //apoapsis.Position = camera.SpaceToCamera(orbit.Apoapsis);

        BoundingBox relativeBounds = camera.SpaceBounds with { Position = camera.SpaceBounds.Position - referenceFrame.AbsolutePosition };

        var arcs = Orbit.GetPoints(camera.CameraDistanceToSpace(1), relativeBounds);

        if (arcs != null)
        {
            while (arcs.Count > orbitArcs.Count)
            {
                Line2D newArcLine = new Line2D();
                newArcLine.Width = OrbitLineWidth;
                newArcLine.DefaultColor = OrbitLineColor;
                orbitArcs.Add(newArcLine);
                AddChild(newArcLine);
            }

            for (int i = 0; i < arcs.Count; i++)
            {
                if (arcs[i].Count > 1)
                {
                    Vector2[] screenPoints = camera.SpaceVectorsToCamera(arcs[i]);
                    orbitArcs[i].SetPoints(screenPoints);
                    orbitArcs[i].SetVisible(true);
                }
                else
                {
                    orbitArcs[i].SetVisible(false);
                }
            }

            for (int i = arcs.Count; i < orbitArcs.Count; i++)
            {
                orbitArcs[i].SetVisible(false);
            }
        }
        else
        {
            foreach (Line2D arc in orbitArcs)
            {
                arc.SetVisible(false);
            }
        }
    }
}