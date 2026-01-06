namespace UserActMonitoringApi.Entities;

public class ActivityType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<UserActivity> UserActivities { get; set; }
        = new List<UserActivity>();
}
