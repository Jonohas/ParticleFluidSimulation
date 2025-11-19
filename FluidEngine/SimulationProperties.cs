using OpenTK.Mathematics;

namespace FluidEngine;

public sealed class SimulationProperties
{
    public float SmoothingKernelRadius { get; private set; } = 100f; // 'h'
    public float ParticleRadius { get; private set; } = 5f;
    public float ParticleMass { get; private set; } = 1000000.0f; // 'm_j'
    public float RestDensity { get; private set; } = 1.0f; // 'rho_0'
    public float Stiffness { get; private set; } = 100000000.0f; // 'k' (Increased by 10x from your 5000.0f)
    public float ViscosityCoefficient { get; private set; } = 1000000000f; // 'mu' (Increased from 1f to 5f)
    public float SurfaceTensionCoefficient { get; private set; } = 1000000f; // 'sigma' (Increased from 1f to 5f)
    public Vector2 Gravity { get; private set; } = new Vector2(0.0f, -50); // 'g' (No gravity)
    public float SurfaceNormalThreshold { get; private set; } = 1f; // 'l'
    public float ParticleCollisionDamping { get; private set; } = 1f; // For boundary collisions
    public float TimeStep { get; private set; } = 1 / 120f;

    private static readonly SimulationProperties instance = new SimulationProperties();

    static SimulationProperties()
    {
    }

    private SimulationProperties()
    {
    }

    public static SimulationProperties Instance
    {
        get
        {
            return instance;
        }
    }

    public void UpdateSmoothingKernelRadius(float value)
    {
        SmoothingKernelRadius = value;
    }

    public void UpdateParticleRadius(float value)
    {
        ParticleRadius = value;
    }

    public void UpdateParticleMass(float value)
    {
        ParticleMass = value;
    }

    public void UpdateRestDensity(float value)
    {
        RestDensity = value;
    }

    public void UpdateStiffness(float value)
    {
        Stiffness = value;
    }

    public void UpdateViscosityCoefficient(float value)
    {
        ViscosityCoefficient = value;
    }

    public void UpdateSurfaceTensionCoefficient(float value)
    {
        SurfaceTensionCoefficient = value;
    }

    public void UpdateGravity(Vector2 value)
    {
        Gravity = value;
    }

    public void UpdateSurfaceNormalThreshold(float value)
    {
        SurfaceNormalThreshold = value;
    }

    public void UpdateParticleCollisionDamping(float value)
    {
        ParticleCollisionDamping = value;
    }

    public void UpdateTimeStep(float value)
    {
        TimeStep = value;
    }
}