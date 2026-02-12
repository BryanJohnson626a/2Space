
namespace Space.Simulation.SpaceMath;

public static class Utilities
{
    // Returns the positive remainder of A/B.
    public static double Modulus(double A, double B) => (A % B + B) % B;
}