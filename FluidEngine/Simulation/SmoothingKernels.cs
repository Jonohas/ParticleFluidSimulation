using OpenTK.Mathematics;
using Shared.Properties;

namespace FluidEngine.Simulation;

public static class SmoothingKernels
{

    public static double SmoothingKernel(float dst)
    {
        var radius = SimulationProperties.Instance.SmoothingKernelRadius;
        var volume = Math.PI * Math.Pow(radius, 8) / 4;
        var value = Math.Max(0, radius * radius - dst * dst);
        return value * value * value / volume;
    }

    public static double SmoothingKernelDerivative(float dst)
    {
        var radius = SimulationProperties.Instance.SmoothingKernelRadius;

        if (dst >= radius) return 0;

        var f = Math.Pow(radius, 2) - Math.Pow(dst, 2);
        var scale = -24 / (Math.PI * Math.Pow(radius, 8));
        return scale * dst * Math.Pow(f, 2);
    }

}