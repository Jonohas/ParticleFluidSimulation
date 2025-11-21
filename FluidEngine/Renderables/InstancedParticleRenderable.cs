using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Shared;

namespace FluidEngine.Renderables;

public class InstancedParticleRenderable : IRenderable
{
    private int _vertexArrayObject;
    private int _vertexBufferObject;
    private int _instanceVertexBufferObject;
    private bool _disposedValue = false;
    private ShaderProgram ShaderProgram { get; set; }

    private Vector2[] _instanceOffsets; // HIGHLIGHT: Data for instance-specific attributes
    private int _instanceCount;

    private readonly float[] _quadVertices = {
        // Positions for a fullscreen quad (or a unit quad that gets scaled)
        -1.0f, -1.0f, // Bottom-left
        1.0f, -1.0f, // Bottom-right
        1.0f,  1.0f, // Top-right
        -1.0f,  1.0f  // Top-left
    };

    public InstancedParticleRenderable(ShaderProgram shaderProgram, Vector2[] offsets, int instanceCount)
    {
        _instanceOffsets = offsets;
        _instanceCount = instanceCount;
        ShaderProgram = shaderProgram;
        SetupOpenGLBuffers();
    }

    public void SetupOpenGLBuffers()
    {
        _vertexArrayObject = VaoConstructors.GenerateVertexArrayObject();
        _vertexBufferObject = VboConstructors.GenerateBufferObject(_quadVertices);
        _instanceVertexBufferObject = VboConstructors.GenerateBufferObject(_instanceOffsets);

        // --- per-vertex data ---
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        // --- per-instance data ---
        GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVertexBufferObject);
        GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 2 * sizeof(float), 0);
        GL.EnableVertexAttribArray(1);

        GL.VertexAttribDivisor(1, 1);

        GL.BindVertexArray(0); // Unbind VAO
    }

    // In InstancedParticleRenderable class:
    public void UpdateInstanceOffsets(Vector2[] newOffsets)
    {
        _instanceOffsets = newOffsets;
        _instanceCount = newOffsets.Length;

        GL.BindBuffer(BufferTarget.ArrayBuffer, _instanceVertexBufferObject);

        GL.BufferSubData(
            BufferTarget.ArrayBuffer,
            IntPtr.Zero,
            _instanceOffsets.Length * Vector2.SizeInBytes,
            _instanceOffsets
        );

        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }

    public void Draw()
    {
        ShaderProgram.Use();

        GL.BindVertexArray(_vertexArrayObject);

        ShaderProgram.SetUniform("u_screenSize", WindowSettings.Instance.Size);
        ShaderProgram.SetUniform("u_particleRadius", SimulationProperties.Instance.ParticleRadius);

        GL.DrawArraysInstanced(PrimitiveType.TriangleFan, 0, _quadVertices.Length / 2, _instanceCount);

        GL.BindVertexArray(0);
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

    ~InstancedParticleRenderable()
    {
        if (_disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! ParticleRenderable not disposed properly.");
        }
    }
}