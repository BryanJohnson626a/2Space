using Godot;
using System;
using System.Collections.Generic;

namespace Space.Game;

using Simulation;

public partial class SpaceScene : CanvasLayer
{
    private static SpaceScene Instance { get; set; }
    public Camera Camera { get; private set; }
    public Spacecraft PlayerShip;
    public List<Planet> Planets;

    public SimulationManager sim { get; private set; }

    public int TimeWarpLevel { get; private set; } = 0;
    public readonly List<int> TimeWarpLevels = [1, 5, 10, 60, 600, 3600, 36000, 86400];


    public override void _EnterTree()
    {
        base._EnterTree();
        if (Instance != null)
        {
            throw new Exception("Space already exists!");
        }

        Instance = this;

        GD.Print("Space Created!");
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        Instance = null;
        GD.Print("Space Destroyed!");
    }

    public override void _Ready()
    {
        sim = new();

        // Initialize camera
        Camera = GetNode<Camera>("Camera");
        ArgumentNullException.ThrowIfNull(Camera);

        // 0.001 See surface from low orbit.
        // 0.0001 See orbit around the Moon.
        // 0.00002 See orbit around Earth.
        // 0.0000007 See Moon from Earth.
        Camera.Zoom = 0.00002;
        
        // Initialize simulation and solar system.
        sim.Initialize();
        StellarBody earth = sim.SolarSystem.GetBody("Earth");
        StellarBody moon = sim.SolarSystem.GetBody("Moon");

        Planets = new();
        var scene = GD.Load<PackedScene>("res://Game/Planet.tscn");
        foreach (var planet in sim.SolarSystem.Planets)
        {
            var p = scene.Instantiate<Planet>();
            p.Initialize(planet);
            AddChild(p);
            Planets.Add(p);
        }

        // Initialize player ship
        PlayerShip = GetNode<Spacecraft>("PlayerShip");
        ArgumentNullException.ThrowIfNull(PlayerShip);
        PlayerShip.Initialize(sim);

        PlayerShip.shipState.Mass = 1;

        // 4.62 = Moon transfer angle.
        // 6600000 = low earth orbit distance.
        // 7771 = low earth circular orbit speed. 10900 = moon transfer speed;
        PlayerShip.PlaceInOrbit(earth, 6600000, 4.62, 10900);

        // 2000000 = low moon orbit distance.
        // 1566 = low moon circular orbit speed.
        //PlayerShip.PlaceInOrbit(moon, 2000000, 0, 1566);

        Camera.ReferenceFrame = PlayerShip.shipState;

        GD.Print("Space Ready!");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        HandleInput();
        PlayerShip.Update(Camera, sim.SolarSystem.CurrentTime);
        foreach (var planet in Planets)
        {
            planet.Update(Camera);
        }
    }

    private void HandleInput()
    {
        if (Input.Instance.CurrentState.SpeedUpTime)
        {
            TimeWarpLevel++;
        }

        if (Input.Instance.CurrentState.SlowDownTime)
        {
            TimeWarpLevel--;
        }

        TimeWarpLevel = Math.Clamp(TimeWarpLevel, 0, TimeWarpLevels.Count - 1);
        sim.PhysicsSteps = TimeWarpLevels[TimeWarpLevel];
    }

    public override void _PhysicsProcess(double delta)
    {
        sim.ProcessPhysics();
    }
}