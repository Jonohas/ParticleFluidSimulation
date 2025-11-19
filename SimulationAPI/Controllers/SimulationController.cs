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
        return Ok(SimulationProperties.Instance);
    }

    // New method to send a custom message via the pipe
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

    [HttpPut("smoothing-kernel-radius/{value}")]
    public IActionResult UpdateSmoothingKernelRadius(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { SmoothingKernelRadius = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("particle-radius/{value}")]
    public IActionResult UpdateParticleRadius(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { ParticleRadius = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("particle-mass/{value}")]
    public IActionResult UpdateParticleMass(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { ParticleMass = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("rest-density/{value}")]
    public IActionResult UpdateRestDensity(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { RestDensity = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("stiffness/{value}")]
    public IActionResult UpdateStiffness(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { Stiffness = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("viscosity-coefficient/{value}")]
    public IActionResult UpdateViscosityCoefficient(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { ViscosityCoefficient = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("surface-tension-coefficient/{value}")]
    public IActionResult UpdateSurfaceTensionCoefficient(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { SurfaceTensionCoefficient = value }.ToCsvString()}");
        return NoContent();
    }

    public class Test
    {
        public string Value { get; set; }
    }

    [HttpPut("gravity")]
    public IActionResult UpdateGravity([FromBody] Test test)
    {
        var split = test.Value.Split(';');
        var newValue = new Vector2(float.Parse(split[0]), float.Parse(split[1]));
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { Gravity = newValue }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("surface-normal-threshold/{value}")]
    public IActionResult UpdateSurfaceNormalThreshold(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { SurfaceNormalThreshold = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("particle-collision-damping/{value}")]
    public IActionResult UpdateParticleCollisionDamping(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { ParticleCollisionDamping = value }.ToCsvString()}");
        return NoContent();
    }

    [HttpPut("time-step/{value}")]
    public IActionResult UpdateTimeStep(float value)
    {
        _pipeServerService.EnqueueMessage($"UPDATE-SIMULATION-PROPERTIES:{new UpdateSimulationProperties() { TimeStep = value }.ToCsvString()}");
        return NoContent();
    }
}