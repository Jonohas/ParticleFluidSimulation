namespace FluidEngine;

public interface IRenderable : IDisposable
{
    // Method to set up all OpenGL buffers (VAO, VBO, EBO)
    // Takes the shader program because attribute locations (e.g., layout (location = 0)) are defined by the shader.
    void SetupOpenGLBuffers();

    // Method to draw the object
    void Draw();
}