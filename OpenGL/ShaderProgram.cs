using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

// Required for Vector2, Vector3, Vector4, Matrix4

namespace OpenGL;

public class ShaderProgram : ShaderProgramBase
{
    public string VertexPath;
    public string FragmentPath;

    public ShaderProgram(string vertexPath, string fragmentPath) : base($"{vertexPath}@@{fragmentPath}".GetHashCode())
    {
        VertexPath = vertexPath;
        FragmentPath = fragmentPath;
        string vertexShaderSource = File.ReadAllText(vertexPath);
        string fragmentShaderSource = File.ReadAllText(fragmentPath);

        int vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShader, vertexShaderSource);
        GL.CompileShader(vertexShader);
        CheckCompileErrors(vertexShader, ShaderType.VertexShader);

        int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShader, fragmentShaderSource);
        GL.CompileShader(fragmentShader);
        CheckCompileErrors(fragmentShader, ShaderType.FragmentShader);

        GL.AttachShader(Handle, vertexShader);
        GL.AttachShader(Handle, fragmentShader);
        GL.LinkProgram(Handle);
        CheckLinkErrors(Handle);

        GL.DetachShader(Handle, vertexShader);
        GL.DetachShader(Handle, fragmentShader);
        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);

        // Cache uniform locations
        // It's a good practice to activate the program before querying uniform locations
        // to ensure the driver has fully linked and optimized.
        GL.UseProgram(Handle);
        GL.GetProgram(Handle, GetProgramParameterName.ActiveUniforms, out int numberOfUniforms);

        for (int i = 0; i < numberOfUniforms; i++)
        {
            string name = GL.GetActiveUniform(Handle, i, out int size, out ActiveUniformType type);
            // GetActiveUniform might return an array uniform like "myArray[0]".
            // We strip the "[0]" to get the base name "myArray".
            int bracketIndex = name.IndexOf('[');
            if (bracketIndex != -1)
            {
                name = name.Substring(0, bracketIndex);
            }

            int location = GL.GetUniformLocation(Handle, name);
            if (location != -1) // -1 means uniform not found or optimized out
            {
                UniformLocations.TryAdd(name, location); // Use TryAdd to avoid adding duplicates if name already exists (e.g., for array uniforms)
            }
        }

        GL.UseProgram(0); // Unbind program
    }

}