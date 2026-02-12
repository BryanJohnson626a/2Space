namespace Space.Simulation;

using SpaceMath;

public static class Gravity
{
    public const double GravitationalConstant = 6.67408e-11;

    // Get the acceleration vector for gravity.
    // relativePosition is the vector pointing from the planet to the point.
    // gravityFactor is the mass of the planet multiplied by the gravitational constant.
    public static SVector2 AccelerationVector(SVector2 relativePosition, double gravityFactor)
    {
        // R^2 for gravity calculation.
        double distanceSquared = relativePosition.Squared();
        // Magnitude of the force of gravity at this distance.
        double magnitude = gravityFactor / distanceSquared;
        // Normalize to get the direction of gravity.
        SVector2 direction = relativePosition.Normalized();
        // Scale by magnitude to get the final force vector.
        SVector2 acceleration = direction * (float)magnitude;
        
        //GD.Print($"Relative Position: {relativePosition}");
        //GD.Print($"Distance Squared: {distanceSquared}");
        //GD.Print($"Magnitude: {magnitude}");
        //GD.Print($"Direction: {direction}");
        //GD.Print($"Acceleration: {acceleration}");
        //GD.Print("--------------------------------");
        
        return acceleration;
    }
}
