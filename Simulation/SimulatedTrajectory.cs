using System;
using System.Collections.Generic;
using System.Linq;

namespace Space.Simulation;

using SpaceMath;
using Game;

public class SimulatedTrajectory
{
    public class PathPoint
    {
        public DynamicStellarObject SimulatedObject;
        public double Time;
        public SVector2 RelativePosition;

        public PathPoint(DynamicStellarObject simulatedObject, double time, SVector2 relativePosition)
        {
            SimulatedObject = new(simulatedObject);
            SimulatedObject.ForceVector = SVector2.Zero;
            SimulatedObject.RotationForce = 0;
            Time = time;
            RelativePosition = relativePosition;
        }

        public PathPoint(PathPoint other)
        {
            SimulatedObject = new(other.SimulatedObject);
            Time = other.Time;
            RelativePosition = other.RelativePosition;
        }
    }

    public PathPoint EndPoint => points.Last();
    public DynamicStellarObject SimulatedObject { get; private set; }
    public StellarBody InfluencingBody { get; private set; }
    public bool IsTrajectoryComplete { get; private set; }

    private List<PathPoint> points;
    private bool incompletePoint;
    private int maxPoints = 10000;
    private int stepsPerUpdate = 10000;
    private double maxDirectionChange = 0.001;
    private SVector2 lastSegmentDirection;

    public void Initialize(DynamicStellarObject simulatedObject)
    {
        SimulatedObject = simulatedObject;
        InfluencingBody = SimulatedObject.NearestBody;
        IsTrajectoryComplete = false;
        incompletePoint = false;
        lastSegmentDirection = SimulatedObject.AbsoluteVelocity.Normalized();
        SVector2 relativePosition = SimulatedObject.AbsolutePosition - InfluencingBody.AbsolutePosition;
        points = [new PathPoint(SimulatedObject, SimulatedObject.SolarSystem.CurrentTime, relativePosition)];
    }

    public void Update(double time)
    {
        CullOldPoints(time);

        if (!IsTrajectoryComplete && points.Count < maxPoints)
        {
            AddPointsPrecise();
        }
    }

    private void CullOldPoints(double time)
    {
        if (points.Count < 3)
        {
            return;
        }

        int cullCount = 0;
        for (int i = 0; i < points.Count; i++)
        {
            if (points[i].Time < time)
            {
                cullCount++;
            }
            else
            {
                break;
            }
        }

        if (cullCount > 0)
        {
            points.RemoveRange(0, cullCount - 1);
        }

        points[0].RelativePosition = Interpolate(time, points[0], points[1]);
        points[0].Time = time;
    }

    // Adds the given number of points to the trajectory using a precise simulation.
    private void AddPointsPrecise()
    {
        PathPoint currentVirtualPoint = points.Last();

        // Remove the last point if it was incomplete.
        if (incompletePoint)
        {
            points.RemoveAt(points.Count - 1);
            incompletePoint = false;
        }

        PathPoint lastRealPoint = points.Last();

        // Cap max iterations to avoid an infinite loop.
        for (int i = 0; i < stepsPerUpdate; i++)
        {
            PathPoint nextVirtualPoint = new PathPoint(currentVirtualPoint);


            // Simulate a physics step.
            nextVirtualPoint.Time += SimulationManager.PhysicsTimeStep;
            nextVirtualPoint.SimulatedObject.SimVelocity(SimulationManager.PhysicsTimeStep, nextVirtualPoint.Time);
            nextVirtualPoint.RelativePosition = nextVirtualPoint.SimulatedObject.AbsolutePosition -
                                                InfluencingBody.AbsolutePositionAtTime(currentVirtualPoint.Time);


            // Check for a collision.
            if (SimulatedObject.SolarSystem.CollisionAtTime(nextVirtualPoint.SimulatedObject.AbsolutePosition,
                    nextVirtualPoint.Time) != null)
            {
                // Add the point from just before the collision, unless it was already added.
                if (currentVirtualPoint != lastRealPoint)
                {
                    points.Add(currentVirtualPoint);
                }

                // Stop adding points.
                IsTrajectoryComplete = true;
                break;
            }

            //double distanceFromPreviousPoint = (nextPoint.position - previousPoint.position).Length();
            //if (distanceFromPreviousPoint > distanceBetweenPoints)

            SVector2 newDirection = (nextVirtualPoint.RelativePosition - lastRealPoint.RelativePosition).Normalized();
            double directionChange = Double.Abs(SVector2.Cross(lastSegmentDirection, newDirection));
            if (directionChange > maxDirectionChange)
            {
                lastSegmentDirection = newDirection;
                points.Add(nextVirtualPoint);
                lastRealPoint = nextVirtualPoint;

                // Check if enough points have been added.
                if (points.Count >= maxPoints)
                {
                    break;
                }
            }

            currentVirtualPoint = nextVirtualPoint;
        }

        // Add a temporary end point if needed.
        if (currentVirtualPoint != lastRealPoint)
        {
            points.Add(currentVirtualPoint);
            incompletePoint = true;
        }
    }

    public Godot.Vector2[] GetPoints(Camera camera, SVector2 offset)
    {
        if (points == null)
        {
            return null;
        }

        Godot.Vector2[] pointArray = new Godot.Vector2[points.Count];

        for (int i = 0; i < points.Count; i++)
        {
            SVector2 absolutePosition = points[i].RelativePosition + offset;
            pointArray[i] = camera.SpacePositionToCamera(absolutePosition);
        }

        return pointArray;
    }

    public SVector2 RelativePositionAtTime(double time)
    {
        PathPoint previousPoint = points[0];
        if (previousPoint.Time > time)
        {
            throw new Exception("Time is before the start of the trajectory.");
        }

        foreach (PathPoint point in points)
        {
            if (point.Time > time)
            {
                return Interpolate(time, previousPoint, point);
            }

            previousPoint = point;
        }

        throw new Exception("Time is after the end of the trajectory.");
    }

    private static SVector2 Interpolate(double time, PathPoint A, PathPoint B)
    {
        if (time < A.Time || time > B.Time)
        {
            throw new Exception(
                $"Time is not between the time of the interpolation points ({A.Time} <= {time} <= {B.Time}).");
        }

        return A.RelativePosition + (B.RelativePosition - A.RelativePosition) * (time - A.Time) / (B.Time - A.Time);
    }
}