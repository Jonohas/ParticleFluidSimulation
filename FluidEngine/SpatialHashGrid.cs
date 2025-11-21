using FluidEngine.Renderables;
using OpenTK.Mathematics;
using Shared;

namespace FluidEngine;

public class SpatialHashGrid
{
    public Dictionary<Vector2i, List<ParticleRenderable>> Grid = new Dictionary<Vector2i, List<ParticleRenderable>>();
    private float _cellSize = SimulationProperties.Instance.SmoothingKernelRadius;

    private Vector2 _windowSize = WindowSettings.Instance.Size;

    private const int WindowSizeTolerance = 1;

    private Vector2i GetCellKey(Vector2 position)
    {
        CheckWindowSize();

        var horizontalCellCount = position.X / _cellSize;
        var verticalCellCount = position.Y / _cellSize;

        return new Vector2i((int)horizontalCellCount, (int)verticalCellCount);
    }

    public void ClearAndRebuild(List<ParticleRenderable> particles)
    {
        Grid.Clear();

        foreach (var particle in particles)
        {
            var cellKey = GetCellKey(particle.Position);

            if (!Grid.ContainsKey(cellKey))
            {
                Grid[cellKey] = new List<ParticleRenderable>();
            }

            Grid[cellKey].Add(particle);
        }
    }

    public List<ParticleRenderable> GetNeighbors(Vector2 position, float radius)
    {
        List<ParticleRenderable> neighbors = new List<ParticleRenderable>();
        Vector2i currentCellKey = GetCellKey(position);
        float radiusSquared = radius * radius; // Use squared distance for efficiency

        // Iterate over the current cell and its 8 surrounding cells
        // This forms a 3x3 block of cells
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                Vector2i neighborCellKey = new Vector2i(currentCellKey.X + dx, currentCellKey.Y + dy);

                // Check if this neighboring cell actually exists in our grid
                if (Grid.TryGetValue(neighborCellKey, out var cellParticles))
                {
                    // If the cell exists, iterate through its particles
                    foreach (var p in cellParticles)
                    {
                        // Perform a precise distance check, as the cell might contain
                        // particles that are outside the exact 'radius' circle,
                        // but within the square cell bounds.
                        Vector2 diff = p.Position - position;
                        if (diff.LengthSquared <= radiusSquared)
                        {
                            neighbors.Add(p);
                        }
                    }
                }
            }
        }
        return neighbors;
    }
    
    

    private void CheckWindowSize()
    {
        var windowSize = WindowSettings.Instance.Size;
        if (Math.Abs(windowSize.X - _windowSize.X) < WindowSizeTolerance && Math.Abs(windowSize.Y - _windowSize.Y) < WindowSizeTolerance) return;
        _windowSize = new Vector2(windowSize.X, windowSize.Y);
    }
}