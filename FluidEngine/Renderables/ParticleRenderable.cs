using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Shared;

namespace FluidEngine.Renderables;

public class ParticleRenderable : IRenderable
{
    private int _vertexArrayObject;
    private int _vertexBufferObject;
    private bool _disposedValue = false;

    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public float Radius  { get; set; }
    public float Mass { get; set; }
    public float Density { get; set; }
    public float Pressure { get; set; }
    public Vector2 Acceleration { get; set; }
    public Vector2 TotalForce { get; set; }

    public Vector2 ForcePressure { get; set; } = Vector2.Zero;
    public Vector2 ForceVelocity { get; set; } = Vector2.Zero;
    public Vector2 ForceSurfaceTension { get; set; } = Vector2.Zero;
    public Vector2 ForceExternal { get; set; } = Vector2.Zero;
    public Vector2 ForceViscosity { get; set; } = Vector2.Zero;

    public Vector2 SurfaceNormal { get; set; }
    public float ColorFieldLaplacian { get; set; }

    private ShaderProgram ShaderProgram { get; set; }

    private readonly float[] _quadVertices = {
        // Positions for a fullscreen quad (or a unit quad that gets scaled)
        -1.0f, -1.0f, // Bottom-left
        1.0f, -1.0f, // Bottom-right
        1.0f,  1.0f, // Top-right
        -1.0f,  1.0f  // Top-left
    };

    public ParticleRenderable(ShaderProgram shaderProgram, Vector2 position, Vector2 velocity, float radius)
    {
        Position = position;
        Velocity = velocity;
        Radius = radius;
        Mass = SimulationProperties.Instance.ParticleMass;
        ShaderProgram = shaderProgram;
        SetupOpenGLBuffers();
    }

    public void SetupOpenGLBuffers()
    {
        _vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, _quadVertices.Length * sizeof(float), _quadVertices, BufferUsageHint.DynamicDraw);

        _vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayObject);

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);

        // Configure position attribute (layout (location = 0) in shader.vert)
        // Each vertex is 2 floats for position (x, y) of the quad vertex
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.BindVertexArray(0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }

    public void Draw()
    {
        ShaderProgram.Use();

        // Set uniforms for center and radius
        ShaderProgram.SetUniform("circleCenter", Position);
        ShaderProgram.SetUniform("circleRadius", Radius);

        GL.BindVertexArray(_vertexArrayObject);
        GL.DrawArrays(PrimitiveType.TriangleFan, 0, 4); // Draw a quad using TRIANGLE_FAN
        // Or PrimitiveType.Triangles, 0, 6 if using explicit two triangles for a quad
        GL.BindVertexArray(0);
    }

    public void CalculateTimeStep()
    {
        // --- 1. Calculate Acceleration (Newton's Second Law: F = ma => a = F/m) ---
        // Eqn. 8 from the paper states: a_i = f_i / rho_i.
        // Here, f_i is effectively TotalForce, but the paper uses 'rho_i' in the denominator
        // when dividing the force *density* field `f` to get acceleration `a`.
        // If TotalForce is already a force (F) and Mass is m, then `a = F / m`.
        // In SPH, force densities are often used. If `TotalForce` is a total force (F),
        // then `Acceleration = TotalForce / Mass;`.
        // If `TotalForce` represents the force *density* (f) as in `rho * Dv/Dt = f`,
        // then `Dv/Dt = f / rho`.
        // Let's stick to the paper's form for acceleration (Eqn. 8): a_i = f_i / rho_i,
        // where f_i is the total force *density* acting on particle i.
        // Assuming 'TotalForce' has been accumulated from force *density* terms and converted or scaled appropriately:
        // Or, more straightforwardly, if `TotalForce` is the sum of forces and `Mass` is the particle's mass:
        // `Acceleration = TotalForce / Mass;`

        // Let's use `a = F / m` where F is TotalForce and m is Mass, as this is more intuitive for particle mechanics.
        // Ensure Mass is not zero to prevent division by zero.
        if (Mass > 0.0f)
        {
            Acceleration = TotalForce / Mass;
        }
        else
        {
            Acceleration = Vector2.Zero; // Should not happen if Mass is properly initialized.
        }

        // --- 2. Update Velocity (Integration of Acceleration) ---
        // Simple Euler integration: v_new = v_old + a * dt
        Velocity += Acceleration * SimulationProperties.Instance.TimeStep;

        // --- 3. Update Position (Integration of Velocity) ---
        // Simple Euler integration: p_new = p_old + v_new * dt (or v_old * dt if using forward Euler)
        // Using v_new here is a common form of semi-implicit Euler, which can be more stable than forward Euler.
        Position += Velocity * SimulationProperties.Instance.TimeStep;

        // Note: The paper mentions using the Leap-Frog scheme (Eqn. 3.6).
        // Leap-Frog typically involves updating velocity at half-steps (t + dt/2)
        // and position at full steps (t + dt). This requires storing previous acceleration or half-step velocities.
        // For a first implementation, simple Euler is easier to start with.
        // If you encounter instability, switching to Leap-Frog or a predictor-corrector scheme (like velocity Verlet)
        // would be a natural next step.
    }

    public void CalculateDensity(SpatialHashGrid spatialHashGrid)
    {
        var neighbors = spatialHashGrid.GetNeighbors(Position, SimulationProperties.Instance.SmoothingKernelRadius);
        Density = 0.0f;

        foreach (var pJ in neighbors)
        {
            var rVec = Position - pJ.Position;
            var rSquared = rVec.Length;

            Density += (float)(pJ.Mass * SmoothingKernels.W_Poly6(rSquared, SimulationProperties.Instance.SmoothingKernelRadius));
        }
    }

    public void CalculatePressure()
    {
        Pressure = SimulationProperties.Instance.Stiffness * (Density - SimulationProperties.Instance.RestDensity);

        // avoid negative pressure
        if (Pressure < 0.0f)
        {
            Pressure = 0;
        }
    }

    public void CalculateForces(SpatialHashGrid spatialHashGrid)
    {
        var neighbors = spatialHashGrid.GetNeighbors(Position, SimulationProperties.Instance.SmoothingKernelRadius);

        // --- 1. Reset forces for the current step ---
        ForcePressure = Vector2.Zero;
        ForceViscosity = Vector2.Zero;
        TotalForce = Vector2.Zero;

        ForceExternal = SimulationProperties.Instance.Gravity * Mass; // Assign directly here. It will be added to TotalForce later.


        foreach (var p_j in neighbors)
        {
            if (this == p_j) continue; // Skip self-interaction for pairwise forces

            Vector2 rVec_ij = Position - p_j.Position; // Vector from neighbor j to this particle i
            // Ensure p_j.Density is not zero to prevent division by zero
            if (p_j.Density == 0.0f) continue;

            float commonPressureTerm = (Pressure + p_j.Pressure) / (2.0f * p_j.Density);
            Vector2 gradWSpiky = SmoothingKernels.GradientWspiky(rVec_ij, SimulationProperties.Instance.SmoothingKernelRadius);

            ForcePressure += -p_j.Mass * commonPressureTerm * gradWSpiky;
        }

        foreach (var p_j in neighbors)
        {
            if (this == p_j) continue; // Skip self-interaction for pairwise force

            Vector2 rVec_ij = Position - p_j.Position;
            float r_ij = rVec_ij.Length;
            // Ensure p_j.Density is not zero
            if (p_j.Density == 0.0f) continue;

            Vector2 velocityDifference = p_j.Velocity - Velocity;
            float laplacianWViscosity = SmoothingKernels.Laplacian_W_Viscosity(r_ij, SimulationProperties.Instance.SmoothingKernelRadius);

            ForceViscosity += SimulationProperties.Instance.ViscosityCoefficient * p_j.Mass *
                              (velocityDifference / p_j.Density) *
                              laplacianWViscosity;
        }

        SurfaceNormal = Vector2.Zero;
        ColorFieldLaplacian = 0.0f;

        // Sub-step 5.1: Calculate Color Field Gradient (Surface Normal `n_i`) (Eqn. 16, derived from Eqn. 15)
        // n = ∇cs = sum_j (m_j / rho_j * ∇W(r_i - r_j, h))
        foreach (var p_j in neighbors)
        {
            // Self-interaction usually included here for a smoother color field
            Vector2 rVec_ij = Position - p_j.Position;
            if (p_j.Density == 0.0f) continue;

            SurfaceNormal += p_j.Mass * (1.0f / p_j.Density) *
                             SmoothingKernels.Grad_W_Poly6(rVec_ij, SimulationProperties.Instance.SmoothingKernelRadius);
        }

        float surfaceNormalMagnitude = SurfaceNormal.Length;

        if (surfaceNormalMagnitude > SimulationProperties.Instance.SurfaceNormalThreshold)
        {
            // Sub-step 5.2: Calculate Color Field Laplacian (`nabla^2 c_S, i`)
            // ∇^2 cs = sum_j (m_j / rho_j * ∇^2W(r_i - r_j, h))
            foreach (var p_j in neighbors)
            {
                // Self-interaction usually included here
                Vector2 rVec_ij = Position - p_j.Position;
                float rSquared_ij = rVec_ij.LengthSquared;
                if (p_j.Density == 0.0f) continue;

                ColorFieldLaplacian += p_j.Mass * (1.0f / p_j.Density) *
                                       SmoothingKernels.Laplacian_W_Poly6(rSquared_ij, SimulationProperties.Instance.SmoothingKernelRadius);
            }

            // Sub-step 5.3: Calculate Surface Tension Force (Eqn. 19)
            // f_surface = -sigma * (nabla^2 c_S) * (n / |n|)
            ForceSurfaceTension = -SimulationProperties.Instance.SurfaceTensionCoefficient * ColorFieldLaplacian * (SurfaceNormal / surfaceNormalMagnitude);
        }

        TotalForce = ForcePressure + ForceViscosity + ForceSurfaceTension + ForceExternal;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            GL.DeleteVertexArray(_vertexArrayObject);
            GL.DeleteBuffer(_vertexBufferObject);
            // Don't dispose _shaderProgram here if it's shared by multiple renderables.
            // It should be disposed once globally when no longer needed.
            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~ParticleRenderable()
    {
        if (_disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! ParticleRenderable not disposed properly.");
        }
    }
}