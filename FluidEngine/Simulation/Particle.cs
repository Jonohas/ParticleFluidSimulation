
using OpenTK.Mathematics;
using Shared.Properties;

namespace FluidEngine.Simulation;

public class Particle
{
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public float Radius  { get; set; }
    public float Mass { get; set; }
    public float Density { get; set; }
    public Vector2 PressureGradient { get; set; } = Vector2.Zero;
    public Vector2 Acceleration { get; set; } = Vector2.Zero;

    public Particle(Vector2 position, Vector2 velocity, float radius)
    {
        Position = position;
        Velocity = velocity;
        Radius = radius;
        Mass = SimulationProperties.Instance.ParticleMass;
    }

    public void CalculateDensity(SpatialGrid spatialHashGrid)
    {
        var neighbors = spatialHashGrid.GetNeighbors(this);
        var d = 0.0f;

        foreach (var pJ in neighbors)
        {
            var dst = (pJ.Position - Position).Length;
            var influence = SmoothingKernels.SmoothingKernel(dst);

            d += (float)(pJ.Mass * influence);
        }

        Density = d;
    }

    public void CalculatePressureForce(SpatialGrid spatialHashGrid)
    {
        var neighbors = spatialHashGrid.GetNeighbors(this);
        PressureGradient = Vector2.Zero;

        foreach (var neighbor in neighbors)
        {
            if (Position == neighbor.Position) continue;

            var offset = neighbor.Position - Position;
            var dst = offset.Length;
            var dir = dst == 0 ? GetRandomDirection() : offset / dst;

            var slope = (float)SmoothingKernels.SmoothingKernelDerivative(dst);
            var sharedPressure = CalculateSharedPressure(neighbor);
            PressureGradient += sharedPressure * dir * slope * Mass / neighbor.Density;
        }
    }

    public float CalculateSharedPressure(Particle particle)
    {
        float pa = ConvertDensityToPressure();
        float pb = particle.ConvertDensityToPressure();

        return (pa + pb) / 2;
    }

    public static Vector2 GetRandomDirection()
    {
        var theta = Random.Shared.NextDouble() * MathHelper.TwoPi;
        return new Vector2((float)Math.Cos(theta), (float)Math.Sin(theta));
    }

    public float ConvertDensityToPressure()
    {
        float densityError = Density - SimulationProperties.Instance.TargetDensity;
        float pressure = densityError * SimulationProperties.Instance.PressureMultiplier;

        return pressure;
    }
}