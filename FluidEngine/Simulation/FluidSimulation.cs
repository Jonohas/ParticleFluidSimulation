using FluidEngine.Renderables;
using OpenGL;
using OpenTK.Mathematics;
using Shared.Properties;

namespace FluidEngine.Simulation;

public class FluidSimulation
{
    public List<Particle> Particles { get; private set; } = new List<Particle>();
    private SpatialGrid _spatialGrid;
    public float BoundaryMinX { get; set; }
    public float BoundaryMaxX { get; set; }
    public float BoundaryMinY { get; set; }
    public float BoundaryMaxY { get; set; }

    public float ParticleRadius { get; set; } = SimulationProperties.Instance.ParticleRadius;

    private ShaderProgramBase _shaderProgram;

    private int _numberParticles;

    private InstancedParticleRenderable _particleRenderable;

    public FluidSimulation(float minX, float maxX, float minY, float maxY)
    {
        var newShaderProgram = ShaderStore.Instance.GetShader(ShaderStore.Instance.GetShaderHashCode(["Shaders/Circles/shader.vert", "Shaders/Circles/shader.frag"]));
        _shaderProgram = newShaderProgram ?? new ShaderProgram("Shaders/Circles/shader.vert", "Shaders/Circles/shader.frag");
        BoundaryMinX = minX;
        BoundaryMaxX = maxX;
        BoundaryMinY = minY;
        BoundaryMaxY = maxY;
        _numberParticles = SimulationProperties.Instance.NumberOfParticles;

        InitializeParticles(_numberParticles, minX, maxX, minY, maxY);

        _spatialGrid = new SpatialGrid(Particles);
    }

    private void InitializeParticles(int numParticles, float minX, float maxX, float minY, float maxY)
    {
        Particles = new List<Particle>(numParticles);

        var cols = (int) Math.Ceiling( Math.Sqrt(numParticles) );
        var rows = (int) Math.Ceiling( numParticles / (double)cols );

        var centerX = (minX + maxX) / 2f;
        var centerY = (minY + maxY) / 2f;

        var usableWidth = (maxX - minX) * 0.5f;
        var usableHeight = (maxY - minY) * 0.5f;

        var spacingX = cols > 1 ? usableWidth / (cols - 1) : 0f;
        var spacingY = rows > 1 ? usableHeight / (rows - 1) : 0f;

        var startX = centerX - (cols - 1) * spacingX / 2f;
        var startY = centerY - (rows - 1) * spacingY / 2f;

        var index = 0;
        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                if (index >= numParticles) break;
                var x = startX + col * spacingX;
                var y = startY + row * spacingY;
                Particles.Add(new Particle(new Vector2(x, y), Vector2.Zero, ParticleRadius));
                index++;
            }

            if (index >= numParticles) break;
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
            offsets[i] = new Vector2((Particles[i].Position.X / BoundaryMaxX) * 2 - 1, (Particles[i].Position.Y / BoundaryMaxY) * 2 - 1);
        }

        return offsets;
    }

    public void Draw()
    {
        _particleRenderable.UpdateInstanceOffsets(GetParticleOffsets());
        _particleRenderable.Draw();
    }

    public void Update(float dt)
    {
        _spatialGrid.ClearAndRebuild(Particles);

        Parallel.ForEach(Particles, p =>
        {
            p.Velocity += -Vector2.UnitY * SimulationProperties.Instance.Gravity * dt;
            p.CalculateDensity(_spatialGrid);
        });

        Parallel.ForEach(Particles, p =>
        {
            p.CalculatePressureForce(_spatialGrid);
            if (p.Density != 0)
                p.Acceleration = p.PressureGradient / p.Density;
            p.Velocity += p.Acceleration * dt;
        });


        Parallel.ForEach(Particles, p =>
        {
            p.Position += p.Velocity * dt;
            ApplyBoundaryConditions(p);
        });
    }

    private void ApplyBoundaryConditions(Particle p)
    {
        float damping = SimulationProperties.Instance.ParticleCollisionDamping;
        float radiusX = p.Radius;                          // NDC half-extent X (from CPU: 2*pixelRadius/width)
        float radiusY = p.Radius * WindowProperties.Instance.Aspect;                 // NDC half-extent Y (matches VS scale)

        float newPosX = p.Position.X;
        float newPosY = p.Position.Y;
        float newVelX = p.Velocity.X;
        float newVelY = p.Velocity.Y;

        // X boundaries (isotropic in X-NDC)
        if (newPosX - radiusX < BoundaryMinX && newVelX < 0)
        {
            newPosX = BoundaryMinX + radiusX;
            newVelX = -newVelX * damping;
        }
        else if (newPosX + radiusX > BoundaryMaxX && newVelX > 0)
        {
            newPosX = BoundaryMaxX - radiusX;
            newVelX = -newVelX * damping;
        }

        // Y boundaries (aspect-corrected for round pixels)
        if (newPosY - radiusY < BoundaryMinY && newVelY < 0)
        {
            newPosY = BoundaryMinY + radiusY;
            newVelY = -newVelY * damping;
        }
        else if (newPosY + radiusY > BoundaryMaxY && newVelY > 0)
        {
            newPosY = BoundaryMaxY - radiusY;
            newVelY = -newVelY * damping;
        }

        p.Position = new Vector2(newPosX, newPosY);
        p.Velocity = new Vector2(newVelX, newVelY);
    }
}