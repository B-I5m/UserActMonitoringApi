namespace UserActMonitoringApi.DTOs;

public class UpdateUserActivityDto
{
    public int ActivityTypeId { get; set; }
    public string? Description { get; set; }
}