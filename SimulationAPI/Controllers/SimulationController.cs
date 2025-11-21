using Microsoft.AspNetCore.Mvc;
using Shared;
using Vector2 = OpenTK.Mathematics.Vector2;

namespace WebApplication1.Controllers;

[ApiController]
[Route("[controller]")]
public class SimulationController : ControllerBase
{
    private readonly NamedPipeServerService _pipeServerService;

    public SimulationController(NamedPipeServerService pipeServerService)
    {
        _pipeServerService = pipeServerService;
    }

    [HttpGet]
    public ActionResult<SimulationProperties> Get()
    {
        // Keeping the Get endpoint as requested, even if not used by the React app currently
        return Ok(SimulationProperties.Instance);
    }

    [HttpPost("send-pipe-message")]
    public IActionResult SendPipeMessage([FromBody] string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return BadRequest("Message cannot be empty.");
        }

        _pipeServerService.EnqueueMessage(message);
        return Ok($"Message '{message}' enqueued for sending via pipe.");
    }

    [HttpPut] // Single PUT endpoint for updating all properties
    public IActionResult UpdateSimulation([FromBody] UpdateSimulationPropertiesDto updateDto)
    {
        // Only enqueue messages for properties that are not null in the DTO,
        // indicating they were explicitly sent by the client for update.
        // This allows partial updates.

        // Note: For actual application, you would typically apply these changes
        // to SimulationProperties.Instance (or a service managing it) and then
        // send the update messages, ensuring your central state is consistent.
        // For this example, we directly enqueue messages based on the DTO.

        var updateProperties = new UpdateSimulationProperties();
        var hasUpdates = false;

        if (updateDto.SmoothingKernelRadius.HasValue)
        {
            updateProperties.SmoothingKernelRadius = updateDto.SmoothingKernelRadius.Value;
            hasUpdates = true;
        }
        if (updateDto.ParticleRadius.HasValue)
        {
            updateProperties.ParticleRadius = updateDto.ParticleRadius.Value;
            hasUpdates = true;
        }
        if (updateDto.ParticleMass.HasValue)
        {
            updateProperties.ParticleMass = updateDto.ParticleMass.Value;
            hasUpdates = true;
        }
        if (updateDto.RestDensity.HasValue)
        {
            updateProperties.RestDensity = updateDto.RestDensity.Value;
            hasUpdates = true;
        }
        if (updateDto.Stiffness.HasValue)
        {
            updateProperties.Stiffness = updateDto.Stiffness.Value;
            hasUpdates = true;
        }
        if (updateDto.ViscosityCoefficient.HasValue)
        {
            updateProperties.ViscosityCoefficient = updateDto.ViscosityCoefficient.Value;
            hasUpdates = true;
        }
        if (updateDto.SurfaceTensionCoefficient.HasValue)
        {
            updateProperties.SurfaceTensionCoefficient = updateDto.SurfaceTensionCoefficient.Value;
            hasUpdates = true;
        }
        if (!string.IsNullOrEmpty(updateDto.Gravity))
        {
            var split = updateDto.Gravity.Split(';');
            if (split.Length == 2 && float.TryParse(split[0], out float x) && float.TryParse(split[1], out float y))
            {
                updateProperties.Gravity = new Vector2(x, y);
                hasUpdates = true;
            }
            else
            {
                return BadRequest("Invalid gravity format. Expected 'x;y'.");
            }
        }
        if (updateDto.SurfaceNormalThreshold.HasValue)
        {
            updateProperties.SurfaceNormalThreshold = updateDto.SurfaceNormalThreshold.Value;
            hasUpdates = true;
        }
        if (updateDto.ParticleCollisionDamping.HasValue)
        {
            updateProperties.ParticleCollisionDamping = updateDto.ParticleCollisionDamping.Value;
            hasUpdates = true;
        }
        if (updateDto.TimeStep.HasValue)
        {
            updateProperties.TimeStep = updateDto.TimeStep.Value;
            hasUpdates = true;
        }

        if (hasUpdates)
        {
            _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{updateProperties.ToCsvString()}");
            return NoContent();
        }

        return BadRequest("No valid properties provided for update.");
    }
}

public class UpdateSimulationPropertiesDto
{
    public float? SmoothingKernelRadius { get; set; }
    public float? ParticleRadius { get; set; }
    public float? ParticleMass { get; set; }
    public float? RestDensity { get; set; }
    public float? Stiffness { get; set; }
    public float? ViscosityCoefficient { get; set; }
    public float? SurfaceTensionCoefficient { get; set; }
    public string? Gravity { get; set; } // Keep as string for "x;y" input
    public float? SurfaceNormalThreshold { get; set; }
    public float? ParticleCollisionDamping { get; set; }
    public float? TimeStep { get; set; }
}