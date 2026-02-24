using AutoMapper;
using Discounts.Application.GlobalSettings.DTOs;

namespace Discounts.Application.GlobalSettings.Mappings;

public class GlobalSettingsMappingProfile : Profile
{
    public GlobalSettingsMappingProfile()
    {
        CreateMap<global::Discounts.Domain.Common.Entities.GlobalSettings, GlobalSettingsDto>();
    }
}
