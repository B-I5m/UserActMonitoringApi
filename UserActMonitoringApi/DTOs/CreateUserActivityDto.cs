namespace UserActMonitoringApi.DTOs;

public class CreateUserActivityDto
{
    public int UserId { get; set; }
    public int ActivityTypeId { get; set; }
    public string? Description { get; set; }
}
