using AutoMapper;
using UserActMonitoringApi.DTOs;
using UserActMonitoringApi.Entities;

namespace UserActMonitoringApi.AutoMapper;

public class UserActivityProfile : Profile
{
    public UserActivityProfile()
    {
        CreateMap<UserActivity, UserActivityDto>()
            .ForMember(dest => dest.ActivityType, opt => opt.MapFrom(src => src.ActivityType.Name));
    }
}