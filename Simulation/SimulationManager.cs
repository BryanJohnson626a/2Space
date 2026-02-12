using System.Collections.Generic;

namespace Space.Simulation;


public class SimulationManager
{
    public const double PhysicsTimeStep = 1 / 60.0;

    // How many physics steps to take per update.
    public int PhysicsSteps = 1;

    public SolarSystem SolarSystem { get; private set; } = new();

    public List<DynamicStellarObject> Objects { get; private set; } = new();

    public void Initialize()
    {
        SolarSystem = Serialization.SolarSystemSerialization.LoadSolarSystem("SolSystem");
    }

    public void ProcessPhysics()
    {
        for (int i = 0; i < PhysicsSteps; i++)
        {
            SolarSystem.Update(PhysicsTimeStep);

            foreach (DynamicStellarObject craft in Objects)
            {
                craft.SimStep(PhysicsTimeStep);
            }
        }
    }

    public void AddDynamicObject(DynamicStellarObject dynamicObject)
    {
        Objects.Add(dynamicObject);
    }
}