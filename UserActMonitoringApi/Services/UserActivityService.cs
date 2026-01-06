using UserActMonitoringApi.Data;
using UserActMonitoringApi.DTOs;
using UserActMonitoringApi.Entities;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace UserActMonitoringApi.Services;

public class UserActivityService : IUserActivityService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly ILogger<UserActivityService> _logger;

    private const string CacheKey = "all_user_activities";

    public UserActivityService(AppDbContext context, IMapper mapper, IMemoryCache cache, ILogger<UserActivityService> logger)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
    }

    
    public async Task LogAsync(int userId, string activityTypeName, string? description = null)
    {
        try
        {
            var activityType = await _context.ActivityTypes.FirstOrDefaultAsync(x => x.Name == activityTypeName);
            if (activityType == null) return;

            var activity = new UserActivity
            {
                UserId = userId,
                ActivityTypeId = activityType.Id,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.UserActivities.Add(activity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Activity created: {@Activity}", new { activity.Id, activityType.Name, activity.UserId });
            _cache.Remove(CacheKey); // очищаем кэш после создания
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging activity for UserId {UserId}", userId);
        }
    }

    public async Task<IEnumerable<UserActivityDto>> GetAllAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out IEnumerable<UserActivityDto> activities))
        {
            var list = await _context.UserActivities
                .Include(x => x.ActivityType)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            activities = _mapper.Map<IEnumerable<UserActivityDto>>(list);
            _cache.Set(CacheKey, activities, TimeSpan.FromMinutes(5));
        }

        return activities;
    }


    public async Task<UserActivityDto?> GetByIdAsync(int id)
    {
        var entity = await _context.UserActivities
            .Include(x => x.ActivityType)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity == null ? null : _mapper.Map<UserActivityDto>(entity);
    }

 
    public async Task<UserActivityDto> CreateAsync(CreateUserActivityDto dto)
    {
        var entity = new UserActivity
        {
            UserId = dto.UserId,
            ActivityTypeId = dto.ActivityTypeId,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserActivities.Add(entity);
        await _context.SaveChangesAsync();

        await _context.Entry(entity).Reference(x => x.ActivityType).LoadAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("Activity created via CreateAsync: {@Activity}", new { entity.Id, entity.ActivityTypeId, entity.UserId });

        return _mapper.Map<UserActivityDto>(entity);
    }

   
    public async Task<bool> UpdateAsync(int id, UpdateUserActivityDto dto)
    {
        var entity = await _context.UserActivities.FindAsync(id);
        if (entity == null) return false;

        entity.ActivityTypeId = dto.ActivityTypeId;
        entity.Description = dto.Description;
        await _context.SaveChangesAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("Activity updated: {@Activity}", new { entity.Id, entity.ActivityTypeId, entity.UserId });
        return true;
    }

  
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.UserActivities.FindAsync(id);
        if (entity == null) return false;

        _context.UserActivities.Remove(entity);
        await _context.SaveChangesAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("Activity deleted: {@Activity}", new { entity.Id, entity.ActivityTypeId, entity.UserId });
        return true;
    }
}
