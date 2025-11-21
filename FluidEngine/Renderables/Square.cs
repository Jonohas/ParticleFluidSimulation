// File: FluidSimulationEngine/Renderables/SquareRenderable.cs

using OpenGL;
using OpenTK.Graphics.OpenGL4;
using Shared;

namespace FluidEngine.Renderables; // New namespace for renderables

public class SquareRenderable : IRenderable
{
    private int _vertexBufferObject;
    private int _vertexArrayObject;
    private int _elementBufferObject;
    private readonly float[] _vertices;
    private readonly uint[] _indices;
    private readonly ShaderProgram _shaderProgram;
    private bool disposedValue = false;

    public SquareRenderable(ShaderProgram shaderProgram, float[] vertices, uint[] indices)
    {
        _shaderProgram = shaderProgram;
        _vertices = vertices;
        _indices = indices;
    }

    public void SetupOpenGLBuffers()
    {
        // 1. Create and bind VAO FIRST
        _vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayObject); // VAO is now active. All subsequent VBO/EBO binds and VertexAttribPointers will be stored.

        // 2. Create and bind VBO
        _vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

        // 3. Create and bind EBO (MUST be done while VAO is bound)
        _elementBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);

        // 4. Configure Vertex Attributes
        // Assuming your _vertices are just (x, y, z) 3 floats.
        // Corrected stride to 3 * sizeof(float).
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        // 5. Unbind VAO (this will store the configurations and unbind from active state)
        GL.BindVertexArray(0);
        // Explicitly unbind VBO/EBO for clarity
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
    }

    public void Draw()
    {
        _shaderProgram.Use(); // Use the shader program
        GL.BindVertexArray(_vertexArrayObject);
        GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            GL.DeleteVertexArray(_vertexArrayObject);
            GL.DeleteBuffer(_vertexBufferObject);
            GL.DeleteBuffer(_elementBufferObject);
            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~SquareRenderable()
    {
        if (disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! SquareRenderable not disposed properly.");
        }
    }
}