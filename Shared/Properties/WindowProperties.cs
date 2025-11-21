using OpenTK.Mathematics;

// For Vector2

namespace Shared.Properties;

/// <summary>
/// Singleton class to store and provide the current window/viewport size.
/// </summary>
public sealed class WindowProperties : Singleton<WindowProperties>
{

    // Private constructor to prevent direct instantiation
    private WindowProperties()
    {
        // Initialize with default values, which should be updated later
        // It's good practice to set a reasonable initial size.
        Size = new Vector2(800.0f, 600.0f);
    }

    /// <summary>
    /// Gets or sets the current window/viewport size in pixels.
    /// </summary>
    public Vector2 Size { get; private set; }

    /// <summary>
    /// Gets the width of the window/viewport.
    /// </summary>
    public float Width => Size.X;

    /// <summary>
    /// Gets the height of the window/viewport.
    /// </summary>
    public float Height => Size.Y;

    /// <summary>
    /// Updates the window size.
    /// </summary>
    /// <param name="width">The new width.</param>
    /// <param name="height">The new height.</param>
    public void UpdateSize(float width, float height)
    {
        Size = new Vector2(width, height);
    }

    /// <summary>
    /// Updates the window size.
    /// </summary>
    /// <param name="newSize">The new size as a Vector2i.</param>
    public void UpdateSize(Vector2i newSize)
    {
        Size = new Vector2(newSize.X, newSize.Y);
    }
}