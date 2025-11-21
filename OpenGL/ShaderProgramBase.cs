using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace OpenGL;

public abstract class ShaderProgramBase : IDisposable
{
    public int Handle { get; set; }
    private bool _disposedValue = false;
    protected readonly Dictionary<string, int> UniformLocations;
    public int ShaderSourceHash { get; private set; }

    public ShaderProgramBase(int shaderSourceHash)
    {
        UniformLocations = new Dictionary<string, int>();
        Handle = GL.CreateProgram();
        ShaderSourceHash = shaderSourceHash;
    }

    public void Use()
    {
        GL.UseProgram(Handle);
    }

    public int GetUniformLocation(string name)
    {
        if (UniformLocations.TryGetValue(name, out int location))
        {
            return location;
        }

        // It's generally better to return -1 and let the caller decide,
        // or print a warning, rather than throwing an exception for optimized-out uniforms.
        // For debugging, throwing might be useful.
        // For production, a warning is often sufficient as missing uniforms are common
        // if they're not used in the final compiled shader.
        Console.WriteLine($"Warning: Uniform '{name}' not found or optimized out in shader program {Handle}.");
        return -1;
    }

    /// <summary>
    /// Sets a uniform float value.
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The float value to set.</param>
    public void SetUniform(string name, float value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform1(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform float value.
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The float value to set.</param>
    public void SetUniform(string name, double value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform1(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform integer value.
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The integer value to set.</param>
    public void SetUniform(string name, int value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform1(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform boolean value (represented as an integer in GLSL).
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The boolean value to set.</param>
    public void SetUniform(string name, bool value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform1(location, value ? 1 : 0);
        }
    }

    /// <summary>
    /// Sets a uniform 2D vector (vec2).
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The Vector2 value to set.</param>
    public void SetUniform(string name, Vector2 value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform2(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform 3D vector (vec3).
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The Vector3 value to set.</param>
    public void SetUniform(string name, Vector3 value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform3(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform 4D vector (vec4).
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The Vector4 value to set.</param>
    public void SetUniform(string name, Vector4 value)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.Uniform4(location, value);
        }
    }

    /// <summary>
    /// Sets a uniform 4x4 matrix (mat4).
    /// </summary>
    /// <param name="name">The name of the uniform variable in the shader.</param>
    /// <param name="value">The Matrix4 value to set.</param>
    /// <param name="transpose">Whether to transpose the matrix (defaults to false).</param>
    public void SetUniform(string name, Matrix4 value, bool transpose = false)
    {
        int location = GetUniformLocation(name);
        if (location != -1)
        {
            GL.UniformMatrix4(location, transpose, ref value);
        }
    }

    // You might want to add overloads for arrays of these types if needed (e.g., UniformMatrix4fv)

    protected void CheckCompileErrors(int shader, ShaderType type)
    {
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetShaderInfoLog(shader);
            Console.WriteLine($"ERROR::SHADER::COMPILATION_FAILED of type {type}\n{infoLog}");
        }
    }

    protected void CheckLinkErrors(int program)
    {
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetProgramInfoLog(program);
            Console.WriteLine($"ERROR::SHADER_PROGRAM::LINKING_FAILED\n{infoLog}");
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            GL.DeleteProgram(Handle);
            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~ShaderProgramBase()
    {
        if (_disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! ShaderProgramBase not disposed properly.",  nameof(ShaderProgramBase));
        }
    }
}