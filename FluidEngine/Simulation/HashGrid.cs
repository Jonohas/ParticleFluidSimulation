using OpenTK.Mathematics;
using Shared.Properties;

namespace FluidEngine.Simulation;

public class SpatialGrid
{
    public List<Vector2i> SpatialLookup = new List<Vector2i>();
    private Dictionary<int, int> StartIndices = new Dictionary<int, int>();

    private Vector2i _cellGrid;
    private Vector2 _windowSize = WindowProperties.Instance.Size;
    private readonly int _numParticles;
    private readonly List<Particle> _particles;
    private float _cellSize = 20;

    private static readonly Vector2i[] cellOffsets = [
        new Vector2i(-1, 1),
        new Vector2i(0, 1),
        new Vector2i(1, 1),

        new Vector2i(-1, 0),
        new Vector2i(0, 0),
        new Vector2i(1, 0),

        new Vector2i(-1, -1),
        new Vector2i(0, -1),
        new Vector2i(1, -1),
    ];

    public SpatialGrid(List<Particle> particles)
    {
        _particles =  particles;
        _numParticles = particles.Count;
        _cellGrid = new Vector2i((int)(_windowSize.X / _cellSize), (int)(_windowSize.Y / _cellSize));

        for (int i = 0; i < particles.Count; i++)
        {
            StartIndices.Add(i, int.MaxValue);
        }
    }

    private Vector2i CalculateCellCoordinate(Vector2 particlePosition)
    {
        return new Vector2i((int)(particlePosition.X / _windowSize.X * _cellGrid.X), (int)(particlePosition.Y / _windowSize.Y * _cellGrid.Y));
    }

    private int GetCellHash(Vector2i cellPosition)
    {
        return ((cellPosition.X * 15823) + (cellPosition.Y * 9737333)) % SpatialLookup.Count;
    }

    public void ClearAndRebuild(List<Particle> particles)
    {
        ResetSpacialLookup();

        Parallel.For(0, particles.Count, i =>
        {
            var cellCoordinate = CalculateCellCoordinate(particles[i].Position);
            SpatialLookup[i] = new Vector2i(i, GetCellHash(cellCoordinate));
            StartIndices[i] = int.MaxValue;
        });

        SpatialLookup.Sort((a, b) => a.Y.CompareTo(b.Y));

        Parallel.For(0, particles.Count, i =>
        {
            var key = SpatialLookup[i].Y;
            var prevKey = i == 0 ? int.MaxValue : SpatialLookup[i - 1].Y;
            if (key != prevKey)
            {
                StartIndices[key] = i;
            }
        });
    }

    private void ResetSpacialLookup()
    {
        SpatialLookup.Clear();
        for (int i = 0; i < _numParticles; i++)
        {
            SpatialLookup.Add(new Vector2i(i, 0));
        }
    }

    public List<Particle> GetNeighbors(Particle particle)
    {
        var neighbors = new List<Particle>();
        var cellCoord = CalculateCellCoordinate(particle.Position);
        var sqrRadius = _cellSize * _cellSize; // _cellSize is the Smoothing Radius

        foreach (var cellOffset in cellOffsets)
        {
            var newCoord = cellCoord + cellOffset;
            var key = GetCellHash(newCoord);
            var cellStartKey = StartIndices[key];

            for (var i = cellStartKey; i < SpatialLookup.Count; i++)
            {
                if (SpatialLookup[i].Y == cellStartKey) break;

                var particleIndex =  SpatialLookup[i].X;
                var sqrDst = (_particles[particleIndex].Position - particle.Position).LengthSquared;

                if (sqrDst <= sqrRadius)
                {
                    neighbors.Add(_particles[particleIndex]);
                }
            }
        }

        return neighbors;
    }

}