using OpenTK.Mathematics;

namespace Shared.Properties;

public sealed class SimulationProperties : Singleton<SimulationProperties>
{
    public float TargetDensity { get; private set; } = 5f;
    public float PressureMultiplier { get; private set; } = 1000f;
    public float SmoothingKernelRadius { get; private set; } = 20f; // 'h'
    public float ParticleRadius { get; private set; } = 5f;
    public float ParticleMass { get; private set; } = 1000f; // 'm_j'
    public Vector2 Gravity { get; private set; } = new Vector2(0.0f, 0.0f); // 'g' (No gravity)
    public float ParticleCollisionDamping { get; private set; } = 0.85f; // For boundary collisions
    public int NumberOfParticles { get; private set; } = 400;

    private SimulationProperties()
    {
    }
}