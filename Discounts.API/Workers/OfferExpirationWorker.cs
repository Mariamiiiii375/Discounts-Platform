using Discounts.Domain.Common.Contracts;
using Discounts.Domain.Common.Enums;

namespace Discounts.API.Workers;


public class OfferExpirationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OfferExpirationWorker> _logger;

    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    public OfferExpirationWorker(IServiceScopeFactory scopeFactory, ILogger<OfferExpirationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OfferExpirationWorker started. Will run every {Hours} hour(s).", Interval.TotalHours);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DoWorkAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OfferExpirationWorker encountered an error. Will retry at next interval.");
            }

            await Task.Delay(Interval, stoppingToken);
        }

        _logger.LogInformation("OfferExpirationWorker stopped.");
    }

    private async Task DoWorkAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var expiredDiscounts = await unitOfWork.Discounts.GetExpiredAsync(cancellationToken);

        if (expiredDiscounts.Count == 0)
        {
            _logger.LogDebug("No expired discounts to update.");
            return;
        }

        foreach (var discount in expiredDiscounts)
        {
            discount.Status = DiscountStatus.Expired;
            discount.UpdatedAt = DateTime.UtcNow;
            unitOfWork.Discounts.Update(discount);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("OfferExpirationWorker marked {Count} discount(s) as expired.", expiredDiscounts.Count);
    }
}
