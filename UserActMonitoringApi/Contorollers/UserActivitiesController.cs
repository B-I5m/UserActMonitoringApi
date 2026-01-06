using Microsoft.AspNetCore.Mvc;
using UserActMonitoringApi.DTOs;
using UserActMonitoringApi.Services;
using Microsoft.Extensions.Logging;

namespace UserActMonitoringApi.Controllers;

[ApiController]
[Route("api/user-activities")]
public class UserActivitiesController : ControllerBase
{
    private readonly IUserActivityService _service;
    private readonly ILogger<UserActivitiesController> _logger;

    public UserActivitiesController(IUserActivityService service, ILogger<UserActivitiesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET /api/user-activities called");
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET /api/user-activities/{Id} called", id);
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            _logger.LogWarning("UserActivity {Id} not found", id);
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserActivityDto dto)
    {
        _logger.LogInformation("POST /api/user-activities called with {@Dto}", dto);
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserActivityDto dto)
    {
        _logger.LogInformation("PUT /api/user-activities/{Id} called with {@Dto}", id, dto);
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated)
        {
            _logger.LogWarning("UserActivity {Id} not found for update", id);
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("DELETE /api/user-activities/{Id} called", id);
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            _logger.LogWarning("UserActivity {Id} not found for delete", id);
            return NotFound();
        }

        return NoContent();
    }
}
