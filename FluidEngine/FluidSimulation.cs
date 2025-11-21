using FluidEngine.Renderables;
using OpenTK.Mathematics;
using Shared;

namespace FluidEngine;

public class FluidSimulation
{
    public List<ParticleRenderable> Particles { get; private set; } = new List<ParticleRenderable>();
    private SpatialHashGrid _grid;
    public float BoundaryMinX { get; set; }
    public float BoundaryMaxX { get; set; }
    public float BoundaryMinY { get; set; }
    public float BoundaryMaxY { get; set; }

    public float ParticleRadius { get; set; } = SimulationProperties.Instance.ParticleRadius;

    private ShaderProgram _shaderProgram;

    public FluidSimulation(int numParticles, float minX, float maxX, float minY, float maxY)
    {

        _shaderProgram = ShaderStore.Instance.GetOrCreateShader("Shaders/Circles/shader.vert", "Shaders/Circles/shader.frag");
        BoundaryMinX = minX;
        BoundaryMaxX = maxX;
        BoundaryMinY = minY;
        BoundaryMaxY = maxY;
        InitializeParticles(numParticles, minX, maxX, minY, maxY);

        _grid = new SpatialHashGrid();
    }

    private void InitializeParticles(int numParticles, float minX, float maxX, float minY, float maxY)
    {
        Particles = new List<ParticleRenderable>(numParticles);

        Random rand = new Random();
        for (int i = 0; i < numParticles; i++)
        {
            Particles.Add(new ParticleRenderable(_shaderProgram, new Vector2(rand.NextSingle() * (maxX - minX) + minX, rand.NextSingle() * (maxY - minY) + minY), new Vector2(0f, 0f), ParticleRadius));
        }
    }

    public void SetBoundary(float minX, float maxX, float minY, float maxY)
    {
        BoundaryMinX = minX;
        BoundaryMaxX = maxX;
        BoundaryMinY = minY;
        BoundaryMaxY = maxY;
    }

    public void Draw()
    {
        foreach (var particle in Particles)
        {
            particle.Draw();
        }
    }

    public void Update()
    {
        _grid.ClearAndRebuild(Particles);

        Parallel.ForEach(Particles, p => p.CalculateDensity(_grid));
        Parallel.ForEach(Particles, p => p.CalculatePressure());
        Parallel.ForEach(Particles, p => p.CalculateForces(_grid));
        Parallel.ForEach(Particles, p =>
        {
            p.CalculateTimeStep();
            ApplyBoundaryConditions(p);
        });
    }

    private void ApplyBoundaryConditions(ParticleRenderable p)
    {
        float damping = SimulationProperties.Instance.ParticleCollisionDamping; // Use damping from SimulationProperties

        // Temporary variables for updated position and velocity components
        float newPosX = p.Position.X;
        float newPosY = p.Position.Y;
        float newVelX = p.Velocity.X;
        float newVelY = p.Velocity.Y;

        // --- X-axis boundaries ---
        // Left wall
        if (newPosX - p.Radius < BoundaryMinX && newVelX < 0)
        {
            newPosX = BoundaryMinX + p.Radius; // Reposition to boundary
            newVelX = -newVelX * damping;      // Reverse velocity and dampen
        }
        // Right wall
        else if (newPosX + p.Radius > BoundaryMaxX && newVelX > 0)
        {
            newPosX = BoundaryMaxX - p.Radius; // Reposition to boundary
            newVelX = -newVelX * damping;      // Reverse velocity and dampen
        }

        // --- Y-axis boundaries ---
        // Bottom wall
        if (newPosY - p.Radius < BoundaryMinY && newVelY < 0)
        {
            newPosY = BoundaryMinY + p.Radius; // Reposition to boundary
            newVelY = -newVelY * damping;      // Reverse velocity and dampen
        }
        // Top wall (if you want one, adjust logic for specific scenarios like fluid in a tank)
        else if (newPosY + p.Radius > BoundaryMaxY && newVelY > 0)
        {
            newPosY = BoundaryMaxY - p.Radius; // Reposition to boundary
            newVelY = -newVelY * damping;      // Reverse velocity and dampen
        }

        // Apply the updated position and velocity back to the particle
        p.Position = new Vector2(newPosX, newPosY);
        p.Velocity = new Vector2(newVelX, newVelY);
    }
}