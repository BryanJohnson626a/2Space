using System;

namespace Space.Simulation;

using SpaceMath;

public class DynamicStellarObject : StellarObject
{
    // Stored state variables
    
    public SolarSystem SolarSystem { get; private set; }
    public SVector2 ForceVector;
    public double RotationForce;
    public StellarBody NearestBody { get; private set; }
    
    // Derived state variables
    
    public double Altitude => NearestBody.GetAltitude(AbsolutePosition);
    public SVector2 RelativePosition => AbsolutePosition - NearestBody.AbsolutePosition;
    public SVector2 RelativeVelocity => AbsoluteVelocity - NearestBody.AbsoluteVelocity;
    public SVector2 RelativeUp => (AbsolutePosition - NearestBody.AbsolutePosition).Normalized();
    public SVector2 RelativeForward => RelativeVelocity.Normalized();
    public double RelativeVelocityMagnitude() => RelativeVelocity.Length();

    // Default constructor
    public DynamicStellarObject(SolarSystem solarSystem) : base()
    {
        SolarSystem = solarSystem;
        ForceVector = SVector2.Zero;
        RotationForce = 0;
        NearestBody = SolarSystem.GetInfluencingBody(AbsolutePosition);
    }
    
    // Copy constructor
    public DynamicStellarObject(DynamicStellarObject other) : base(other)
    {
        ArgumentNullException.ThrowIfNull(other);
        SolarSystem = other.SolarSystem;
        ForceVector = other.ForceVector;
        RotationForce = other.RotationForce;
        NearestBody = other.NearestBody;
    }

    // Perform a full simulation step.
    public void SimStep(double delta)
    {
        NearestBody = SolarSystem.GetInfluencingBody(AbsolutePosition);
        SimVelocity(delta);
        SimRotation(delta);
        SimCollisions(delta);
    }

    public void SimVelocity(double delta, double time)
    {
        NearestBody = SolarSystem.GetInfluencingBody(AbsolutePosition);
        SimVelocityAtTime(delta, time);
    }

    // Simulate just the movement of the object
    protected void SimVelocity(double delta)
    {
        SVector2 gravity = SolarSystem.GravityAtPoint(NearestBody, AbsolutePosition);
        AbsoluteVelocity += (gravity + ForceVector) * delta;
        AbsolutePosition += AbsoluteVelocity * delta;
    }

    private void SimVelocityAtTime(double delta, double time)
    {
        SVector2 gravity = SolarSystem.GravityAtTime(NearestBody, AbsolutePosition, time);
        AbsoluteVelocity += (gravity + ForceVector) * delta;
        AbsolutePosition += AbsoluteVelocity * delta;
    }

    // Simulate just the rotation of the object
    protected void SimRotation(double delta)
    {
        AbsoluteRotationVelocity += RotationForce * delta;
        AbsoluteRotation += AbsoluteRotationVelocity * delta;
    }

    private void SimCollisions(double delta)
    {
        // Check collisions
        var collidingBody = NearestBody.CollisionAtPoint(AbsolutePosition);
        if (collidingBody != null)
        {
            Godot.GD.Print("Collision!");
            AbsoluteVelocity = collidingBody.AbsoluteVelocity;
            double distanceUnder = Altitude * -1;
            AbsolutePosition += RelativeUp * distanceUnder;
        }
    }

    public void SetRotation(Angle absoluteRotation)
    {
        AbsoluteRotation = absoluteRotation;
    }

    public void SetVelocity(SVector2 absoluteVelocity)
    {
        AbsoluteVelocity = absoluteVelocity;
    }

    public void SetPosition(SVector2 absolutePosition)
    {
        AbsolutePosition = absolutePosition;
        NearestBody = SolarSystem.GetInfluencingBody(AbsolutePosition);
    }
}