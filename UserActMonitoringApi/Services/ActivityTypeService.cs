using UserActMonitoringApi.Data;
using UserActMonitoringApi.DTOs;
using UserActMonitoringApi.Entities;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace UserActMonitoringApi.Services;

public class ActivityTypeService : IActivityTypeService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ActivityTypeService> _logger;

    private const string CacheKey = "all_activity_types";

    public ActivityTypeService(AppDbContext context, IMapper mapper, IMemoryCache cache, ILogger<ActivityTypeService> logger)
    {
        _context = context;
        _mapper = mapper;
        _cache = cache;
        _logger = logger;
    }


    public async Task<IEnumerable<ActivityTypeDto>> GetAllAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out IEnumerable<ActivityTypeDto> types))
        {
            var list = await _context.ActivityTypes
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            types = _mapper.Map<IEnumerable<ActivityTypeDto>>(list);
            _cache.Set(CacheKey, types, TimeSpan.FromMinutes(10));
        }

        return types;
    }


    public async Task<ActivityTypeDto?> GetByIdAsync(int id)
    {
        var entity = await _context.ActivityTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity == null ? null : _mapper.Map<ActivityTypeDto>(entity);
    }


    public async Task<ActivityTypeDto> CreateAsync(string name)
    {
        var entity = new ActivityType { Name = name };
        _context.ActivityTypes.Add(entity);
        await _context.SaveChangesAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("ActivityType created: {@ActivityType}", new { entity.Id, entity.Name });

        return _mapper.Map<ActivityTypeDto>(entity);
    }


    public async Task<bool> UpdateAsync(int id, string name)
    {
        var entity = await _context.ActivityTypes.FindAsync(id);
        if (entity == null) return false;

        entity.Name = name;
        await _context.SaveChangesAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("ActivityType updated: {@ActivityType}", new { entity.Id, entity.Name });

        return true;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.ActivityTypes.FindAsync(id);
        if (entity == null) return false;

        _context.ActivityTypes.Remove(entity);
        await _context.SaveChangesAsync();

        _cache.Remove(CacheKey);
        _logger.LogInformation("ActivityType deleted: {@ActivityType}", new { entity.Id, entity.Name });

        return true;
    }
}
