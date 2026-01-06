using Microsoft.AspNetCore.Mvc;
using UserActMonitoringApi.DTOs;
using UserActMonitoringApi.Services;
using Microsoft.Extensions.Logging;

namespace UserActMonitoringApi.Controllers;

[ApiController]
[Route("api/activity-types")]
public class ActivityTypesController : ControllerBase
{
    private readonly IActivityTypeService _service;
    private readonly ILogger<ActivityTypesController> _logger;

    public ActivityTypesController(IActivityTypeService service, ILogger<ActivityTypesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET /api/activity-types called");
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET /api/activity-types/{Id} called", id);
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            _logger.LogWarning("ActivityType {Id} not found", id);
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] string name)
    {
        _logger.LogInformation("POST /api/activity-types called with Name={Name}", name);
        var result = await _service.CreateAsync(name);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] string name)
    {
        _logger.LogInformation("PUT /api/activity-types/{Id} called with Name={Name}", id, name);
        var updated = await _service.UpdateAsync(id, name);
        if (!updated)
        {
            _logger.LogWarning("ActivityType {Id} not found for update", id);
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("DELETE /api/activity-types/{Id} called", id);
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            _logger.LogWarning("ActivityType {Id} not found for delete", id);
            return NotFound();
        }

        return NoContent();
    }
}
