using OpenTK.Graphics.OpenGL4;

namespace OpenGL;

public static class VaoConstructors
{
    public static int GenerateVertexArrayObject()
    {
        var vao = GL.GenVertexArray();
        GL.BindVertexArray(vao);
        return vao;
    }
}