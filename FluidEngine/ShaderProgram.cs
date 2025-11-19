using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

// Required for Vector2, Vector3, Vector4, Matrix4

namespace FluidEngine;

public class ShaderProgram : IDisposable
{
    public int Handle { get; private set; }
    private readonly Dictionary<string, int> _uniformLocations;
    private bool disposedValue = false;
    public string VertexPath;
    public string FragmentPath;

    public ShaderProgram(string vertexPath, string fragmentPath)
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

        Handle = GL.CreateProgram();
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
        _uniformLocations = new Dictionary<string, int>();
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
                _uniformLocations.TryAdd(name, location); // Use TryAdd to avoid adding duplicates if name already exists (e.g., for array uniforms)
            }
        }
        GL.UseProgram(0); // Unbind program
    }

    public void Use()
    {
        GL.UseProgram(Handle);
    }

    public int GetUniformLocation(string name)
    {
        if (_uniformLocations.TryGetValue(name, out int location))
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

    private void CheckCompileErrors(int shader, ShaderType type)
    {
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetShaderInfoLog(shader);
            Console.WriteLine($"ERROR::SHADER::COMPILATION_FAILED of type {type}\n{infoLog}");
        }
    }

    private void CheckLinkErrors(int program)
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
        if (!disposedValue)
        {
            GL.DeleteProgram(Handle);
            disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~ShaderProgram()
    {
        if (disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! ShaderProgram not disposed properly.");
        }
    }
}