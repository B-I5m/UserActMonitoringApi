using UserActMonitoringApi.DTOs;

namespace UserActMonitoringApi.Services;

public interface IActivityTypeService
{
    Task<IEnumerable<ActivityTypeDto>> GetAllAsync();
    Task<ActivityTypeDto?> GetByIdAsync(int id);
    Task<ActivityTypeDto> CreateAsync(string name);
    Task<bool> UpdateAsync(int id, string name);
    Task<bool> DeleteAsync(int id);
}