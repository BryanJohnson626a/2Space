using System;
using System.Collections.Generic;
using System.Linq;

namespace Space.Simulation;

using Serialization;
using SpaceMath;

public class SolarSystem
{
    public List<StellarBody> Planets => bodies.Values.ToList();

    private Dictionary<string, StellarBody> bodies = new();
    private StellarBody mainBody;
    
    
    public double CurrentTime { get; private set; }

    public void Update(double delta)
    {
        CurrentTime += delta;

        mainBody.Update(CurrentTime);
    }

    public void AddMainBody(StellarBody mainBody)
    {
        ArgumentNullException.ThrowIfNull(mainBody);
        if (this.mainBody != null)
        {
            throw new Exception("Main body already set.");
        }

        this.mainBody = mainBody;
    }

    public void AddOrbitingBody(StellarBody body, StellarBody parent, double orbitalPeriod, double orbitalRadius,
        double initialRotation)
    {
        body.OrbitAround(parent, orbitalPeriod, orbitalRadius, initialRotation);
    }

    // Get the acceleration vector for gravity at a given position.
    public SVector2 GravityAtPoint(StellarBody influencingBody, SVector2 point)
    {
        SVector2 gravity = influencingBody.GravityAtPoint(point);

        if (influencingBody.Parent != null)
        {
            gravity += influencingBody.Parent.GravityAtPoint(point);
        }

        foreach (var child in influencingBody.Children)
        {
            gravity += child.GravityAtPoint(point);
        }

        return gravity;
    }

    // Get the acceleration vector for gravity at a given position at a given time.
    public SVector2 GravityAtTime(StellarBody influencingBody, SVector2 point, double time)
    {
        SVector2 gravity = influencingBody.GravityAtTime(point, time);

        if (influencingBody.Parent != null)
        {
            gravity += influencingBody.Parent.GravityAtTime(point, time);
        }

        foreach (var child in influencingBody.Children)
        {
            gravity += child.GravityAtTime(point, time);
        }

        return gravity;
    }

    // Check if a point collides with any stellar bodies.
    public StellarBody CollisionAtPoint(SVector2 nextPointPosition)
    {
        return mainBody.CollisionAtPoint(nextPointPosition);
    }

    // Check if a point collides with any stellar bodies at a given time.
    public StellarBody CollisionAtTime(SVector2 point, double time)
    {
        return mainBody.CollisionAtTime(point, time);
    }

    public void AddStellarBody(SolarSystemSerialization.StellarBodyData bodyData)
    {
        StellarBody body = StellarBody.Deserialize(bodyData);
        if (bodyData.Parent == "MainBody")
        {
            AddMainBody(body);
        }
        else
        {
            StellarBody parent = bodies[bodyData.Parent];
            if (parent == null)
            {
                throw new Exception($"Parent body {bodyData.Parent} not found.");
            }

            AddOrbitingBody(body, parent, bodyData.OrbitalPeriod * Units.Day, bodyData.Periapsis,
                bodyData.OrbitalRotation);
        }

        bodies.Add(bodyData.Name, body);
    }

    public StellarBody GetBody(string name)
    {
        return bodies.GetValueOrDefault(name);
    }

    public StellarBody GetInfluencingBody(SVector2 point)
    {
        return mainBody.GetInfluencingBody(point);
    }
}