using System;
using System.Collections.Generic;
using Godot;

namespace Space.Simulation;

using SpaceMath;

public class PatchedConics
{
    private struct ConicSection
    {
        public SimulatedOrbit Path;
        public StellarBody InfluencingBody;
        public DynamicStellarObject EntryState;
        public DynamicStellarObject ExitState;
        public double EntryTime;
        public double ExitTime;
    }

    List<ConicSection> conics;

    public PatchedConics(DynamicStellarObject traveler, double time)
    {
        conics = new();

        ConicSection firstConic = new()
        {
            Path = SimulatedOrbit.BuildOrbit(traveler, traveler.NearestBody, time),
            InfluencingBody = traveler.NearestBody,
            EntryState = traveler,
            EntryTime = time
        };

        StellarBody interceptor = firstConic.InfluencingBody.Children[0];
        SimulatedOrbit conic = firstConic.Path;

        // Find SoI change

        double sweepInnerRadius = interceptor.OrbitalRadius - interceptor.InfluenceRadius;
        double sweepOuterRadius = interceptor.OrbitalRadius + interceptor.InfluenceRadius;
        double apoapsisDistance = conic.ApoapsisDistance;
        double periapsisDistance = conic.PeriapsisDistance;
        if (apoapsisDistance < sweepInnerRadius || periapsisDistance > sweepOuterRadius)
        {
            GD.Print("No SoI change");
            Debug.DebugUI.ClearDebugDot("InnerFirst");
            Debug.DebugUI.ClearDebugDot("InnerSecond");
            Debug.DebugUI.ClearDebugDot("OuterFirst");
            Debug.DebugUI.ClearDebugDot("OuterSecond");
        }
        else
        {
            // inner sweep intersections
            double a = conic.Ellipse.SemiMajorAxis;
            double e = conic.Ellipse.Eccentricity;
            double r = sweepInnerRadius;
            double E = Double.Acos((a - r) / (a * e));

            if (!double.IsNaN(E))
            {
                // First and second intersection with the inner sweep circle.
                SVector2 firstIntersection = conic.PositionFromEccentricAnomaly(E);
                SVector2 secondIntersection = conic.PositionFromEccentricAnomaly(-E);

                Debug.DebugUI.DrawDebugDot("InnerFirst", firstIntersection, Colors.Red, firstConic.InfluencingBody);
                Debug.DebugUI.DrawDebugDot("InnerSecond", secondIntersection, Colors.Blue, firstConic.InfluencingBody);
            }
            else
            {
                Debug.DebugUI.ClearDebugDot("InnerFirst");
                Debug.DebugUI.ClearDebugDot("InnerSecond");
            }

            // outer sweep intersections
            double r2 = sweepOuterRadius;
            double E2 = Double.Acos((a - r2) / (a * e));

            if (!double.IsNaN(E2))
            {
                // First and second intersection with the inner sweep circle.
                SVector2 firstIntersectionOuter = conic.PositionFromEccentricAnomaly(E2);
                SVector2 secondIntersectionOuter = conic.PositionFromEccentricAnomaly(-E2);

                Debug.DebugUI.DrawDebugDot("OuterFirst", firstIntersectionOuter, Colors.Green, firstConic.InfluencingBody);
                Debug.DebugUI.DrawDebugDot("OuterSecond", secondIntersectionOuter, Colors.Yellow, firstConic.InfluencingBody);
            }
            else
            {
                Debug.DebugUI.ClearDebugDot("OuterFirst");
                Debug.DebugUI.ClearDebugDot("OuterSecond");
            }
        }
    }
}