namespace Discounts.Application.Merchants.DTOs;

public class MerchantDashboardDto
{
    public int ActiveDiscountsCount { get; set; }
    public int ExpiredDiscountsCount { get; set; }
    public int PendingDiscountsCount { get; set; }
}
