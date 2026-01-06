using UserActMonitoringApi.Entities;

public class UserActivity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ActivityTypeId { get; set; }
    public ActivityType ActivityType { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}