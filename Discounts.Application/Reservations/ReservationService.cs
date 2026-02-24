using AutoMapper;
using Discounts.Application.Reservations.DTOs;
using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Reservations;

public class ReservationService : IReservationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReservationService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ReservationDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var reservations = await _unitOfWork.Reservations.GetByUserIdAsync(userId, cancellationToken);
        return _mapper.Map<List<ReservationDto>>(reservations);
    }

    public async Task<Guid?> CreateAsync(Guid userId, Guid discountId, CancellationToken cancellationToken = default)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(discountId, cancellationToken);
        if (discount == null || discount.Status != Domain.Common.Enums.DiscountStatus.Approved)
            return null;

        if (discount.NumberOfCoupons <= 0)
            return null;

        var settings = await _unitOfWork.GlobalSettings.GetAsync(cancellationToken);
        var durationMinutes = settings?.ReservationDurationMinutes ?? 30;

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            DiscountId = discountId,
            ReservedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(durationMinutes),
            CreatedAt = DateTime.UtcNow
        };

        discount.NumberOfCoupons--;
        discount.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Reservations.AddAsync(reservation, cancellationToken);
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation.Id;
    }

    public async Task<bool> CancelAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var reservation = await _unitOfWork.Reservations.GetByIdAsync(id, cancellationToken);
        if (reservation == null || reservation.UserId != userId)
            return false;

        var discount = await _unitOfWork.Discounts.GetByIdAsync(reservation.DiscountId, cancellationToken);
        if (discount != null)
        {
            discount.NumberOfCoupons++;
            discount.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Discounts.Update(discount);
        }

        _unitOfWork.Reservations.Remove(reservation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
