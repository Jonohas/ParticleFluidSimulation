using System.Globalization;
using OpenTK.Mathematics;

namespace Shared;

public class UpdateSimulationProperties()
{
    public float? SmoothingKernelRadius { get; set; }
    public float? ParticleRadius { get; set; }
    public float? ParticleMass { get; set; }
    public float? RestDensity { get; set; }
    public float? Stiffness { get; set; }
    public float? ViscosityCoefficient { get; set; }
    public float? SurfaceTensionCoefficient { get; set; }
    public Vector2? Gravity { get; set; }
    public float? SurfaceNormalThreshold { get; set; }
    public float? ParticleCollisionDamping { get; set; }
    public float? TimeStep { get; set; }

    public string ToCsvString()
    {
        var culture = CultureInfo.InvariantCulture; // Ensure dot for decimal separator

        // Helper to format nullable floats, or provide an empty string if null
        Func<float?, string> formatFloat = (f) => f?.ToString(culture) ?? string.Empty;
        // Helper to format nullable Vector2, or provide an empty string if null
        // Formatted as "X_val Y_val" or "X_val;Y_val" or just "X_val,Y_val" if the comma is okay
        // Given it's inside a CSV string, we'll format it like "X_val;Y_val" to avoid inner commas.
        Func<Vector2?, string> formatVector = (v) => v.HasValue ?
            $"{v.Value.X.ToString(culture)};{v.Value.Y.ToString(culture)}" : string.Empty;

        return string.Join(",",
            formatFloat(SmoothingKernelRadius),
            formatFloat(ParticleRadius),
            formatFloat(ParticleMass),
            formatFloat(RestDensity),
            formatFloat(Stiffness), // Assuming this is your 'k' from earlier discussions
            formatFloat(ViscosityCoefficient),
            formatFloat(SurfaceTensionCoefficient),
            formatVector(Gravity),
            formatFloat(SurfaceNormalThreshold),
            formatFloat(ParticleCollisionDamping),
            formatFloat(TimeStep)
        );
    }

    public static UpdateSimulationProperties FromCsvString(string csvString)
    {
        var values = csvString.Split(',');

        // Helper to safely parse a float from a string at a given index
        float? ParseFloat(int index)
        {
            if (index < values.Length && !string.IsNullOrWhiteSpace(values[index]))
            {
                if (float.TryParse(values[index], NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
                {
                    return result;
                }
                // If parsing fails for a non-empty string, you might want to log an error
                // Console.WriteLine($"Warning: Could not parse float from '{values[index]}' at index {index}");
            }

            return null; // Return null if index is out of bounds, string is empty/whitespace, or parsing fails
        }

        // Helper to safely parse a Vector2 from a string at a given index
        Vector2? ParseVector2(int index)
        {
            if (index < values.Length && !string.IsNullOrWhiteSpace(values[index]))
            {
                var vecParts = values[index].Split(';'); // Split by ';' as per ToCsvString format
                if (vecParts.Length == 2)
                {
                    if (float.TryParse(vecParts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                        float.TryParse(vecParts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                    {
                        return new Vector2(x, y);
                    }
                }
                // If parsing fails for a non-empty string, log an error
                // Console.WriteLine($"Warning: Could not parse Vector2 from '{values[index]}' at index {index}");
            }

            return null; // Return null if index is out of bounds, string is empty/whitespace, or parsing fails
        }

        return new UpdateSimulationProperties()
        {
            SmoothingKernelRadius = ParseFloat(0),
            ParticleRadius = ParseFloat(1),
            ParticleMass = ParseFloat(2),
            RestDensity = ParseFloat(3),
            Stiffness = ParseFloat(4),
            ViscosityCoefficient = ParseFloat(5),
            SurfaceTensionCoefficient = ParseFloat(6),
            Gravity = ParseVector2(7), // Use the Vector2-specific parser
            SurfaceNormalThreshold = ParseFloat(8),
            ParticleCollisionDamping = ParseFloat(9),
            TimeStep = ParseFloat(10)
        };
    }

    public void SetSimulationProperties()
    {
        // Get the singleton instance
        var simProps = SimulationProperties.Instance;

        // Update each property only if it's not null in this UpdateSimulationProperties object
        if (SmoothingKernelRadius.HasValue)
            simProps.UpdateSmoothingKernelRadius(SmoothingKernelRadius.Value);

        if (ParticleRadius.HasValue)
            simProps.UpdateParticleRadius(ParticleRadius.Value);

        if (ParticleMass.HasValue)
            simProps.UpdateParticleMass(ParticleMass.Value);

        if (RestDensity.HasValue)
            simProps.UpdateRestDensity(RestDensity.Value);

        if (Stiffness.HasValue)
            simProps.UpdateStiffness(Stiffness.Value);

        if (ViscosityCoefficient.HasValue)
            simProps.UpdateViscosityCoefficient(ViscosityCoefficient.Value);

        if (SurfaceTensionCoefficient.HasValue)
            simProps.UpdateSurfaceTensionCoefficient(SurfaceTensionCoefficient.Value);

        if (Gravity.HasValue)
            simProps.UpdateGravity(Gravity.Value); // Vector2 is a struct, .Value gets the actual Vector2

        if (SurfaceNormalThreshold.HasValue)
            simProps.UpdateSurfaceNormalThreshold(SurfaceNormalThreshold.Value);

        if (ParticleCollisionDamping.HasValue)
            simProps.UpdateParticleCollisionDamping(ParticleCollisionDamping.Value);

        if (TimeStep.HasValue)
            simProps.UpdateTimeStep(TimeStep.Value);
    }
};