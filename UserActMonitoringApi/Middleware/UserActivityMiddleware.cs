using System.Security.Claims;
using UserActMonitoringApi.Services;

namespace UserActMonitoringApi.Middleware;

public class UserActivityMiddleware
{
    private readonly RequestDelegate _next;

    public UserActivityMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IUserActivityService activityService)
    {
        await _next(context);

        if (!context.User.Identity?.IsAuthenticated ?? true)
            return;

        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return;

        int userId = int.Parse(userIdClaim.Value);

        string activityType = context.Request.Method switch
        {
            "POST" => "Create",
            "PUT" => "Update",
            "DELETE" => "Delete",
            _ => "View"
        };

        string description =
            $"{context.Request.Method} {context.Request.Path}";

        await activityService.LogAsync(
            userId,
            activityType,
            description
        );
    }
}
