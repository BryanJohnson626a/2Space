using System;
using System.Collections.Generic;

namespace Space.Simulation;

using Serialization;
using SpaceMath;

public partial class StellarBody : StellarObject
{
    public string Name;

    // Standard gravitational parameter.
    // Mass in kg * gravitational constant.
    public double GravitationalParameter { get; private set; }

    // Distance from the center of the planet to its surface.
    public double SurfaceRadius { get; private set; }

    // Radius of the sphere of influence around this body.
    public double InfluenceRadius { get; private set; } = Double.PositiveInfinity;

    // The body that this body orbits around, if any.
    public StellarBody Parent { get; private set; }

    // The bodies orbiting this body, if any.
    public IReadOnlyList<StellarBody> Children => children ?? [];
    private List<StellarBody> children;

    // How long, in seconds, it takes for this body to complete one orbit around its parent.
    public double OrbitalPeriod { get; private set; }

    // The initial rotation of this body around its parent.
    public Angle InitialOrbitalAngle { get; private set; }

    // The speed at which this body rotates around its parent.
    public double OrbitalSpeed { get; private set; }

    // The circumference of the orbit around its parent.
    public double OrbitCircumference { get; private set; }

    public double OrbitalRadius { get; private set; }

    private SVector2 initialRelativePosition;
    private SVector2 initialRelativeVelocity;

    public StellarBody(string name, double mass, double surfaceRadius) : base()
    {
        Name = name;
        Mass = mass;
        GravitationalParameter = Mass * Gravity.GravitationalConstant;
        SurfaceRadius = surfaceRadius;
    }

    public static StellarBody Deserialize(SolarSystemSerialization.StellarBodyData bodyData)
    {
        return new StellarBody(bodyData.Name, bodyData.Mass, bodyData.SurfaceRadius);
    }

    // Perform a full simulation step.
    public void Update(double time)
    {
        AbsolutePosition = AbsolutePositionAtTime(time);
        AbsoluteVelocity = AbsoluteVelocityAtTime(time);

        foreach (StellarBody child in Children)
        {
            child.Update(time);
        }
    }

    public void OrbitAround(StellarBody parent, double orbitalPeriod, double orbitalRadius, double initialRotation)
    {
        Parent = parent;
        OrbitalPeriod = orbitalPeriod;
        OrbitalRadius = orbitalRadius;
        InitialOrbitalAngle = initialRotation;

        OrbitCircumference = Math.Tau * OrbitalRadius;
        OrbitalSpeed = OrbitCircumference / orbitalPeriod;

        // https://en.wikipedia.org/wiki/Sphere_of_influence_(astrodynamics)
        InfluenceRadius = OrbitalRadius * Math.Pow(Mass / Parent.Mass, 2.0 / 5.0);
        Parent.AddChild(this);

        initialRelativePosition = SVector2.Right.Rotated(InitialOrbitalAngle) * OrbitalRadius;
        initialRelativeVelocity = SVector2.Down.Rotated(InitialOrbitalAngle) * OrbitalSpeed;

        AbsolutePosition = initialRelativePosition;
        AbsoluteVelocity = initialRelativeVelocity;
        if (Parent != null)
        {
            AbsolutePosition += Parent.AbsolutePosition;
            AbsoluteVelocity += Parent.AbsoluteVelocity;
        }
    }

    private void AddChild(StellarBody child)
    {
        if (children == null)
        {
            children = new List<StellarBody>();
        }

        if (children.Contains(child))
        {
            throw new Exception("Duplicate child body!");
        }

        children.Add(child);
    }

    // Get the position of this body at a given time.
    public SVector2 AbsolutePositionAtTime(double time)
    {
        if (Parent == null)
        {
            // Planets with no parent (usually the sun) don't move.
            return AbsolutePosition;
        }

        return RelativePositionAtTime(time) + Parent.AbsolutePositionAtTime(time);;
    }

    public SVector2 RelativePositionAtTime(double time)
    {
        return initialRelativePosition.Rotated(OrbitalAngleAtTime(time));
    }

    public SVector2 AbsoluteVelocityAtTime(double time)
    {
        if (Parent == null)
        {
            // Planets with no parent (usually the sun) don't move.
            return AbsoluteVelocity;
        }

        return RelativeVelocityAtTime(time) + Parent.AbsoluteVelocityAtTime(0);
    }
    
    public SVector2 RelativeVelocityAtTime(double time)
    {
        return initialRelativeVelocity.Rotated(OrbitalRotationOverTime(time));
    }

    public Angle OrbitalRotationOverTime(double time)
    {
        return Math.Tau * time / OrbitalPeriod;
    }

    public Angle OrbitalAngleAtTime(double time)
    {
        if (Parent == null)
        {
            // Planets with no parent (usually the sun) don't move.
            return InitialOrbitalAngle;
        }
        return OrbitalRotationOverTime(time) + InitialOrbitalAngle;
    }

    // Get the altitude of a point above the planet's surface.
    public double GetAltitude(SVector2 point)
    {
        double distanceFromCenter = (point - AbsolutePosition).Length();
        return distanceFromCenter - SurfaceRadius;
    }

    // Get the altitude of a point above the planet's surface at a given time.'
    public double GetAltitudeAtTime(SVector2 point, double time)
    {
        double distanceFromCenter = (point - AbsolutePositionAtTime(time)).Length();
        return distanceFromCenter - SurfaceRadius;
    }

    // Get the acceleration due to gravity from this body.
    public SVector2 GravityAtPoint(SVector2 point)
    {
        return Gravity.AccelerationVector(AbsolutePosition - point, GravitationalParameter);
    }

    public SVector2 GravityAtTime(SVector2 point, double time)
    {
        return Gravity.AccelerationVector(AbsolutePositionAtTime(time) - point, GravitationalParameter);
    }

    // Check if a point collides with a stellar body.
    // Returns the stellar body collided with, or null if no collision.
    public StellarBody CollisionAtPoint(SVector2 point)
    {
        if (GetAltitude(point) < 0)
        {
            return this;
        }

        foreach (StellarBody child in Children)
        {
            var collision = child.CollisionAtPoint(point);
            if (collision != null)
            {
                return collision;
            }
        }

        return null;
    }

    // Check if a point collides with a stellar body at a future time.
    // Returns the stellar body collided with, or null if no collision.
    public StellarBody CollisionAtTime(SVector2 point, double time)
    {
        if (GetAltitudeAtTime(point, time) < 0)
        {
            return this;
        }

        foreach (StellarBody child in Children)
        {
            var collision = child.CollisionAtTime(point, time);
            if (collision != null)
            {
                return collision;
            }
        }

        return null;
    }

    public StellarBody GetInfluencingBody(SVector2 position)
    {
        double distance = (AbsolutePosition - position).Length();
        if (distance < InfluenceRadius)
        {
            // If the point is within the influence of a child, they take precedence.
            foreach (var child in Children)
            {
                StellarBody childInfluencingBody = child.GetInfluencingBody(position);
                if (childInfluencingBody != null)
                {
                    return childInfluencingBody;
                }
            }

            return this;
        }

        return null;
    }

    // Returns true if the given body is a child of this body.
    public bool IsChild(StellarBody body)
    {
        foreach (StellarBody child in Children)
        {
            if (child == body || child.IsChild(body))
            {
                return true;
            }
        }

        return false;
    }
}