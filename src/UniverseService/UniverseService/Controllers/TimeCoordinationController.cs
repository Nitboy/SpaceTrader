using Microsoft.AspNetCore.Mvc;
using UniverseService.Services;

namespace UniverseService.Controllers;

/// <summary>
/// REST API controller for time coordination and simulation control
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TimeCoordinationController : ControllerBase
{
    private readonly ITimeCoordinationService _timeCoordinationService;
    private readonly ILogger<TimeCoordinationController> _logger;

    public TimeCoordinationController(
        ITimeCoordinationService timeCoordinationService,
        ILogger<TimeCoordinationController> logger)
    {
        _timeCoordinationService = timeCoordinationService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current simulation tick information
    /// </summary>
    [HttpGet("current-tick")]
    public ActionResult<SimulationTickDto> GetCurrentTick()
    {
        var tick = _timeCoordinationService.CurrentTick;
        return Ok(new SimulationTickDto
        {
            TickId = tick.TickId,
            TickNumber = tick.TickNumber,
            SimulationTime = tick.SimulationTime,
            RealTime = tick.RealTime,
            TimeScale = tick.TimeScale,
            DeltaTime = tick.DeltaTime,
            ProcessingLatencyMs = tick.Performance.ProcessingLatency.TotalMilliseconds
        });
    }

    /// <summary>
    /// Pauses the simulation
    /// </summary>
    [HttpPost("pause")]
    public async Task<IActionResult> PauseSimulation()
    {
        try
        {
            await _timeCoordinationService.PauseSimulationAsync();
            _logger.LogInformation("Simulation paused via API request");
            return Ok(new { message = "Simulation paused successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to pause simulation");
            return StatusCode(500, new { error = "Failed to pause simulation" });
        }
    }

    /// <summary>
    /// Resumes the simulation with optional time scale
    /// </summary>
    [HttpPost("resume")]
    public async Task<IActionResult> ResumeSimulation([FromBody] ResumeSimulationRequest? request = null)
    {
        try
        {
            var timeScale = request?.TimeScale ?? 1.0;
            await _timeCoordinationService.ResumeSimulationAsync(timeScale);
            _logger.LogInformation("Simulation resumed via API request with time scale {TimeScale}", timeScale);
            return Ok(new { message = $"Simulation resumed with time scale {timeScale}" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resume simulation");
            return StatusCode(500, new { error = "Failed to resume simulation" });
        }
    }

    /// <summary>
    /// Sets the simulation time scale
    /// </summary>
    [HttpPost("time-scale")]
    public async Task<IActionResult> SetTimeScale([FromBody] SetTimeScaleRequest request)
    {
        try
        {
            await _timeCoordinationService.SetTimeScaleAsync(request.TimeScale);
            _logger.LogInformation("Time scale set to {TimeScale} via API request", request.TimeScale);
            return Ok(new { message = $"Time scale set to {request.TimeScale}" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set time scale");
            return StatusCode(500, new { error = "Failed to set time scale" });
        }
    }

    /// <summary>
    /// Gets time coordination status and health
    /// </summary>
    [HttpGet("status")]
    public ActionResult<TimeCoordinationStatusDto> GetStatus()
    {
        var tick = _timeCoordinationService.CurrentTick;
        return Ok(new TimeCoordinationStatusDto
        {
            IsRunning = tick.TickNumber > 0,
            CurrentTick = tick.TickNumber,
            TimeScale = tick.TimeScale,
            SimulationTime = tick.SimulationTime,
            RealTime = tick.RealTime,
            PerformanceMetrics = new PerformanceMetricsDto
            {
                ProcessingLatencyMs = tick.Performance.ProcessingLatency.TotalMilliseconds,
                ServiceSyncCount = tick.Performance.ServiceSyncCount
            }
        });
    }
}

/// <summary>
/// DTO for simulation tick information
/// </summary>
public record SimulationTickDto
{
    public string TickId { get; init; } = string.Empty;
    public long TickNumber { get; init; }
    public DateTime SimulationTime { get; init; }
    public DateTime RealTime { get; init; }
    public double TimeScale { get; init; }
    public double DeltaTime { get; init; }
    public double ProcessingLatencyMs { get; init; }
}

/// <summary>
/// Request DTO for resuming simulation
/// </summary>
public record ResumeSimulationRequest
{
    public double TimeScale { get; init; } = 1.0;
}

/// <summary>
/// Request DTO for setting time scale
/// </summary>
public record SetTimeScaleRequest
{
    public double TimeScale { get; init; }
}

/// <summary>
/// DTO for time coordination status
/// </summary>
public record TimeCoordinationStatusDto
{
    public bool IsRunning { get; init; }
    public long CurrentTick { get; init; }
    public double TimeScale { get; init; }
    public DateTime SimulationTime { get; init; }
    public DateTime RealTime { get; init; }
    public PerformanceMetricsDto PerformanceMetrics { get; init; } = new();
}

/// <summary>
/// DTO for performance metrics
/// </summary>
public record PerformanceMetricsDto
{
    public double ProcessingLatencyMs { get; init; }
    public int ServiceSyncCount { get; init; }
} 