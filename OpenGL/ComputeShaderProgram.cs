using OpenTK.Graphics.OpenGL4;

namespace OpenGL;

public class ComputeShaderProgram : ShaderProgramBase
{
    public ComputeShaderProgram(string shaderProgram) : base($"{shaderProgram}".GetHashCode())
    {
        string computerShaderSource = File.ReadAllText(shaderProgram);

        int computeShader = GL.CreateShader(ShaderType.ComputeShader);
        GL.ShaderSource(computeShader, computerShaderSource);
        GL.CompileShader(computeShader);
        CheckCompileErrors(computeShader, ShaderType.ComputeShader);

        GL.AttachShader(Handle, computeShader);
        GL.LinkProgram(Handle);
        CheckLinkErrors(Handle);

        GL.DetachShader(Handle, computeShader);
        GL.DeleteShader(computeShader);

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