using Discounts.Application.GlobalSettings.DTOs;

namespace Discounts.Application.GlobalSettings;

public interface IGlobalSettingsService
{
    Task<GlobalSettingsDto?> GetAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(GlobalSettingsDto dto, CancellationToken cancellationToken = default);
}
