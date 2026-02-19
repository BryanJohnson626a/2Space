using System;
using System.Collections.Generic;
using System.Drawing;
using Godot;
using Space.Simulation.SpaceMath.Shapes;
using Color = Godot.Color;

namespace Space.Debug;

using Game;
using Simulation;
using Simulation.SpaceMath;

public partial class DebugUI : CanvasLayer
{
    private static DebugUI instance;

    public double TextRefreshRate = 1 / 12.0;

    private RichTextLabel debugText;

    private SpaceScene space;
    private SimulationManager Sim => space.sim;
    private SolarSystem SolarSystem => Sim.SolarSystem;
    private Spacecraft PlayerShipNode => space.PlayerShip;
    private DynamicStellarObject Ship => PlayerShipNode.shipState;

    private Draw debugDraw;

    private double textRefreshTimer;

    struct DebugDot
    {
        public StellarObject relativeTo;
        public SVector2 position;
        public float size;
        public Color color;
    }

    struct DebugShape
    {
        public StellarObject relativeTo;
        public IShape shape;
        public Color color;
        public bool fill;
    }

    private Dictionary<string, DebugShape> debugDrawShapes = new();
    private Dictionary<string, DebugDot> debugDrawDots = new();

    public override void _Ready()
    {
        if (instance != null)
        {
            throw new Exception("DebugUI is already initialized!");
        }

        instance = this;

        debugText = GetNode<RichTextLabel>("DebugText");
        if (debugText == null)
        {
            throw new Exception("RichTextLabel not found!");
        }

        debugDraw = new Draw();
        AddChild(debugDraw);

        space = GetParent<SpaceScene>();

        GD.Print("DebugUI Ready!");
    }

    public override void _Process(double delta)
    {
        textRefreshTimer += delta;
        if (textRefreshTimer > TextRefreshRate)
        {
            UpdateDebugText();
            textRefreshTimer -= TextRefreshRate;
        }

        if (instance?.space?.MainCamera != null)
        {
            foreach (DebugShape dShape in debugDrawShapes.Values)
            {
                var adjustedShape = dShape.shape;
                if (dShape.relativeTo != null)
                {
                    //adjustedShape = shape.Shifted(shape.relativeTo.AbsolutePosition);
                }

                debugDraw.AddShape(adjustedShape, instance.space.MainCamera, dShape.color, dShape.fill);
            }

            double spaceEpsilon = instance.space.MainCamera.CameraDistanceToSpace(1);
            foreach (DebugDot dot in debugDrawDots.Values)
            {
                var c = dot.relativeTo != null
                    ? Circle.Build(dot.position + dot.relativeTo.AbsolutePosition, spaceEpsilon * dot.size)
                    : Circle.Build(dot.position, spaceEpsilon * dot.size);

                debugDraw.AddShape(c, instance.space.MainCamera, dot.color, true);
            }
        }
    }

    // Draw a dot on screen.
    public static void DrawDebugDot(string ID, SVector2 position, Color color, StellarObject relativeTo = null,
        float screenSize = 5)
    {
        instance.debugDrawDots[ID] = new DebugDot
        {
            position = position,
            color = color,
            size = screenSize,
            relativeTo = relativeTo
        };
    }

    public static void ClearDebugDot(string ID)
    {
        instance.debugDrawDots.Remove(ID);
    }

    // Draw the shape on screen.
    public static void DrawDebugShape(string ID, IShape shape, Color color, StellarObject relativeTo = null)
    {
        instance.debugDrawShapes[ID] = new DebugShape
        {
            shape = shape,
            color = color,
            fill = false,
            relativeTo = relativeTo
        };
    }
    public static void ClearDebugShape(string ID)
    {
        instance.debugDrawShapes.Remove(ID);
    }

    private void UpdateDebugText()
    {
        var sun = SolarSystem.GetBody("Sun");
        var earth = SolarSystem.GetBody("Earth");
        var moon = SolarSystem.GetBody("Moon");

        var time = SolarSystem.CurrentTime;
        string s = "";
        s += $"FPS: {Math.Round(Engine.GetFramesPerSecond(), 2)}\n";
        s += $"Time Elapsed: {TimeString(SolarSystem.CurrentTime)}\n";
        s += $"Timewarp: {space.TimeWarpLevels[space.TimeWarpLevel]}x\n";
        s += $"Zoom: {space.MainCamera.Zoom}x\n";
        s += $"\n";

        if (Ship != null)
        {
            s += $"Altitude: {DistanceString(Ship.Altitude)}\n";
            s += $"Speed: {SpeedString(Ship.RelativeVelocityMagnitude())}\n";
            s += $"Rotation: {Math.Round(Ship.AbsoluteRotationVelocity, 2)} rad/s\n";
            s += $"Heading: {Math.Round(Ship.AbsoluteRotation, 2)} rad\n";
            s += $"Influencing Body: {Ship.NearestBody.Name}\n";
            s += $"\n";

            //s += $"Absolute Speed: {SpeedString(Ship.AbsoluteVelocity.Length())}\n";
            //s += $"Moon Speed: {SpeedString(moon.AbsoluteVelocity.Length())}\n";
            //s += $"Earth Speed: {SpeedString(earth.AbsoluteVelocity.Length())}\n";
            //s += $"Moon Relative: {SpeedString(moon.AbsoluteVelocity.Length() - earth.AbsoluteVelocity.Length())}\n";
            //s += $"\n";

            //s += $"Sun Gravity: {AccelerationString(sun.GravityAtPoint(Ship.AbsolutePosition).Length())}\n";
            //s += $"Earth Gravity: {AccelerationString(earth.GravityAtPoint(Ship.AbsolutePosition).Length())}\n";
            //s += $"Moon Gravity: {AccelerationString(moon.GravityAtPoint(Ship.AbsolutePosition).Length())}\n";
            //s += $"Local Gravity: {AccelerationString(SolarSystem.GravityAtPoint(Ship.NearestBody, Ship.AbsolutePosition).Length())}\n";
            //s += $"\n";

            SimulatedOrbit orbit = PlayerShipNode.ShipTrajectory.Orbit;
            SVector2 orbitError = orbit.RelativePositionAtTime(time) - Ship.RelativePosition;
            //s += $"Apoapsis: {DistanceString(Ship.NearestBody.GetAltitude(orbit.Apoapsis))}\n";
            //s += $"Periapsis: {DistanceString(Ship.NearestBody.GetAltitude(orbit.Periapsis))}\n";
            //s += $"Time to Apoapsis: {TimeString(orbit.TimeToApoapsisAt(time))}\n";
            //s += $"Time to Periapsis: {TimeString(orbit.TimeToPeriapsisAt(time))}\n";
            //s += $"Orbit Error: {DistanceString(orbitError.Length())}\n";
            //s += $"Orbit Ellipse Points: {orbit.NumPoints}\n";
            //s += $"Orbit Ellipse Arcs: {orbit.NumArcs}\n";
            //s += $"\n";

            //if (trajectory != null)
            //{
            //    SVector2 trajectoryError = trajectory.RelativePositionAtTime(time) - Ship.RelativePosition();
            //    s += $"Trajectory Error: {DistanceString(trajectoryError.Length())}\n";
            //    s += $"\n";
            //}

            var mouseScreenPosition = Input.Instance.CurrentState.MousePosition;
            //var mouseDelta = Input.instance.CurrentState.MouseDelta;
            var mouseAbsolutePosition = space.MainCamera.CameraPositionToSpace(mouseScreenPosition);
            //s += $"Mouse Absolute X: {DistanceString(mouseAbsolutePosition.X)}\n";
            //s += $"Mouse Absolute Y: {DistanceString(mouseAbsolutePosition.Y)}\n";
            //s += $"Mouse Screen X: {mouseScreenPosition.X} px\n";
            //s += $"Mouse Screen Y: {mouseScreenPosition.Y} px\n";
            //s += $"Body Near Mouse: {SolarSystem.GetInfluencingBody(mouseAbsolutePosition).Name}\n";
            //s += $"Mouse Distance: {DistanceString(mouseAbsolutePosition.Length())}\n";
            //s += $"Mouse Screen Delta: {mouseDelta.Length()}\n";
            s += $"\n";

            var camPos = space.MainCamera.SpacePosition;
            var camRel = space.MainCamera.RelativePosition;
            var delAbs = space.MainCamera.panSpaceDelta;
            var delScr = space.MainCamera.panScreenDelta;
            var spaceBounds = space.MainCamera.SpaceBounds;
            var screenBounds = space.MainCamera.ScreenBounds;

            //s += $"Camera Position X: {DistanceString(camPos.X)}\n";
            //s += $"Camera Position Y: {DistanceString(camPos.Y)}\n";
            //s += $"Camera Relative X: {DistanceString(camRel.X)}\n";
            //s += $"Camera Relative Y: {DistanceString(camRel.Y)}\n";
            //s += $"Camera Space Delta X: {DistanceString(delAbs.X)}\n";
            //s += $"Camera Space Delta Y: {DistanceString(delAbs.Y)}\n";
            //s += $"Camera Screen Delta X: {DistanceString(delScr.X)}\n";
            //s += $"Camera Screen Delta Y: {DistanceString(delScr.Y)}\n";
            //s += $"Camera Space Bounds Position X: {DistanceString(spaceBounds.Position.X)}\n";
            //s += $"Camera Space Bounds Position Y: {DistanceString(spaceBounds.Position.Y)}\n";
            //s += $"Camera Space Bounds Size X: {DistanceString(spaceBounds.Size.X)}\n";
            //s += $"Camera Space Bounds Size Y: {DistanceString(spaceBounds.Size.Y)}\n";
            //s += $"Camera Screen Bounds Position X: {screenBounds.Position.X} px\n";
            //s += $"Camera Screen Bounds Position Y: {screenBounds.Position.Y} px\n";
            //s += $"Camera Screen Bounds Size X: {screenBounds.Size.X} px\n";
            //s += $"Camera Screen Bounds Size Y: {screenBounds.Size.Y} px\n";
            //s += $"\n";
        }

        debugText.Text = s;
    }

    public static string NumberString(double number)
    {
        return string.Format("{0:#,0.00}", number);
    }

    // Writes a distance in meters as a string with appropriate units.
    public static string DistanceString(double distance)
    {
        double abs = Math.Abs(distance);
        if (abs < Units.Millimeter)
        {
            return $"{NumberString(distance / Units.Micrometer)} um";
        }

        if (abs < 1)
        {
            return $"{NumberString(distance / Units.Millimeter)} mm";
        }

        if (abs < Units.Kilometer)
        {
            return $"{NumberString(distance)} m";
        }

        //if (abs < Units.Megameter)
        {
            return $"{NumberString(distance / Units.Kilometer)} km";
        }

        //return $"{NumberString(distance / Units.Megameter)} Mm";
    }

    // Writes a speed in meters per second as a string with appropriate units.
    public static string SpeedString(double speed)
    {
        return DistanceString(speed) + "/s";
    }

    // Writes a speed in meters per second as a string with appropriate units.
    public static string AccelerationString(double acceleration)
    {
        return SpeedString(acceleration) + "^2";
    }

    // Writes a time in seconds as a string with appropriate units.
    public static string TimeString(double time)
    {
        double abs = Math.Abs(time);
        int years = (int)(abs / Units.Year);
        abs %= Units.Year;
        int days = (int)(abs / Units.Day);
        abs %= Units.Day;
        int hours = (int)(abs / Units.Hour);
        abs %= Units.Hour;
        int minutes = (int)(abs / Units.Minute);
        abs %= Units.Minute;
        int seconds = (int)abs;
        bool negative = time < 0;

        if (years > 0)
        {
            return $"{years} years, {days} days{(negative ? " ago" : "")}";
        }

        if (days > 0)
        {
            return $"{days} days, {hours} hours{(negative ? " ago" : "")}";
        }

        if (hours > 0)
        {
            return $"{hours} hours, {minutes} minutes{(negative ? " ago" : "")}";
        }

        if (minutes > 0)
        {
            return $"{minutes} minutes, {seconds} seconds{(negative ? " ago" : "")}";
        }

        return $"{seconds} seconds{(negative ? " ago" : "")}";
    }
}