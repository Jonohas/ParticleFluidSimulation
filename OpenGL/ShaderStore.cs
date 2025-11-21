namespace OpenGL;


public sealed class ShaderStore : IDisposable
{
    // 1. Private static instance variable
    private static readonly Lazy<ShaderStore> _lazyInstance =
        new Lazy<ShaderStore>(() => new ShaderStore());

    // 2. Public static property to access the instance
    public static ShaderStore Instance => _lazyInstance.Value;

    private readonly List<ShaderProgramBase> _ShaderProgramBases = new List<ShaderProgramBase>();
    private bool _disposed = false;

    public ShaderStore()
    {
    }

    public void AddShaderObject(ShaderProgramBase ShaderProgramBase)
    {
        _ShaderProgramBases.Add(ShaderProgramBase);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public ShaderProgramBase? GetShader(int shaderHash)
    {
        // Simple check: In a real app, you might hash the paths or store by name
        return _ShaderProgramBases.FirstOrDefault(s =>
            s.ShaderSourceHash == shaderHash && s.Handle != 0);
    }

    public int GetShaderHashCode(string shaderPath)
    {
        return shaderPath.GetHashCode();
    }

    public int GetShaderHashCode(string[] shaderPaths)
    {
        return GetShaderHashCode(string.Join("@@", shaderPaths));
    }

    protected void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            foreach (var item in _ShaderProgramBases)
            {
                item.Dispose(); // Call Dispose on each item
            }

            _ShaderProgramBases.Clear(); // Clear the list after disposing
        }

        _disposed = true;
    }

    ~ShaderStore()
    {
        Dispose(false);
    }
}