using AutoMapper;
using Discounts.Application.Discounts.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;
using Discounts.Domain.Common.Enums;

namespace Discounts.Application.Discounts;

public class DiscountService : IDiscountService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DiscountService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<DiscountListDto>> GetApprovedAsync(CancellationToken cancellationToken = default)
    {
        return await GetApprovedAsync(null, null, null, cancellationToken);
    }

    public async Task<IReadOnlyList<DiscountListDto>> GetApprovedAsync(Guid? categoryId, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default)
    {
        var discounts = await _unitOfWork.Discounts.GetApprovedAsync(categoryId, minPrice, maxPrice, cancellationToken);
        return _mapper.Map<List<DiscountListDto>>(discounts);
    }

    public async Task<DiscountDetailsDto?> GetDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdWithDetailsAsync(id, cancellationToken);
        return discount == null ? null : _mapper.Map<DiscountDetailsDto>(discount);
    }

    public async Task<IReadOnlyList<DiscountModerationDto>> GetPendingForModerationAsync(CancellationToken cancellationToken = default)
    {
        var discounts = await _unitOfWork.Discounts.GetPendingAsync(cancellationToken);
        return _mapper.Map<List<DiscountModerationDto>>(discounts);
    }

    public async Task<IReadOnlyList<DiscountListDto>> GetByMerchantIdAsync(Guid merchantId, CancellationToken cancellationToken = default)
    {
        var discounts = await _unitOfWork.Discounts.GetByMerchantIdAsync(merchantId, cancellationToken);
        return _mapper.Map<List<DiscountListDto>>(discounts);
    }

    public async Task<Guid?> CreateAsync(CreateDiscountDto dto, Guid merchantId, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId, cancellationToken);
        if (category == null)
            return null;

        var settings = await _unitOfWork.GlobalSettings.GetAsync(cancellationToken);
        var editLimitHours = settings?.MerchantEditLimitHours ?? 24;

        var discount = _mapper.Map<Discount>(dto);
        discount.Id = Guid.NewGuid();
        discount.CreatedAt = DateTime.UtcNow;
        discount.Status = DiscountStatus.Pending;
        discount.MerchantId = merchantId;
        discount.CanEditUntil = DateTime.UtcNow.AddHours(editLimitHours);

        await _unitOfWork.Discounts.AddAsync(discount, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return discount.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateDiscountDto dto, Guid merchantId, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(id, cancellationToken);
        if (discount == null || discount.MerchantId != merchantId)
            return false;

        if (discount.Status == DiscountStatus.Rejected)
            return false;

        _mapper.Map(dto, discount);
        discount.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(id, cancellationToken);
        if (discount == null || discount.Status != DiscountStatus.Pending)
            return false;

        discount.Status = DiscountStatus.Approved;
        discount.RejectionReason = null;
        discount.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> RejectAsync(Guid id, string rejectionReason, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(id, cancellationToken);
        if (discount == null || discount.Status != DiscountStatus.Pending)
            return false;

        discount.Status = DiscountStatus.Rejected;
        discount.RejectionReason = rejectionReason;
        discount.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
