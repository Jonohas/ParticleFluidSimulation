using OpenGL;
using OpenTK.Graphics.OpenGL4;
using Shared;

namespace FluidEngine.Renderables; // New namespace for renderables

public class TriangleRenderable : IRenderable
{
    private int _vertexArrayObject;
    private int _vertexBufferObject;
    private readonly float[] _vertices;
    private readonly ShaderProgram _shaderProgram; // Store reference to the shader
    private bool disposedValue = false;

    public TriangleRenderable(ShaderProgram shaderProgram, float[] vertices)
    {
        _shaderProgram = shaderProgram; // Store the provided shader program
        _vertices = vertices;
    }

    public void SetupOpenGLBuffers()
    {
        // 1. Create VBO and upload data
        _vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

        // 2. Create VAO and configure attributes
        _vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(_vertexArrayObject);

        // Bind VBO inside VAO configuration
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);

        // Configure position attribute (layout (location = 0) in shader.vert)
        // Each vertex is 3 floats (x, y, z)
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        // 3. Unbind VAO (this will also unbind the VBO from GL.ArrayBuffer target)
        GL.BindVertexArray(0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0); // Explicitly unbind VBO too for clarity
    }

    public void Draw()
    {
        _shaderProgram.Use(); // Use the shader program associated with THIS renderable
        GL.BindVertexArray(_vertexArrayObject);
        GL.DrawArrays(PrimitiveType.Triangles, 0, _vertices.Length / 3);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            GL.DeleteVertexArray(_vertexArrayObject);
            GL.DeleteBuffer(_vertexBufferObject);
            // Don't dispose _shaderProgram here if it's shared by multiple renderables.
            // It should be disposed once globally when no longer needed.
            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~TriangleRenderable()
    {
        if (disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! TriangleRenderable not disposed properly.");
        }
    }
}