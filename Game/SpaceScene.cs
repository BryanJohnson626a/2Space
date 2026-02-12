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

    private PackedScene planetScene;
    private List<int> activePlanetIndices;
    private List<int> inactivePlanetIndices;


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
        inactivePlanetIndices = new();
        activePlanetIndices = new();
        planetScene = GD.Load<PackedScene>("res://Game/Planet.tscn");
        ArgumentNullException.ThrowIfNull(planetScene);

        int i = 0;
        foreach (var planet in sim.SolarSystem.Planets)
        {
            var p = planetScene.Instantiate<Planet>();
            p.Initialize(planet);
            Planets.Add(p);
            if (Camera.IsInCamera(p.StellarObject.AbsolutePositionAtTime(sim.SolarSystem.CurrentTime), p.StellarObject.SurfaceRadius))
            {
                activePlanetIndices.Add(i);
                GD.Print($"{Planets[i].Name} is active.");
                AddChild(p);
            }
            else
            {
                inactivePlanetIndices.Add(i);
                GD.Print($"{Planets[i].Name} is inactive.");
            }

            i++;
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

        List<int> inactiveNew = new();
        List<int> activeNew = new();
        foreach (int i in inactivePlanetIndices)
        {
            if (Camera.IsInCamera(Planets[i].StellarObject.AbsolutePositionAtTime(sim.SolarSystem.CurrentTime), Planets[i].StellarObject.SurfaceRadius))
            {
                activeNew.Add(i);
                GD.Print($"Activating {Planets[i].Name}");
                AddChild(Planets[i]);
            }
            else
            {
                inactiveNew.Add(i);
            }
        }

        foreach (int i in activePlanetIndices)
        {
            if (Camera.IsInCamera(Planets[i].StellarObject.AbsolutePositionAtTime(sim.SolarSystem.CurrentTime), Planets[i].StellarObject.SurfaceRadius))
            {
                activeNew.Add(i);
            }
            else
            {
                inactiveNew.Add(i);
                GD.Print($"Deactivating {Planets[i].Name}");
                RemoveChild(Planets[i]);
            }
        }

        activePlanetIndices = activeNew;
        inactivePlanetIndices = inactiveNew;

        foreach (int i in activePlanetIndices)
        {
            Planets[i].Update(Camera);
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