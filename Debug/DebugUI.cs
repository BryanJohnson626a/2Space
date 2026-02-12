using System;
using Godot;

namespace Space.Debug;

using Game;
using Simulation;
using Simulation.SpaceMath;

public partial class DebugUI : Control
{
    public double TextRefreshRate = 1 / 12.0;

    private RichTextLabel debugText;

    private SpaceScene space;
    private SimulationManager Sim => space.sim;
    private SolarSystem SolarSystem => Sim.SolarSystem;
    private Spacecraft PlayerShipNode => space.PlayerShip;
    private DynamicStellarObject Ship => PlayerShipNode.shipState;

    private double textRefreshTimer;

    public override void _Ready()
    {
        debugText = GetNode<RichTextLabel>("DebugText");
        if (debugText == null)
        {
            throw new Exception("RichTextLabel not found!");
        }

        space = GetParent<SpaceScene>();

        GD.Print("DebugUI Ready!");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        textRefreshTimer += delta;
        if (textRefreshTimer > TextRefreshRate)
        {
            UpdateDebugText();
            textRefreshTimer -= TextRefreshRate;
        }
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
        s += $"\n";

        if (Ship != null)
        {
            //s += $"Altitude: {DistanceString(Ship.Altitude)}\n";
            //s += $"Speed: {SpeedString(Ship.RelativeVelocityMagnitude())}\n";
            //s += $"Rotation: {Math.Round(Ship.AbsoluteRotationVelocity, 2)} rad/s\n";
            //s += $"Heading: {Math.Round(Ship.AbsoluteRotation, 2)} rad\n";
            //s += $"Influencing Body: {Ship.NearestBody.Name}\n";
            //s += $"\n";
            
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
            if (orbit != null)
            {
                SVector2 orbitError = orbit.RelativePositionAtTime(time) - Ship.RelativePosition;
                s += $"Apoapsis: {DistanceString(Ship.NearestBody.GetAltitude(orbit.Apoapsis))}\n";
                s += $"Periapsis: {DistanceString(Ship.NearestBody.GetAltitude(orbit.Periapsis))}\n";
                s += $"Time to Apoapsis: {TimeString(orbit.TimeToApoapsisAt(time))}\n";
                s += $"Time to Periapsis: {TimeString(orbit.TimeToPeriapsisAt(time))}\n";
                //s += $"Orbit Error: {DistanceString(orbitError.Length())}\n";
                s += $"\n";
            }

            //if (trajectory != null)
            //{
            //    SVector2 trajectoryError = trajectory.RelativePositionAtTime(time) - Ship.RelativePosition();
            //    s += $"Trajectory Error: {DistanceString(trajectoryError.Length())}\n";
            //    s += $"\n";
            //}
            
            var mouseScreenPosition = Input.Instance.CurrentState.MousePosition;
            //var mouseDelta = Input.Instance.CurrentState.MouseDelta;
            var mouseAbsolutePosition = space.Camera.CameraPointToSpace(mouseScreenPosition);
            s += $"Mouse Absolute X: {DistanceString(mouseAbsolutePosition.X)}\n";
            s += $"Mouse Absolute Y: {DistanceString(mouseAbsolutePosition.Y)}\n";
            s += $"Mouse Screen X: {mouseScreenPosition.X} px\n";
            s += $"Mouse Screen Y: {mouseScreenPosition.Y} px\n";
            //s += $"Body Near Mouse: {space.SimulationManager.SolarSystem.GetInfluencingBody(mouseInSpace).Name}\n";
            //s += $"Mouse Distance: {DistanceString(mouseInSpace.Length())}\n";
            //s += $"Mouse Screen Delta: {mouseDelta.Length()}\n";
            s += $"\n";
            
            var camPos = space.Camera.AbsolutePosition;
            var camRel = space.Camera.RelativePosition;
            var delAbs = space.Camera.panSpaceDelta;
            var delScr = space.Camera.panScreenDelta;
            var spaceBounds = space.Camera.SpaceBounds;
            var screenBounds = space.Camera.ScreenBounds;
            
            //s += $"Camera Position X: {DistanceString(camPos.X)}\n";
            //s += $"Camera Position Y: {DistanceString(camPos.Y)}\n";
            //s += $"Camera Relative X: {DistanceString(camRel.X)}\n";
            //s += $"Camera Relative Y: {DistanceString(camRel.Y)}\n";
            //s += $"Camera Space Delta X: {DistanceString(delAbs.X)}\n";
            //s += $"Camera Space Delta Y: {DistanceString(delAbs.Y)}\n";
            //s += $"Camera Screen Delta X: {DistanceString(delScr.X)}\n";
            //s += $"Camera Screen Delta Y: {DistanceString(delScr.Y)}\n";
            //s += $"Camera Space Bounds Center X: {DistanceString(spaceBounds.Center.X)}\n";
            //s += $"Camera Space Bounds Center Y: {DistanceString(spaceBounds.Center.Y)}\n";
            //s += $"Camera Space Bounds Size X: {DistanceString(spaceBounds.Size.X)}\n";
            //s += $"Camera Space Bounds Size Y: {DistanceString(spaceBounds.Size.Y)}\n";
            //s += $"Camera Screen Bounds Center X: {screenBounds.Position.X} px\n";
            //s += $"Camera Screen Bounds Center Y: {screenBounds.Position.Y} px\n";
            //s += $"Camera Screen Bounds Size X: {screenBounds.Size.X} px\n";
            //s += $"Camera Screen Bounds Size Y: {screenBounds.Size.Y} px\n";
            //s += $"\n";
        }

        debugText.Text = s;
    }

    private string NumberString(double number)
    {
        return string.Format("{0:#,0.00}", number);
    }

    // Writes a distance in meters as a string with appropriate units.
    private string DistanceString(double distance)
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
    private string SpeedString(double speed)
    {
        return DistanceString(speed) + "/s";
    }

    // Writes a speed in meters per second as a string with appropriate units.
    private string AccelerationString(double acceleration)
    {
        return SpeedString(acceleration) + "^2";
    }

    // Writes a time in seconds as a string with appropriate units.
    private string TimeString(double time)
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