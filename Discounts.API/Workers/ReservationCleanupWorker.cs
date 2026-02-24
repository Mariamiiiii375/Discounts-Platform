using Discounts.Domain.Common.Contracts;

namespace Discounts.API.Workers;


public class ReservationCleanupWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReservationCleanupWorker> _logger;

    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);

    public ReservationCleanupWorker(IServiceScopeFactory scopeFactory, ILogger<ReservationCleanupWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReservationCleanupWorker started. Will run every {Minutes} minutes.", Interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DoWorkAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ReservationCleanupWorker encountered an error. Will retry at next interval.");
            }

            await Task.Delay(Interval, stoppingToken);
        }

        _logger.LogInformation("ReservationCleanupWorker stopped.");
    }

    private async Task DoWorkAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var expiredReservations = await unitOfWork.Reservations.GetExpiredAsync(cancellationToken);

        if (expiredReservations.Count == 0)
        {
            _logger.LogDebug("No expired reservations to clean up.");
            return;
        }

        foreach (var reservation in expiredReservations)
        {
            if (reservation.Discount != null)
            {
                reservation.Discount.NumberOfCoupons++;
                reservation.Discount.UpdatedAt = DateTime.UtcNow;
                unitOfWork.Discounts.Update(reservation.Discount);
            }

            unitOfWork.Reservations.Remove(reservation);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("ReservationCleanupWorker cleaned up {Count} expired reservation(s).", expiredReservations.Count);
    }
}
