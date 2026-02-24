using AutoMapper;
using Discounts.Application.GlobalSettings.DTOs;
using Discounts.Domain.Common.Contracts;

namespace Discounts.Application.GlobalSettings;

public class GlobalSettingsService : IGlobalSettingsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GlobalSettingsService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<GlobalSettingsDto?> GetAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.GlobalSettings.GetAsync(cancellationToken);
        return settings == null ? null : _mapper.Map<GlobalSettingsDto>(settings);
    }

    public async Task<bool> UpdateAsync(GlobalSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.GlobalSettings.GetByIdAsync(dto.Id, cancellationToken);
        if (settings == null)
            return false;

        settings.ReservationDurationMinutes = dto.ReservationDurationMinutes;
        settings.MerchantEditLimitHours = dto.MerchantEditLimitHours;
        settings.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.GlobalSettings.Update(settings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
