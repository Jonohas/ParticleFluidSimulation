namespace FluidEngine;


public sealed class ShaderStore : IDisposable
{
    // 1. Private static instance variable
    private static readonly Lazy<ShaderStore> _lazyInstance =
        new Lazy<ShaderStore>(() => new ShaderStore());

    // 2. Public static property to access the instance
    public static ShaderStore Instance => _lazyInstance.Value;

    private readonly List<ShaderProgram> _shaderPrograms = new List<ShaderProgram>();
    private bool _disposed = false;

    public ShaderStore()
    {
    }

    public void AddShaderObject(ShaderProgram shaderProgram)
    {
        _shaderPrograms.Add(shaderProgram);
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public ShaderProgram GetOrCreateShader(string vertexPath, string fragmentPath)
    {
        // Simple check: In a real app, you might hash the paths or store by name
        var existingShader = _shaderPrograms.FirstOrDefault(s =>
            s.VertexPath == vertexPath && s.FragmentPath == fragmentPath && s.Handle != 0);

        if (existingShader != null)
        {
            return existingShader;
        }

        ShaderProgram newShader = new ShaderProgram(vertexPath, fragmentPath);
        _shaderPrograms.Add(newShader);
        return newShader;
    }

    protected void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            foreach (var item in _shaderPrograms)
            {
                item.Dispose(); // Call Dispose on each item
            }

            _shaderPrograms.Clear(); // Clear the list after disposing
        }

        _disposed = true;
    }

    ~ShaderStore()
    {
        Dispose(false);
    }
}