using OpenTK.Mathematics;

namespace Shared.Properties;

public sealed class SimulationProperties : Singleton<SimulationProperties>
{
    public float SmoothingKernelRadius { get; private set; } = 100f; // 'h'
    public float ParticleRadius { get; private set; } = 5f;
    public float ParticleMass { get; private set; } = 10000000f; // 'm_j'
    public float RestDensity { get; private set; } = 1.0f; // 'rho_0'
    public float Stiffness { get; private set; } = 1000000000.0f; // 'k' (Increased by 10x from your 5000.0f)
    public float ViscosityCoefficient { get; private set; } = 10000f; // 'mu' (Increased from 1f to 5f)
    public float SurfaceTensionCoefficient { get; private set; } = 20f; // 'sigma' (Increased from 1f to 5f)
    public Vector2 Gravity { get; private set; } = new Vector2(0.0f, 0.0f); // 'g' (No gravity)
    public float SurfaceNormalThreshold { get; private set; } = 1f; // 'l'
    public float ParticleCollisionDamping { get; private set; } = 1.0f; // For boundary collisions
    public float TimeStep { get; private set; } = 1 / 120f;

    private SimulationProperties()
    {
    }
}