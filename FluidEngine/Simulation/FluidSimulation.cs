using FluidEngine.Renderables;
using OpenGL;
using OpenTK.Mathematics;
using Shared.Properties;

namespace FluidEngine.Simulation;

public class FluidSimulation
{
    public List<Particle> Particles { get; private set; } = new List<Particle>();
    private SpatialHashGrid _grid;
    public float BoundaryMinX { get; set; }
    public float BoundaryMaxX { get; set; }
    public float BoundaryMinY { get; set; }
    public float BoundaryMaxY { get; set; }

    public float ParticleRadius { get; set; } = SimulationProperties.Instance.ParticleRadius;

    private ShaderProgramBase _shaderProgram;

    private int _numberParticles;

    private InstancedParticleRenderable _particleRenderable;

    public FluidSimulation(int numParticles, float minX, float maxX, float minY, float maxY)
    {
        var newShaderProgram = ShaderStore.Instance.GetShader(ShaderStore.Instance.GetShaderHashCode(["Shaders/Circles/shader.vert", "Shaders/Circles/shader.frag"]));
        _shaderProgram = newShaderProgram ?? new ShaderProgram("Shaders/Circles/shader.vert", "Shaders/Circles/shader.frag");
        BoundaryMinX = minX;
        BoundaryMaxX = maxX;
        BoundaryMinY = minY;
        BoundaryMaxY = maxY;
        _numberParticles = numParticles;

        InitializeParticles(numParticles, minX, maxX, minY, maxY);

        _grid = new SpatialHashGrid();
    }

    private void InitializeParticles(int numParticles, float minX, float maxX, float minY, float maxY)
    {
        Particles = new List<Particle>(numParticles);

        Random rand = new Random();
        for (int i = 0; i < numParticles; i++)
        {
            Particles.Add(new Particle(new Vector2(rand.NextSingle() * (maxX - minX) + minX, rand.NextSingle() * (maxY - minY) + minY), new Vector2(0f, 0f), ParticleRadius));
        }


        _particleRenderable = new InstancedParticleRenderable(_shaderProgram, GetParticleOffsets(), _numberParticles);
    }

    public void SetBoundary(float minX, float maxX, float minY, float maxY)
    {
        BoundaryMinX = minX;
        BoundaryMaxX = maxX;
        BoundaryMinY = minY;
        BoundaryMaxY = maxY;
    }

    private Vector2[] GetParticleOffsets()
    {
        // Return an array of all particle positions.
        // This will be uploaded to the instance buffer for drawing.
        Vector2[] offsets = new Vector2[Particles.Count];
        for (int i = 0; i < Particles.Count; i++)
        {
            offsets[i] = new Vector2((Particles[i].Position.X / WindowProperties.Instance.Width) * 2 - 1, (Particles[i].Position.Y / WindowProperties.Instance.Height) * 2 - 1);
        }

        return offsets;
    }

    public void Draw()
    {
        _particleRenderable.UpdateInstanceOffsets(GetParticleOffsets());
        _particleRenderable.Draw();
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

    private void ApplyBoundaryConditions(Particle p)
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