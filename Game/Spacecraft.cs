using System;
using Godot;

namespace Space.Game;

using Simulation;
using Simulation.SpaceMath;

public partial class Spacecraft : RigidBody2D
{
    public TrajectoryVisual ShipTrajectory;
    
    public DynamicStellarObject shipState { get; private set; }

    private double engineThrust = 15;
    private double maneuveringThrust = 5;
    private double rotationThrust = 0.1;
    private double boostFactor = 10;

    private Polygon2D engineTrail;
    private Polygon2D thrusterLeftTrail;
    private Polygon2D thrusterRightTrail;
    private Polygon2D thrusterUpTrail;

    private bool updateOrbit;
    public override void _Ready()
    {
        base._Ready();

        engineTrail = GetNode<Polygon2D>("EngineTrail");
        ArgumentNullException.ThrowIfNull(engineTrail);
        thrusterLeftTrail = GetNode<Polygon2D>("ThrusterLeftTrail");
        ArgumentNullException.ThrowIfNull(thrusterLeftTrail);
        thrusterRightTrail = GetNode<Polygon2D>("ThrusterRightTrail");
        ArgumentNullException.ThrowIfNull(thrusterRightTrail);
        thrusterUpTrail = GetNode<Polygon2D>("ThrusterUpTrail");
        ArgumentNullException.ThrowIfNull(thrusterUpTrail);

        engineTrail.Visible = false;
        thrusterLeftTrail.Visible = false;
        thrusterRightTrail.Visible = false;
        thrusterUpTrail.Visible = false;
        
        ShipTrajectory =  GetNode<TrajectoryVisual>("ShipTrajectory");
        ArgumentNullException.ThrowIfNull(ShipTrajectory);

        GD.Print("Spacecraft Ready!");
    }

    public void Initialize(SimulationManager sim)
    {
        shipState = new(sim.SolarSystem);
        sim.AddDynamicObject(shipState);
        
        ShipTrajectory.Initialize(shipState, sim.SolarSystem.CurrentTime);
        
        GD.Print("Spacecraft Initialized!");
    }

    // Update the ship for drawing on the next frame.
    public void Update(Camera camera, double time)
    {
        UpdateThrust();
        UpdateTransform(camera);
        ShipTrajectory.Update(camera);
        ShipTrajectory.Position = camera.SpacePositionToCamera(shipState.NearestBody.AbsolutePosition);

        if (updateOrbit)
        {
            ShipTrajectory.UpdateConditions(shipState, time);
            updateOrbit = false;
        }
        
        QueueRedraw();
    }


    private void UpdateTransform(Camera camera)
    {
        Position = camera.SpacePositionToCamera(shipState.AbsolutePosition);
        Rotation = (float)shipState.AbsoluteRotation;
        //Scale = Vector2.One * (float)camera.Zoom;
    }

    private void UpdateThrust()
    {
        shipState.ForceVector = SVector2.Zero;

        // Engine
        if (Input.Instance.CurrentState.Up)
        {
            engineTrail.Visible = true;
            shipState.ForceVector += shipState.AbsoluteForward * engineThrust;
        }
        else
        {
            engineTrail.Visible = false;
        }

        // Left Thruster
        if (Input.Instance.CurrentState.Left)
        {
            thrusterLeftTrail.Visible = true;
            shipState.ForceVector +=
                shipState.AbsoluteForward.Rotated(-Math.PI / 2) * maneuveringThrust;
        }
        else
        {
            thrusterLeftTrail.Visible = false;
        }

        // Right Thruster
        if (Input.Instance.CurrentState.Right)
        {
            thrusterRightTrail.Visible = true;
            shipState.ForceVector +=
                shipState.AbsoluteForward.Rotated(Math.PI / 2) * maneuveringThrust;
        }
        else
        {
            thrusterRightTrail.Visible = false;
        }

        // Up Thruster
        if (Input.Instance.CurrentState.Down)
        {
            thrusterUpTrail.Visible = true;
            shipState.ForceVector += shipState.AbsoluteForward * -maneuveringThrust;
        }
        else
        {
            thrusterUpTrail.Visible = false;
        }

        // Rotation
        shipState.RotationForce = 0;
        if (Input.Instance.CurrentState.RotateClockwise)
        {
            shipState.RotationForce += rotationThrust;
        }

        if (Input.Instance.CurrentState.RotateCounterClockwise)
        {
            shipState.RotationForce -= rotationThrust;
        }

        if (Input.Instance.CurrentState.Shift)
        {
            shipState.ForceVector *= boostFactor;
            shipState.RotationForce *= boostFactor;
            thrusterLeftTrail.Scale = new Vector2(2, 2);
            thrusterRightTrail.Scale = new Vector2(2, 2);
            thrusterUpTrail.Scale = new Vector2(2, 2);
            engineTrail.Scale = new Vector2(2, 2);
        }
        else
        {
            thrusterLeftTrail.Scale = new Vector2(1, 1);
            thrusterRightTrail.Scale = new Vector2(1, 1);
            thrusterUpTrail.Scale = new Vector2(1, 1);
            engineTrail.Scale = new Vector2(1, 1);
        }

        // If thrust was applied, the orbit will need to be updated.
        updateOrbit = shipState.ForceVector != SVector2.Zero || updateOrbit;
    }

    public void PlaceInOrbit(StellarBody body, double distance, Angle rotation, double speed)
    {
        SVector2 relativePosition = new SVector2(distance, 0).Rotated(rotation);
        SVector2 relativeVelocity = new SVector2(0, speed).Rotated(rotation);

        shipState.SetRotation(rotation + Math.PI);
        shipState.SetVelocity(body.AbsoluteVelocity + relativeVelocity);
        shipState.SetPosition(body.AbsolutePosition + relativePosition);

        // Lots has changed, so the orbit will need to be updated.
        updateOrbit = true;
    }
}