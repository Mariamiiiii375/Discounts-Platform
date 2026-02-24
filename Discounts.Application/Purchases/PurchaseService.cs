using AutoMapper;
using Discounts.Application.Purchases.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Purchases;

public class PurchaseService : IPurchaseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PurchaseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PurchasedCouponDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var purchases = await _unitOfWork.Purchases.GetByUserIdAsync(userId, cancellationToken);
        return _mapper.Map<List<PurchasedCouponDto>>(purchases);
    }

    public async Task<PurchasedCouponDto?> PurchaseAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(discountId, cancellationToken);
        if (discount == null || discount.Status != Domain.Common.Enums.DiscountStatus.Approved)
            return null;

        var alreadyPurchased = await _unitOfWork.Purchases.ExistsByUserAndDiscountAsync(userId, discountId, cancellationToken);
        if (alreadyPurchased)
            return null;

        var activeReservation = await _unitOfWork.Reservations.GetActiveByUserAndDiscountAsync(userId, discountId, cancellationToken);

        if (activeReservation != null)
        {
            // Convert reservation to purchase (coupon already deducted on reserve)
            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                DiscountId = discountId,
                Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                Status = Domain.Common.Enums.CouponStatus.Active,
                PurchasedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.Reservations.Remove(activeReservation);
            await _unitOfWork.Purchases.AddAsync(purchase, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var purchaseWithDetails = await _unitOfWork.Purchases.GetByIdAsync(purchase.Id, cancellationToken);
            return purchaseWithDetails == null ? null : _mapper.Map<PurchasedCouponDto>(purchaseWithDetails);
        }

        // Direct purchase (no prior reservation)
        if (discount.NumberOfCoupons <= 0)
            return null;

        var directPurchase = new Purchase
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DiscountId = discountId,
            Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            Status = Domain.Common.Enums.CouponStatus.Active,
            PurchasedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        discount.NumberOfCoupons--;
        discount.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Purchases.AddAsync(directPurchase, cancellationToken);
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var purchaseWithDetailsResult = await _unitOfWork.Purchases.GetByIdAsync(directPurchase.Id, cancellationToken);
        return purchaseWithDetailsResult == null ? null : _mapper.Map<PurchasedCouponDto>(purchaseWithDetailsResult);
    }
}
