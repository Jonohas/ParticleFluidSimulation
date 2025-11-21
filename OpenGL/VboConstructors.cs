using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Vector2 = OpenTK.Mathematics.Vector2;

namespace OpenGL;

public static class VboConstructors
{
    public static int GenerateBufferObject(float[] things)
    {
        // 1. Create VBO and upload data
        var vb = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vb);
        GL.BufferData(BufferTarget.ArrayBuffer, things.Length * sizeof(float), things, BufferUsageHint.StaticDraw);

        return vb;
    }

    public static int GenerateBufferObject(Matrix4[] things)
    {
        // 1. Create VBO and upload data
        var vb = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vb);
        unsafe
        {
            GL.BufferData(BufferTarget.ArrayBuffer, things.Length * sizeof(Matrix4), things, BufferUsageHint.StaticDraw);
        }

        return vb;
    }

    public static int GenerateBufferObject(Vector2[] things)
    {
        // 1. Create VBO and upload data
        var vb = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vb);
        GL.BufferData(BufferTarget.ArrayBuffer, things.Length * Vector2.SizeInBytes, things, BufferUsageHint.StaticDraw);

        return vb;
    }
}