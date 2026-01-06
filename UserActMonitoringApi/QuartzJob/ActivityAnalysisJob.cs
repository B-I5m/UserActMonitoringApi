using Quartz;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using UserActMonitoringApi.Data;

public class ActivityAnalysisJob : IJob
{
    private readonly AppDbContext _context;
    private readonly ILogger<ActivityAnalysisJob> _logger;

    public ActivityAnalysisJob(AppDbContext context, ILogger<ActivityAnalysisJob> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("ActivityAnalysisJob started at {Time}", startTime);

        try
        {
            var lastDay = DateTime.UtcNow.AddDays(-1);
            var stats = await _context.UserActivities
                .Where(a => a.CreatedAt >= lastDay)
                .Include(a => a.ActivityType)
                .GroupBy(a => a.ActivityType.Name)
                .Select(g => new
                {
                    ActivityType = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            foreach (var stat in stats)
            {
                _logger.LogInformation("ActivityType {ActivityType}: {Count} actions", stat.ActivityType, stat.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during ActivityAnalysisJob execution");
        }

        var endTime = DateTime.UtcNow;
        _logger.LogInformation("ActivityAnalysisJob finished at {Time}, duration {Duration}ms",
            endTime, (endTime - startTime).TotalMilliseconds);
    }
}