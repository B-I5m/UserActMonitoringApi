namespace UserActMonitoringApi.DTOs;

public class UserActivityDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ActivityType { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}