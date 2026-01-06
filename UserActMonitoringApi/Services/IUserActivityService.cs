using UserActMonitoringApi.DTOs;

namespace UserActMonitoringApi.Services;

public interface IUserActivityService
{
   
    Task LogAsync(int userId, string activityTypeName, string? description = null);

    
    Task<IEnumerable<UserActivityDto>> GetAllAsync();
    Task<UserActivityDto?> GetByIdAsync(int id);
    Task<UserActivityDto> CreateAsync(CreateUserActivityDto dto);
    Task<bool> UpdateAsync(int id, UpdateUserActivityDto dto);
    Task<bool> DeleteAsync(int id);
}